using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Application.Services;
using StockManagementSystem.Domain.Entities;
using StockManagementSystem.Domain.Enums;
using StockManagementSystem.Infrastructure.Data;
using StockManagementSystem.Infrastructure.Repositories;

namespace StockManagementSystem.Tests;

public class StockRuleTests
{
    [Fact]
    public async Task Entrada_De_Estoque_Deve_Incrementar_Saldo()
    {
        await using var fixture = await TestFixture.CreateAsync();

        var command = new CreateMovementCommand(TipoMovimentacaoEstoque.Entrada, fixture.Product.Id, null, fixture.LocationB.Id, 15, "Compra", null, null, null, "Entrada de teste", null, false, fixture.User.Id);
        var result = await fixture.MovementService.RegistrarAsync(command);

        Assert.True(result.Success);
        var stock = await fixture.Context.ProdutosEstoque.FirstAsync(x => x.ProdutoId == fixture.Product.Id && x.LocalizacaoEstoqueId == fixture.LocationB.Id);
        Assert.Equal(15, stock.QuantidadeAtual);
    }

    [Fact]
    public async Task Saida_Com_Saldo_Suficiente_Deve_Baixar_Estoque()
    {
        await using var fixture = await TestFixture.CreateAsync(initialStock: 20);

        var command = new CreateMovementCommand(TipoMovimentacaoEstoque.Saida, fixture.Product.Id, fixture.LocationA.Id, null, 5, "Consumo", null, null, null, "Saida regular", null, false, fixture.User.Id);
        var result = await fixture.MovementService.RegistrarAsync(command);

        Assert.True(result.Success);
        var stock = await fixture.Context.ProdutosEstoque.FirstAsync(x => x.LocalizacaoEstoqueId == fixture.LocationA.Id);
        Assert.Equal(15, stock.QuantidadeAtual);
    }

    [Fact]
    public async Task Saida_Com_Saldo_Insuficiente_Deve_Falhar()
    {
        await using var fixture = await TestFixture.CreateAsync(initialStock: 3);

        var command = new CreateMovementCommand(TipoMovimentacaoEstoque.Saida, fixture.Product.Id, fixture.LocationA.Id, null, 5, "Consumo", null, null, null, "Sem saldo", null, false, fixture.User.Id);
        var result = await fixture.MovementService.RegistrarAsync(command);

        Assert.False(result.Success);
        Assert.Contains("Saldo insuficiente", result.Errors.First());
    }

    [Fact]
    public async Task Transferencia_Deve_Atualizar_Origem_E_Destino()
    {
        await using var fixture = await TestFixture.CreateAsync(initialStock: 10, destinationStock: 2);

        var command = new CreateMovementCommand(TipoMovimentacaoEstoque.Transferencia, fixture.Product.Id, fixture.LocationA.Id, fixture.LocationB.Id, 6, "Transferencia", null, null, null, "Transferencia interna", null, false, fixture.User.Id);
        var result = await fixture.MovementService.RegistrarAsync(command);

        Assert.True(result.Success);
        var origin = await fixture.Context.ProdutosEstoque.FirstAsync(x => x.LocalizacaoEstoqueId == fixture.LocationA.Id);
        var destination = await fixture.Context.ProdutosEstoque.FirstAsync(x => x.LocalizacaoEstoqueId == fixture.LocationB.Id);
        Assert.Equal(4, origin.QuantidadeAtual);
        Assert.Equal(8, destination.QuantidadeAtual);
    }

    [Fact]
    public void Quantidade_Disponivel_Deve_Ser_Calculada_Corretamente()
    {
        var stock = new ProdutoEstoque { QuantidadeAtual = 10, QuantidadeReservada = 3 };
        Assert.Equal(7, stock.QuantidadeDisponivel);
    }

    [Fact]
    public async Task Inventario_Com_Divergencia_Deve_Registrar_Diferenca()
    {
        await using var fixture = await TestFixture.CreateAsync(initialStock: 10);
        var inventory = await fixture.CreateInventoryAsync();

        var result = await fixture.InventoryService.RegistrarContagemAsync(
            new CountInventoryItemCommand(inventory.Id, fixture.Product.Id, fixture.LocationA.Id, 7, "Contagem fisica menor", fixture.DebitAdjustmentType.Id),
            fixture.User.Id);

        Assert.True(result.Success);
        var details = await fixture.InventoryService.GetDetalhesAsync(inventory.Id);
        Assert.NotNull(details);
        Assert.Equal(-3, details!.Itens.First().Divergencia);
    }

