using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.DTOs;
using StockManagementSystem.Application.Extensions;
using StockManagementSystem.Application.Interfaces.Repositories;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Domain.Entities;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.Services;

public class EstoqueService(
    IRepository<ProdutoEstoque> estoqueRepository) : IEstoqueService
{
    public async Task<PagedResult<StockBalanceItemDto>> GetPagedAsync(string? termo, Guid? categoriaId, Guid? localizacaoId, bool? apenasBaixo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = estoqueRepository.Query()
            .Include(x => x.Produto)!.ThenInclude(x => x!.Categoria)
            .Include(x => x.LocalizacaoEstoque)
            .Where(x => string.IsNullOrWhiteSpace(termo)
                        || x.Produto!.Nome.Contains(termo)
                        || x.Produto.CodigoInterno.Contains(termo)
                        || x.Produto.Categoria!.Nome.Contains(termo))
            .Where(x => !categoriaId.HasValue || x.Produto!.CategoriaId == categoriaId.Value)
            .Where(x => !localizacaoId.HasValue || x.LocalizacaoEstoqueId == localizacaoId.Value);

        if (apenasBaixo == true)
        {
            query = query.Where(x => x.QuantidadeAtual <= x.Produto!.QuantidadeMinima);
        }

        return await query
            .OrderBy(x => x.Produto!.Nome)
            .Select(x => new StockBalanceItemDto(
                x.ProdutoId,
                x.Produto!.Nome,
                x.Produto.CodigoInterno,
                x.Produto.Categoria!.Nome,
                x.LocalizacaoEstoque!.Nome,
                x.QuantidadeAtual,
                x.QuantidadeReservada,
                x.QuantidadeDisponivel,
                x.Produto.QuantidadeMinima,
                x.Produto.QuantidadeMaxima,
                x.UltimaMovimentacaoEm))
            .ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }
}

