using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockManagementSystem.Domain.Contracts;
using StockManagementSystem.Domain.Entities;
using StockManagementSystem.Domain.Enums;
using StockManagementSystem.Infrastructure.Data;

namespace StockManagementSystem.Infrastructure.Seeding;

public class DatabaseSeeder(
    StockManagementDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    ILogger<DatabaseSeeder> logger)
{
    public async Task SeedAsync()
    {
        if (context.Database.IsSqlite())
        {
            await context.Database.EnsureCreatedAsync();
        }
        else
        {
            await context.Database.MigrateAsync();
        }

        await SeedRolesAsync();
        await SeedUsersAsync();
        await SeedCatalogsAsync();
    }

    private async Task SeedRolesAsync()
    {
        foreach (var roleName in UserRoles.All)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            await roleManager.CreateAsync(new ApplicationRole
            {
                Name = roleName,
                NormalizedName = roleName.ToUpperInvariant(),
                Descricao = $"Perfil padrão {roleName}"
            });
        }
    }

    private async Task SeedUsersAsync()
    {
        await EnsureUserAsync("admin@empresa.com", "Administrador do Sistema", UserRoles.Administrador);
        await EnsureUserAsync("operador@empresa.com", "Operador de Estoque", UserRoles.OperadorEstoque);
        await EnsureUserAsync("gestor@empresa.com", "Gestor de Operações", UserRoles.Gestor);
    }

    private async Task EnsureUserAsync(string email, string nome, string role)
    {
        var existing = await userManager.Users.FirstOrDefaultAsync(x => x.Email == email);
        if (existing is not null)
        {
            if (!await userManager.IsInRoleAsync(existing, role))
            {
                await userManager.AddToRoleAsync(existing, role);
            }

            return;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            NomeCompleto = nome,
            Ativo = true
        };

        var result = await userManager.CreateAsync(user, "Estoque@123");
        if (!result.Succeeded)
        {
            logger.LogWarning("Falha ao criar o usuário seed {Email}: {Errors}", email, string.Join(", ", result.Errors.Select(x => x.Description)));
            return;
        }

        await userManager.AddToRoleAsync(user, role);
    }

    private async Task SeedCatalogsAsync()
    {
        if (!await context.Categorias.AnyAsync())
        {
            await context.Categorias.AddRangeAsync(
            [
                new Categoria { Nome = "Alimentos", Descricao = "Itens alimentícios e secos", Ativo = true },
                new Categoria { Nome = "Bebidas", Descricao = "Bebidas frias e quentes", Ativo = true },
                new Categoria { Nome = "Limpeza", Descricao = "Produtos de limpeza geral", Ativo = true },
                new Categoria { Nome = "Higiene", Descricao = "Itens de higiene pessoal", Ativo = true },
                new Categoria { Nome = "Escritório", Descricao = "Materiais administrativos", Ativo = true }
            ]);
        }

        if (!await context.UnidadesMedida.AnyAsync())
        {
            await context.UnidadesMedida.AddRangeAsync(
            [
                new UnidadeMedida { Nome = "Unidade", Sigla = "UN", Ativo = true },
                new UnidadeMedida { Nome = "Quilograma", Sigla = "KG", Ativo = true },
                new UnidadeMedida { Nome = "Litro", Sigla = "LT", Ativo = true },
                new UnidadeMedida { Nome = "Pacote", Sigla = "PCT", Ativo = true }
            ]);
        }

        if (!await context.Fornecedores.AnyAsync())
        {
            await context.Fornecedores.AddRangeAsync(
            [
                new Fornecedor { RazaoSocial = "Distribuidora Central Ltda", NomeFantasia = "Distribuidora Central", Cnpj = "11.111.111/0001-11", Email = "contato@distribuidoracentral.com", Telefone = "(11) 4000-1000", Ativo = true },
                new Fornecedor { RazaoSocial = "Atacado Prime S.A.", NomeFantasia = "Atacado Prime", Cnpj = "22.222.222/0001-22", Email = "vendas@atacadoprime.com", Telefone = "(11) 4000-2000", Ativo = true },
                new Fornecedor { RazaoSocial = "Suprimentos Brasil Comércio Ltda", NomeFantasia = "Suprimentos Brasil", Cnpj = "33.333.333/0001-33", Email = "contato@suprimentosbrasil.com", Telefone = "(11) 4000-3000", Ativo = true }
            ]);
        }

        if (!await context.LocalizacoesEstoque.AnyAsync())
        {
            await context.LocalizacoesEstoque.AddRangeAsync(
            [
                new LocalizacaoEstoque { Nome = "Almoxarifado A", Codigo = "ALM-A", Descricao = "Estoque principal de alimentos", Ativo = true },
                new LocalizacaoEstoque { Nome = "Almoxarifado B", Codigo = "ALM-B", Descricao = "Estoque secundário de apoio", Ativo = true },
                new LocalizacaoEstoque { Nome = "Prateleira Frente", Codigo = "PF-001", Descricao = "Área de picking rápido", Ativo = true },
                new LocalizacaoEstoque { Nome = "Depósito Limpeza", Codigo = "DPL-001", Descricao = "Área segregada de limpeza", Ativo = true }
            ]);
        }

        if (!await context.MotivosMovimentacao.AnyAsync())
        {
            await context.MotivosMovimentacao.AddRangeAsync(
            [
                new MotivoMovimentacao { Nome = "Compra", TipoMovimentacao = TipoMovimentacaoEstoque.Entrada, Critico = false, Ativo = true },
                new MotivoMovimentacao { Nome = "Reposição Interna", TipoMovimentacao = TipoMovimentacaoEstoque.Reposicao, Critico = false, Ativo = true },
                new MotivoMovimentacao { Nome = "Consumo Operacional", TipoMovimentacao = TipoMovimentacaoEstoque.Saida, Critico = false, Ativo = true },
                new MotivoMovimentacao { Nome = "Perda Operacional", TipoMovimentacao = TipoMovimentacaoEstoque.Perda, Critico = true, Ativo = true },
                new MotivoMovimentacao { Nome = "Avaria", TipoMovimentacao = TipoMovimentacaoEstoque.Avaria, Critico = true, Ativo = true },
                new MotivoMovimentacao { Nome = "Transferência Interna", TipoMovimentacao = TipoMovimentacaoEstoque.Transferencia, Critico = false, Ativo = true },
                new MotivoMovimentacao { Nome = "Ajuste de Inventário", TipoMovimentacao = TipoMovimentacaoEstoque.AjusteManual, Critico = true, Ativo = true }
            ]);
        }

        if (!await context.TiposAjusteCadastro.AnyAsync())
        {
            await context.TiposAjusteCadastro.AddRangeAsync(
            [
                new TipoAjusteCadastro { Nome = "Regularização Positiva", Natureza = TipoAjusteEstoque.Credito, ExigeJustificativa = false, RequerAprovacaoGestor = false, Ativo = true },
                new TipoAjusteCadastro { Nome = "Regularização Negativa", Natureza = TipoAjusteEstoque.Debito, ExigeJustificativa = true, RequerAprovacaoGestor = true, Ativo = true },
                new TipoAjusteCadastro { Nome = "Perda", Natureza = TipoAjusteEstoque.Perda, ExigeJustificativa = true, RequerAprovacaoGestor = true, Ativo = true },
                new TipoAjusteCadastro { Nome = "Avaria", Natureza = TipoAjusteEstoque.Avaria, ExigeJustificativa = true, RequerAprovacaoGestor = true, Ativo = true }
            ]);
        }

        if (!await context.ParametrosSistema.AnyAsync())
        {
            await context.ParametrosSistema.AddAsync(new ParametroSistema
            {
                LimiteAjusteSemAprovacao = 10,
                DiasSemMovimentacaoParaAlerta = 30,
                PermitirMovimentacaoProdutoInativo = false,
                ExigirJustificativaEmAjuste = true,
                Ativo = true
            });
        }

        await context.SaveChangesAsync();

        if (await context.Produtos.AnyAsync())
        {
            return;
        }

        var categorias = await context.Categorias.ToDictionaryAsync(x => x.Nome, x => x.Id);
        var unidades = await context.UnidadesMedida.ToDictionaryAsync(x => x.Sigla, x => x.Id);
        var fornecedores = await context.Fornecedores.ToDictionaryAsync(x => x.NomeFantasia, x => x.Id);
        var localizacoes = await context.LocalizacoesEstoque.ToDictionaryAsync(x => x.Codigo, x => x.Id);
        var admin = await userManager.Users.FirstAsync(x => x.Email == "admin@empresa.com");

        var produtos = new[]
        {
            new Produto { Nome = "Arroz", CodigoInterno = "PROD-0001", SKU = "ARROZ-001", CategoriaId = categorias["Alimentos"], UnidadeMedidaId = unidades["KG"], FornecedorPrincipalId = fornecedores["Distribuidora Central"], QuantidadeMinima = 20, QuantidadeMaxima = 180, EstoqueIdeal = 90, Ativo = true },
            new Produto { Nome = "Feijão", CodigoInterno = "PROD-0002", SKU = "FEIJAO-001", CategoriaId = categorias["Alimentos"], UnidadeMedidaId = unidades["KG"], FornecedorPrincipalId = fornecedores["Atacado Prime"], QuantidadeMinima = 15, QuantidadeMaxima = 140, EstoqueIdeal = 70, Ativo = true },
            new Produto { Nome = "Café", CodigoInterno = "PROD-0003", SKU = "CAFE-001", CategoriaId = categorias["Bebidas"], UnidadeMedidaId = unidades["PCT"], FornecedorPrincipalId = fornecedores["Atacado Prime"], QuantidadeMinima = 10, QuantidadeMaxima = 100, EstoqueIdeal = 40, Ativo = true },
            new Produto { Nome = "Açúcar", CodigoInterno = "PROD-0004", SKU = "ACUCAR-001", CategoriaId = categorias["Alimentos"], UnidadeMedidaId = unidades["KG"], FornecedorPrincipalId = fornecedores["Distribuidora Central"], QuantidadeMinima = 10, QuantidadeMaxima = 90, EstoqueIdeal = 45, Ativo = true },
            new Produto { Nome = "Leite", CodigoInterno = "PROD-0005", SKU = "LEITE-001", CategoriaId = categorias["Bebidas"], UnidadeMedidaId = unidades["LT"], FornecedorPrincipalId = fornecedores["Suprimentos Brasil"], QuantidadeMinima = 12, QuantidadeMaxima = 120, EstoqueIdeal = 60, Perecivel = true, ControlaValidade = true, Ativo = true },
            new Produto { Nome = "Papel Higiênico", CodigoInterno = "PROD-0006", SKU = "PAPEL-001", CategoriaId = categorias["Higiene"], UnidadeMedidaId = unidades["PCT"], FornecedorPrincipalId = fornecedores["Suprimentos Brasil"], QuantidadeMinima = 24, QuantidadeMaxima = 220, EstoqueIdeal = 120, Ativo = true },
            new Produto { Nome = "Detergente", CodigoInterno = "PROD-0007", SKU = "DET-001", CategoriaId = categorias["Limpeza"], UnidadeMedidaId = unidades["LT"], FornecedorPrincipalId = fornecedores["Suprimentos Brasil"], QuantidadeMinima = 8, QuantidadeMaxima = 90, EstoqueIdeal = 30, Ativo = true },
            new Produto { Nome = "Sabão em Pó", CodigoInterno = "PROD-0008", SKU = "SABAO-001", CategoriaId = categorias["Limpeza"], UnidadeMedidaId = unidades["PCT"], FornecedorPrincipalId = fornecedores["Suprimentos Brasil"], QuantidadeMinima = 6, QuantidadeMaxima = 70, EstoqueIdeal = 25, Ativo = true },
            new Produto { Nome = "Água Mineral", CodigoInterno = "PROD-0009", SKU = "AGUA-001", CategoriaId = categorias["Bebidas"], UnidadeMedidaId = unidades["UN"], FornecedorPrincipalId = fornecedores["Distribuidora Central"], QuantidadeMinima = 50, QuantidadeMaxima = 450, EstoqueIdeal = 220, Ativo = true },
            new Produto { Nome = "Copos Descartáveis", CodigoInterno = "PROD-0010", SKU = "COPO-001", CategoriaId = categorias["Escritório"], UnidadeMedidaId = unidades["PCT"], FornecedorPrincipalId = fornecedores["Atacado Prime"], QuantidadeMinima = 15, QuantidadeMaxima = 160, EstoqueIdeal = 80, Ativo = true }
        };

        await context.Produtos.AddRangeAsync(produtos);
        await context.SaveChangesAsync();

        foreach (var produto in produtos)
        {
            var saldo = produto.Nome switch
            {
                "Arroz" => 95m,
                "Feijão" => 55m,
                "Café" => 28m,
                "Açúcar" => 42m,
                "Leite" => 16m,
                "Papel Higiênico" => 130m,
                "Detergente" => 20m,
                "Sabão em Pó" => 18m,
                "Água Mineral" => 210m,
                _ => 70m
            };

            var localizacaoId = produto.Nome is "Detergente" or "Sabão em Pó"
                ? localizacoes["DPL-001"]
                : localizacoes["ALM-A"];

            await context.ProdutosEstoque.AddAsync(new ProdutoEstoque
            {
                ProdutoId = produto.Id,
                LocalizacaoEstoqueId = localizacaoId,
                QuantidadeAtual = saldo,
                QuantidadeReservada = produto.Nome == "Leite" ? 4 : 0,
                UltimaMovimentacaoEm = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 25))
            });

            await context.MovimentacoesEstoque.AddAsync(new MovimentacaoEstoque
            {
                ProdutoId = produto.Id,
                TipoMovimentacao = TipoMovimentacaoEstoque.Entrada,
                LocalizacaoDestinoId = localizacaoId,
                Quantidade = saldo,
                UsuarioResponsavelId = admin.Id,
                DataMovimentacao = DateTime.UtcNow.AddDays(-7),
                Motivo = "Carga inicial",
                Observacao = "Carga inicial de seed",
                Aprovado = true
            });
        }

        await context.SaveChangesAsync();
    }
}