    [Fact]
    public async Task Produto_Bloqueado_Nao_Pode_Ser_Movimentado()
    {
        await using var fixture = await TestFixture.CreateAsync();
        fixture.Product.BloqueadoParaMovimentacao = true;
        fixture.Context.Update(fixture.Product);
        await fixture.Context.SaveChangesAsync();

        var result = await fixture.MovementService.RegistrarAsync(
            new CreateMovementCommand(TipoMovimentacaoEstoque.Entrada, fixture.Product.Id, null, fixture.LocationA.Id, 5, "Compra", null, null, null, null, null, false, fixture.User.Id));

        Assert.False(result.Success);
        Assert.Contains("bloqueado", result.Errors.First(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Produto_Inativo_Nao_Pode_Ser_Movimentado()
    {
        await using var fixture = await TestFixture.CreateAsync();
        fixture.Product.Ativo = false;
        fixture.Context.Update(fixture.Product);
        await fixture.Context.SaveChangesAsync();

        var result = await fixture.MovementService.RegistrarAsync(
            new CreateMovementCommand(TipoMovimentacaoEstoque.Entrada, fixture.Product.Id, null, fixture.LocationA.Id, 5, "Compra", null, null, null, null, null, false, fixture.User.Id));

        Assert.False(result.Success);
        Assert.Contains("inativo", result.Errors.First(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Ajuste_Sem_Justificativa_Obrigatoria_Deve_Falhar()
    {
        await using var fixture = await TestFixture.CreateAsync(initialStock: 20);

        var result = await fixture.MovementService.RegistrarAsync(
            new CreateMovementCommand(TipoMovimentacaoEstoque.AjusteManual, fixture.Product.Id, fixture.LocationA.Id, null, 5, "Ajuste", null, fixture.DebitAdjustmentType.Id, null, null, null, true, fixture.User.Id));

        Assert.False(result.Success);
        Assert.Contains("justificativa", result.Errors.First(), StringComparison.OrdinalIgnoreCase);
    }

    private sealed class TestFixture : IAsyncDisposable
    {
        private readonly StockManagementDbContext _context;

        private TestFixture(StockManagementDbContext context)
        {
            _context = context;
        }

        public StockManagementDbContext Context => _context;
        public Produto Product { get; private set; } = null!;
        public LocalizacaoEstoque LocationA { get; private set; } = null!;
        public LocalizacaoEstoque LocationB { get; private set; } = null!;
        public ApplicationUser User { get; private set; } = null!;
        public TipoAjusteCadastro DebitAdjustmentType { get; private set; } = null!;
        public IMovimentacaoEstoqueService MovementService { get; private set; } = null!;
        public IInventarioService InventoryService { get; private set; } = null!;

        public static async Task<TestFixture> CreateAsync(decimal initialStock = 0, decimal destinationStock = 0)
        {
            var options = new DbContextOptionsBuilder<StockManagementDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var context = new StockManagementDbContext(options);
            var fixture = new TestFixture(context);
            await fixture.SeedAsync(initialStock, destinationStock);
            fixture.BuildServices();
            return fixture;
        }

        public async Task<InventarioEstoque> CreateInventoryAsync()
        {
            var inventory = new InventarioEstoque
            {
                Nome = "Inventario de teste",
                UsuarioResponsavelId = User.Id,
                UsuarioResponsavel = User,
                Status = StatusInventario.Aberto
            };

            await Context.InventariosEstoque.AddAsync(inventory);
            await Context.SaveChangesAsync();
            return inventory;
        }

        private async Task SeedAsync(decimal initialStock, decimal destinationStock)
        {
            var category = new Categoria { Nome = "Alimentos", Ativo = true };
            var unit = new UnidadeMedida { Nome = "Unidade", Sigla = "UN", Ativo = true };
            var supplier = new Fornecedor { RazaoSocial = "Fornecedor Teste", NomeFantasia = "Fornecedor Teste", Cnpj = "11.111.111/0001-11", Email = "fornecedor@teste.com", Telefone = "11999999999", Ativo = true };

            User = new ApplicationUser { Id = Guid.NewGuid(), NomeCompleto = "Usuario Teste", UserName = "teste@empresa.com", Email = "teste@empresa.com", Ativo = true };
            LocationA = new LocalizacaoEstoque { Nome = "A", Codigo = "A-01", Ativo = true };
            LocationB = new LocalizacaoEstoque { Nome = "B", Codigo = "B-01", Ativo = true };
            Product = new Produto
            {
                Nome = "Produto Teste",
                CodigoInterno = "P-001",
                SKU = "SKU-001",
                Categoria = category,
                UnidadeMedida = unit,
                FornecedorPrincipal = supplier,
                QuantidadeMinima = 5,
                QuantidadeMaxima = 100,
                EstoqueIdeal = 30,
                Ativo = true
            };

            var positiveType = new TipoAjusteCadastro { Nome = "Credito", Natureza = TipoAjusteEstoque.Credito, Ativo = true };
            DebitAdjustmentType = new TipoAjusteCadastro { Nome = "Debito", Natureza = TipoAjusteEstoque.Debito, ExigeJustificativa = true, Ativo = true };
            var parameters = new ParametroSistema { LimiteAjusteSemAprovacao = 10, DiasSemMovimentacaoParaAlerta = 30, PermitirMovimentacaoProdutoInativo = false, ExigirJustificativaEmAjuste = true, Ativo = true };

            await Context.Users.AddAsync(User);
            await Context.Categorias.AddAsync(category);
            await Context.UnidadesMedida.AddAsync(unit);
            await Context.Fornecedores.AddAsync(supplier);
            await Context.LocalizacoesEstoque.AddRangeAsync(LocationA, LocationB);
            await Context.Produtos.AddAsync(Product);
            await Context.TiposAjusteCadastro.AddRangeAsync(positiveType, DebitAdjustmentType);
            await Context.ParametrosSistema.AddAsync(parameters);

            if (initialStock > 0)
            {
                await Context.ProdutosEstoque.AddAsync(new ProdutoEstoque { Produto = Product, LocalizacaoEstoque = LocationA, QuantidadeAtual = initialStock, QuantidadeReservada = 0 });
            }

            if (destinationStock > 0)
            {
                await Context.ProdutosEstoque.AddAsync(new ProdutoEstoque { Produto = Product, LocalizacaoEstoque = LocationB, QuantidadeAtual = destinationStock, QuantidadeReservada = 0 });
            }

            await Context.SaveChangesAsync();
        }

        private void BuildServices()
        {
            var produtoRepository = new ProdutoRepository(Context);
            var estoqueRepository = new ProdutoEstoqueRepository(Context);
            var localizacaoRepository = new Repository<LocalizacaoEstoque>(Context);
            var motivoRepository = new Repository<MotivoMovimentacao>(Context);
            var tipoAjusteRepository = new Repository<TipoAjusteCadastro>(Context);
            var parametroRepository = new ParametroSistemaRepository(Context);
            var movimentacaoRepository = new MovimentacaoRepository(Context);
            var inventarioRepository = new InventarioRepository(Context);
            var inventarioItemRepository = new InventarioItemRepository(Context);
            var unitOfWork = new UnitOfWork(Context);
            var auditService = new AuditoriaService(new AuditRepository(Context), unitOfWork);

            MovementService = new MovimentacaoEstoqueService(
                produtoRepository,
                estoqueRepository,
                localizacaoRepository,
                motivoRepository,
                tipoAjusteRepository,
                parametroRepository,
                movimentacaoRepository,
                unitOfWork,
                auditService);

            InventoryService = new InventarioService(
                inventarioRepository,
                inventarioItemRepository,
                produtoRepository,
                localizacaoRepository,
                estoqueRepository,
                tipoAjusteRepository,
                movimentacaoRepository,
                parametroRepository,
                unitOfWork,
                auditService);
        }

        public ValueTask DisposeAsync()
        {
            return _context.DisposeAsync();
        }
    }
}