public class MovimentacaoEstoqueService(
    IProdutoRepository produtoRepository,
    IProdutoEstoqueRepository estoqueRepository,
    IRepository<LocalizacaoEstoque> localizacaoRepository,
    IRepository<MotivoMovimentacao> motivoRepository,
    IRepository<TipoAjusteCadastro> tipoAjusteRepository,
    IParametroSistemaRepository parametroRepository,
    IMovimentacaoRepository movimentacaoRepository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : IMovimentacaoEstoqueService
{
    public async Task<PagedResult<MovementListItemDto>> GetPagedAsync(DateTime? dataInicio, DateTime? dataFim, Guid? produtoId, Guid? localizacaoId, string? usuario, string? tipoMovimentacao, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = movimentacaoRepository.Query()
            .Include(x => x.Produto)
            .Include(x => x.LocalizacaoOrigem)
            .Include(x => x.LocalizacaoDestino)
            .Include(x => x.UsuarioResponsavel)
            .AsQueryable();

        if (dataInicio.HasValue)
        {
            query = query.Where(x => x.DataMovimentacao >= dataInicio.Value);
        }

        if (dataFim.HasValue)
        {
            query = query.Where(x => x.DataMovimentacao <= dataFim.Value);
        }

        if (produtoId.HasValue)
        {
            query = query.Where(x => x.ProdutoId == produtoId.Value);
        }

        if (localizacaoId.HasValue)
        {
            query = query.Where(x => x.LocalizacaoOrigemId == localizacaoId.Value || x.LocalizacaoDestinoId == localizacaoId.Value);
        }

        if (!string.IsNullOrWhiteSpace(usuario))
        {
            query = query.Where(x => x.UsuarioResponsavel!.NomeCompleto.Contains(usuario));
        }

        if (Enum.TryParse<TipoMovimentacaoEstoque>(tipoMovimentacao, out var parsed))
        {
            query = query.Where(x => x.TipoMovimentacao == parsed);
        }

        return await query
            .OrderByDescending(x => x.DataMovimentacao)
            .Select(x => new MovementListItemDto(
                x.Id,
                x.DataMovimentacao,
                x.TipoMovimentacao,
                x.Produto!.Nome,
                x.LocalizacaoOrigem != null ? x.LocalizacaoOrigem.Nome : null,
                x.LocalizacaoDestino != null ? x.LocalizacaoDestino.Nome : null,
                x.Quantidade,
                x.Motivo,
                x.UsuarioResponsavel!.NomeCompleto,
                x.DocumentoReferencia,
                x.Aprovado))
            .ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ServiceResult> RegistrarAsync(CreateMovementCommand command, CancellationToken cancellationToken = default)
    {
        if (command.Quantidade <= 0)
        {
            return ServiceResult.Fail("A quantidade da movimentacao deve ser maior que zero.");
        }

        var parametros = await parametroRepository.ObterAtivoAsync(cancellationToken);
        var produto = await produtoRepository.Query(false).FirstOrDefaultAsync(x => x.Id == command.ProdutoId, cancellationToken);
        if (produto is null)
        {
            return ServiceResult.Fail("Produto nao encontrado.");
        }

        if (!produto.Ativo && !parametros.PermitirMovimentacaoProdutoInativo)
        {
            return ServiceResult.Fail("Produto inativo nao pode ser movimentado.");
        }

        if (produto.BloqueadoParaMovimentacao)
        {
            return ServiceResult.Fail("Produto bloqueado para movimentacao.");
        }

        if (produto.Perecivel && produto.ControlaValidade &&
            (command.TipoMovimentacao == TipoMovimentacaoEstoque.Entrada || command.TipoMovimentacao == TipoMovimentacaoEstoque.Reposicao) &&
            !command.DataValidade.HasValue)
        {
            return ServiceResult.Fail("Produtos pereciveis com controle de validade exigem data de validade na entrada.");
        }

        var localizacaoOrigem = await GetLocalizacaoAsync(command.LocalizacaoOrigemId, cancellationToken);
        var localizacaoDestino = await GetLocalizacaoAsync(command.LocalizacaoDestinoId, cancellationToken);
        if (command.LocalizacaoOrigemId.HasValue && localizacaoOrigem is null)
        {
            return ServiceResult.Fail("Localizacao de origem invalida ou inativa.");
        }

        if (command.LocalizacaoDestinoId.HasValue && localizacaoDestino is null)
        {
            return ServiceResult.Fail("Localizacao de destino invalida ou inativa.");
        }

        var motivoCadastro = command.MotivoMovimentacaoId.HasValue
            ? await motivoRepository.GetByIdAsync(command.MotivoMovimentacaoId.Value, cancellationToken)
            : null;

        if (motivoCadastro is not null && motivoCadastro.RequerDocumentoReferencia && string.IsNullOrWhiteSpace(command.DocumentoReferencia))
        {
            return ServiceResult.Fail("O motivo selecionado exige documento de referencia.");
        }

        TipoAjusteCadastro? tipoAjuste = null;
        var exigeAprovacao = false;

        if (command.TipoMovimentacao == TipoMovimentacaoEstoque.Transferencia)
        {
            if (!command.LocalizacaoOrigemId.HasValue || !command.LocalizacaoDestinoId.HasValue)
            {
                return ServiceResult.Fail("Transferencias exigem origem e destino.");
            }

            if (command.LocalizacaoOrigemId == command.LocalizacaoDestinoId)
            {
                return ServiceResult.Fail("A origem e o destino da transferencia devem ser diferentes.");
            }
        }

        if (command.TipoMovimentacao is TipoMovimentacaoEstoque.Saida or TipoMovimentacaoEstoque.Perda or TipoMovimentacaoEstoque.Avaria or TipoMovimentacaoEstoque.Vencimento)
        {
            if (!command.LocalizacaoOrigemId.HasValue)
            {
                return ServiceResult.Fail("Essa movimentacao exige localizacao de origem.");
            }
        }

        if (command.TipoMovimentacao is TipoMovimentacaoEstoque.Entrada or TipoMovimentacaoEstoque.Reposicao)
        {
            if (!command.LocalizacaoDestinoId.HasValue)
            {
                return ServiceResult.Fail("Essa movimentacao exige localizacao de destino.");
            }
        }

        if (command.TipoMovimentacao == TipoMovimentacaoEstoque.AjusteManual)
        {
            if (!command.TipoAjusteCadastroId.HasValue)
            {
                return ServiceResult.Fail("Selecione um tipo de ajuste.");
            }

            tipoAjuste = await tipoAjusteRepository.GetByIdAsync(command.TipoAjusteCadastroId.Value, cancellationToken);
            if (tipoAjuste is null || !tipoAjuste.Ativo)
            {
                return ServiceResult.Fail("Tipo de ajuste invalido.");
            }

            if ((tipoAjuste.ExigeJustificativa || parametros.ExigirJustificativaEmAjuste) && string.IsNullOrWhiteSpace(command.Observacao))
            {
                return ServiceResult.Fail("Ajustes exigem justificativa.");
            }

            exigeAprovacao = tipoAjuste.RequerAprovacaoGestor || Math.Abs(command.Quantidade) > parametros.LimiteAjusteSemAprovacao;
            if (exigeAprovacao && !command.AprovadoPorGestor)
            {
                return ServiceResult.Fail("Ajustes acima do limite exigem aprovacao do gestor.");
            }
        }

        try
        {
            await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await ProcessMovementAsync(command, produto, motivoCadastro, tipoAjuste, exigeAprovacao, cancellationToken);
            }, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            return ServiceResult.Fail(ex.Message);
        }

        await auditoriaService.RegistrarAsync(
            command.UsuarioResponsavelId,
            nameof(MovimentacaoEstoque),
            command.ProdutoId.ToString(),
            $"Movimentacao {command.TipoMovimentacao} registrada para o produto {produto.Nome}.",
            MapAuditAction(command.TipoMovimentacao),
            cancellationToken);

        return ServiceResult.Ok();
    }

    private async Task ProcessMovementAsync(CreateMovementCommand command, Produto produto, MotivoMovimentacao? motivoCadastro, TipoAjusteCadastro? tipoAjuste, bool exigeAprovacao, CancellationToken cancellationToken)
    {
        ProdutoEstoque? estoqueOrigem = null;
        ProdutoEstoque? estoqueDestino = null;

        if (command.LocalizacaoOrigemId.HasValue)
        {
            estoqueOrigem = await GetOrCreateStockAsync(command.ProdutoId, command.LocalizacaoOrigemId.Value, cancellationToken);
        }

        if (command.LocalizacaoDestinoId.HasValue)
        {
            estoqueDestino = await GetOrCreateStockAsync(command.ProdutoId, command.LocalizacaoDestinoId.Value, cancellationToken);
        }

        switch (command.TipoMovimentacao)
        {
            case TipoMovimentacaoEstoque.Entrada:
            case TipoMovimentacaoEstoque.Reposicao:
                estoqueDestino!.QuantidadeAtual += command.Quantidade;
                estoqueDestino.UltimaMovimentacaoEm = DateTime.UtcNow;
                estoqueRepository.Update(estoqueDestino);
                break;

            case TipoMovimentacaoEstoque.Saida:
            case TipoMovimentacaoEstoque.Perda:
            case TipoMovimentacaoEstoque.Avaria:
            case TipoMovimentacaoEstoque.Vencimento:
                ValidateAvailableStock(estoqueOrigem, command.Quantidade);
                estoqueOrigem!.QuantidadeAtual -= command.Quantidade;
                estoqueOrigem.UltimaMovimentacaoEm = DateTime.UtcNow;
                estoqueRepository.Update(estoqueOrigem);
                break;

            case TipoMovimentacaoEstoque.Transferencia:
                ValidateAvailableStock(estoqueOrigem, command.Quantidade);
                estoqueOrigem!.QuantidadeAtual -= command.Quantidade;
                estoqueOrigem.UltimaMovimentacaoEm = DateTime.UtcNow;
                estoqueDestino!.QuantidadeAtual += command.Quantidade;
                estoqueDestino.UltimaMovimentacaoEm = DateTime.UtcNow;
                estoqueRepository.Update(estoqueOrigem);
                estoqueRepository.Update(estoqueDestino);
                break;

            case TipoMovimentacaoEstoque.AjusteManual:
                var estoqueAlvo = estoqueDestino ?? estoqueOrigem;
                if (estoqueAlvo is null)
                {
                    throw new InvalidOperationException("Ajustes exigem uma localizacao de estoque.");
                }

                if (tipoAjuste is null)
                {
                    throw new InvalidOperationException("Tipo de ajuste nao encontrado.");
                }

                if (tipoAjuste.Natureza is TipoAjusteEstoque.Credito or TipoAjusteEstoque.Regularizacao or TipoAjusteEstoque.Inventario)
                {
                    estoqueAlvo.QuantidadeAtual += command.Quantidade;
                }
                else
                {
                    ValidateAvailableStock(estoqueAlvo, command.Quantidade);
                    estoqueAlvo.QuantidadeAtual -= command.Quantidade;
                }

                estoqueAlvo.UltimaMovimentacaoEm = DateTime.UtcNow;
                estoqueRepository.Update(estoqueAlvo);
                break;
        }

        await movimentacaoRepository.AddAsync(new MovimentacaoEstoque
        {
            ProdutoId = command.ProdutoId,
            TipoMovimentacao = command.TipoMovimentacao,
            LocalizacaoOrigemId = command.LocalizacaoOrigemId,
            LocalizacaoDestinoId = command.LocalizacaoDestinoId,
            Quantidade = command.Quantidade,
            UsuarioResponsavelId = command.UsuarioResponsavelId,
            DataMovimentacao = DateTime.UtcNow,
            Motivo = motivoCadastro?.Nome ?? command.Motivo,
            MotivoMovimentacaoId = command.MotivoMovimentacaoId,
            DocumentoReferencia = command.DocumentoReferencia,
            Observacao = command.Observacao,
            TipoAjusteCadastroId = command.TipoAjusteCadastroId,
            DataValidade = command.DataValidade,
            ExigiuAprovacao = exigeAprovacao,
            Aprovado = !exigeAprovacao || command.AprovadoPorGestor
        }, cancellationToken);
    }

    private async Task<LocalizacaoEstoque?> GetLocalizacaoAsync(Guid? id, CancellationToken cancellationToken)
    {
        if (!id.HasValue)
        {
            return null;
        }

        return await localizacaoRepository.Query(false).FirstOrDefaultAsync(x => x.Id == id.Value && x.Ativo, cancellationToken);
    }

    private async Task<ProdutoEstoque> GetOrCreateStockAsync(Guid produtoId, Guid localizacaoId, CancellationToken cancellationToken)
    {
        var stock = await estoqueRepository.ObterPorProdutoELocalizacaoAsync(produtoId, localizacaoId, cancellationToken);
        if (stock is not null)
        {
            return stock;
        }

        stock = new ProdutoEstoque
        {
            ProdutoId = produtoId,
            LocalizacaoEstoqueId = localizacaoId,
            QuantidadeAtual = 0,
            QuantidadeReservada = 0
        };

        await estoqueRepository.AddAsync(stock, cancellationToken);
        return stock;
    }

    private static void ValidateAvailableStock(ProdutoEstoque? stock, decimal quantity)
    {
        if (stock is null || stock.QuantidadeDisponivel < quantity)
        {
            throw new InvalidOperationException("Saldo insuficiente para concluir a movimentacao.");
        }
    }

    private static TipoAcaoAuditoria MapAuditAction(TipoMovimentacaoEstoque tipoMovimentacao)
    {
        return tipoMovimentacao switch
        {
            TipoMovimentacaoEstoque.Entrada => TipoAcaoAuditoria.Entrada,
            TipoMovimentacaoEstoque.Reposicao => TipoAcaoAuditoria.Entrada,
            TipoMovimentacaoEstoque.Saida => TipoAcaoAuditoria.Saida,
            TipoMovimentacaoEstoque.Transferencia => TipoAcaoAuditoria.Transferencia,
            _ => TipoAcaoAuditoria.Ajuste
        };
    }
}
