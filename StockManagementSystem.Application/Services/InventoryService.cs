using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.DTOs;
using StockManagementSystem.Application.Extensions;
using StockManagementSystem.Application.Interfaces.Repositories;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Domain.Entities;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.Services;

public class InventarioService(
    IInventarioRepository inventarioRepository,
    IInventarioItemRepository inventarioItemRepository,
    IProdutoRepository produtoRepository,
    IRepository<LocalizacaoEstoque> localizacaoRepository,
    IProdutoEstoqueRepository estoqueRepository,
    IRepository<TipoAjusteCadastro> tipoAjusteRepository,
    IMovimentacaoRepository movimentacaoRepository,
    IParametroSistemaRepository parametroRepository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : IInventarioService
{
    public async Task<PagedResult<InventoryListItemDto>> GetPagedAsync(string? termo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = inventarioRepository.Query()
            .Include(x => x.UsuarioResponsavel)
            .Include(x => x.Itens)
            .Where(x => string.IsNullOrWhiteSpace(termo) || x.Nome.Contains(termo))
            .OrderByDescending(x => x.DataAbertura)
            .Select(x => new InventoryListItemDto(x.Id, x.Nome, x.DataAbertura, x.DataFechamento, x.Status, x.UsuarioResponsavel!.NomeCompleto, x.Itens.Count, x.RequerAprovacaoGestor));

        return await query.ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ServiceResult<Guid>> AbrirAsync(CreateInventoryCommand command, CancellationToken cancellationToken = default)
    {
        var inventario = new InventarioEstoque
        {
            Nome = command.Nome,
            Observacao = command.Observacao,
            UsuarioResponsavelId = command.UsuarioResponsavelId,
            Status = StatusInventario.Aberto
        };

        await inventarioRepository.AddAsync(inventario, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(command.UsuarioResponsavelId, nameof(InventarioEstoque), inventario.Id.ToString(), $"Inventario {inventario.Nome} aberto.", TipoAcaoAuditoria.Inventario, cancellationToken);
        return ServiceResult<Guid>.Ok(inventario.Id);
    }

    public async Task<ServiceResult> RegistrarContagemAsync(CountInventoryItemCommand command, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var inventario = await inventarioRepository.GetByIdAsync(command.InventarioId, cancellationToken);
        if (inventario is null)
        {
            return ServiceResult.Fail("Inventario nao encontrado.");
        }

        if (inventario.Status == StatusInventario.Finalizado)
        {
            return ServiceResult.Fail("Inventarios finalizados nao podem ser editados.");
        }

        var produto = await produtoRepository.GetByIdAsync(command.ProdutoId, cancellationToken);
        if (produto is null)
        {
            return ServiceResult.Fail("Produto nao encontrado.");
        }

        var localizacao = await localizacaoRepository.Query(false).FirstOrDefaultAsync(x => x.Id == command.LocalizacaoEstoqueId && x.Ativo, cancellationToken);
        if (localizacao is null)
        {
            return ServiceResult.Fail("Localizacao nao encontrada.");
        }

        var parametros = await parametroRepository.ObterAtivoAsync(cancellationToken);
        var estoque = await estoqueRepository.ObterPorProdutoELocalizacaoAsync(command.ProdutoId, command.LocalizacaoEstoqueId, cancellationToken);
        var quantidadeSistema = estoque?.QuantidadeAtual ?? 0;
        var divergencia = command.QuantidadeContada - quantidadeSistema;

        if (divergencia != 0 && parametros.ExigirJustificativaEmAjuste && string.IsNullOrWhiteSpace(command.MotivoAjuste))
        {
            return ServiceResult.Fail("Divergencias exigem justificativa.");
        }

        var item = await inventarioItemRepository.ObterPorChavesAsync(command.InventarioId, command.ProdutoId, command.LocalizacaoEstoqueId, cancellationToken);
        if (item is null)
        {
            item = new InventarioItem
            {
                InventarioEstoqueId = command.InventarioId,
                ProdutoId = command.ProdutoId,
                LocalizacaoEstoqueId = command.LocalizacaoEstoqueId
            };

            await inventarioItemRepository.AddAsync(item, cancellationToken);
        }

        item.QuantidadeSistema = quantidadeSistema;
        item.QuantidadeContada = command.QuantidadeContada;
        item.MotivoAjuste = command.MotivoAjuste;
        item.TipoAjusteCadastroId = command.TipoAjusteCadastroId;
        item.RequerAprovacaoGestor = Math.Abs(divergencia) > parametros.LimiteAjusteSemAprovacao;
        item.Ajustado = false;

        inventario.Status = StatusInventario.EmContagem;
        inventarioRepository.Update(inventario);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(InventarioItem), item.Id.ToString(), $"Contagem registrada para o produto {produto.Nome}.", TipoAcaoAuditoria.Inventario, cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> FinalizarAsync(FinalizeInventoryCommand command, CancellationToken cancellationToken = default)
    {
        var inventario = await inventarioRepository.GetDetalhadoAsync(command.InventarioId, cancellationToken);
        if (inventario is null)
        {
            return ServiceResult.Fail("Inventario nao encontrado.");
        }

        if (inventario.Status == StatusInventario.Finalizado)
        {
            return ServiceResult.Fail("Inventario ja finalizado.");
        }

        if (inventario.Itens.Count == 0)
        {
            return ServiceResult.Fail("Nao ha itens contados para finalizar o inventario.");
        }

        if (inventario.Itens.Any(x => x.RequerAprovacaoGestor) && !command.AprovadoPorGestor)
        {
            inventario.Status = StatusInventario.AguardandoAprovacao;
            inventario.RequerAprovacaoGestor = true;
            inventarioRepository.Update(inventario);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ServiceResult.Fail("O inventario possui divergencias acima do limite e aguarda aprovacao do gestor.");
        }

        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            foreach (var item in inventario.Itens.Where(x => !x.Ajustado && x.Divergencia != 0))
            {
                var estoque = await estoqueRepository.ObterPorProdutoELocalizacaoAsync(item.ProdutoId, item.LocalizacaoEstoqueId, cancellationToken)
                    ?? await CreateStockAsync(item.ProdutoId, item.LocalizacaoEstoqueId, cancellationToken);

                if (estoque.QuantidadeAtual + item.Divergencia < 0)
                {
                    throw new InvalidOperationException("A divergencia do inventario gerou saldo negativo, revise a contagem.");
                }

                estoque.QuantidadeAtual += item.Divergencia;
                estoque.UltimaMovimentacaoEm = DateTime.UtcNow;
                estoqueRepository.Update(estoque);

                var tipoAjusteId = item.TipoAjusteCadastroId ?? await ResolveAdjustmentTypeIdAsync(item.Divergencia, cancellationToken);
                await movimentacaoRepository.AddAsync(new MovimentacaoEstoque
                {
                    ProdutoId = item.ProdutoId,
                    TipoMovimentacao = TipoMovimentacaoEstoque.AjusteManual,
                    LocalizacaoOrigemId = item.Divergencia < 0 ? item.LocalizacaoEstoqueId : null,
                    LocalizacaoDestinoId = item.Divergencia > 0 ? item.LocalizacaoEstoqueId : null,
                    Quantidade = Math.Abs(item.Divergencia),
                    UsuarioResponsavelId = command.UsuarioResponsavelId,
                    DataMovimentacao = DateTime.UtcNow,
                    Motivo = "Ajuste de inventario",
                    Observacao = item.MotivoAjuste,
                    InventarioEstoqueId = inventario.Id,
                    TipoAjusteCadastroId = tipoAjusteId,
                    ExigiuAprovacao = item.RequerAprovacaoGestor,
                    Aprovado = true
                }, cancellationToken);

                item.Ajustado = true;
                inventarioItemRepository.Update(item);
            }

            inventario.Status = StatusInventario.Finalizado;
            inventario.DataFechamento = DateTime.UtcNow;
            inventario.RequerAprovacaoGestor = false;
            inventarioRepository.Update(inventario);
        }, cancellationToken);

        await auditoriaService.RegistrarAsync(command.UsuarioResponsavelId, nameof(InventarioEstoque), inventario.Id.ToString(), $"Inventario {inventario.Nome} finalizado.", TipoAcaoAuditoria.Inventario, cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<InventoryDetailsDto?> GetDetalhesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var inventario = await inventarioRepository.GetDetalhadoAsync(id, cancellationToken);
        if (inventario is null)
        {
            return null;
        }

        return new InventoryDetailsDto
        {
            Id = inventario.Id,
            Nome = inventario.Nome,
            DataAbertura = inventario.DataAbertura,
            DataFechamento = inventario.DataFechamento,
            Status = inventario.Status,
            Responsavel = inventario.UsuarioResponsavel!.NomeCompleto,
            Observacao = inventario.Observacao,
            RequerAprovacaoGestor = inventario.RequerAprovacaoGestor,
            Itens = inventario.Itens
                .OrderBy(x => x.Produto!.Nome)
                .Select(x => new InventoryItemDto(
                    x.Id,
                    x.ProdutoId,
                    x.LocalizacaoEstoqueId,
                    x.Produto!.Nome,
                    x.LocalizacaoEstoque!.Nome,
                    x.QuantidadeSistema,
                    x.QuantidadeContada,
                    x.Divergencia,
                    x.MotivoAjuste,
                    x.Ajustado,
                    x.RequerAprovacaoGestor,
                    x.TipoAjusteCadastroId))
                .ToList()
        };
    }

    private async Task<ProdutoEstoque> CreateStockAsync(Guid produtoId, Guid localizacaoId, CancellationToken cancellationToken)
    {
        var stock = new ProdutoEstoque
        {
            ProdutoId = produtoId,
            LocalizacaoEstoqueId = localizacaoId,
            QuantidadeAtual = 0,
            QuantidadeReservada = 0
        };

        await estoqueRepository.AddAsync(stock, cancellationToken);
        return stock;
    }

    private async Task<Guid> ResolveAdjustmentTypeIdAsync(decimal divergencia, CancellationToken cancellationToken)
    {
        var natureza = divergencia >= 0 ? TipoAjusteEstoque.Credito : TipoAjusteEstoque.Debito;
        var tipo = await tipoAjusteRepository.Query()
            .Where(x => x.Ativo && x.Natureza == natureza)
            .OrderBy(x => x.Nome)
            .FirstAsync(cancellationToken);

        return tipo.Id;
    }
}
