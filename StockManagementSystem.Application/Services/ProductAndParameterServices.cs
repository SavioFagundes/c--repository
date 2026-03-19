using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.DTOs;
using StockManagementSystem.Application.Extensions;
using StockManagementSystem.Application.Interfaces.Repositories;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Domain.Entities;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.Services;

public class ProdutoService(
    IProdutoRepository repository,
    IRepository<Categoria> categoriaRepository,
    IRepository<UnidadeMedida> unidadeRepository,
    IRepository<Fornecedor> fornecedorRepository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : IProdutoService
{
    public async Task<PagedResult<ProductListItemDto>> GetPagedAsync(string? termo, Guid? categoriaId, bool? ativo, bool? estoqueBaixo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = repository.Query()
            .Include(x => x.Categoria)
            .Include(x => x.UnidadeMedida)
            .Include(x => x.FornecedorPrincipal)
            .Include(x => x.Estoques)
            .Where(x => string.IsNullOrWhiteSpace(termo) || x.Nome.Contains(termo) || x.CodigoInterno.Contains(termo) || x.SKU.Contains(termo))
            .Where(x => !categoriaId.HasValue || x.CategoriaId == categoriaId.Value)
            .Where(x => !ativo.HasValue || x.Ativo == ativo.Value);

        if (estoqueBaixo == true)
        {
            query = query.Where(x => x.Estoques.Sum(stock => stock.QuantidadeAtual) <= x.QuantidadeMinima);
        }

        return await query
            .OrderBy(x => x.Nome)
            .Select(x => new ProductListItemDto(
                x.Id,
                x.Nome,
                x.CodigoInterno,
                x.SKU,
                x.Categoria!.Nome,
                x.UnidadeMedida!.Sigla,
                x.FornecedorPrincipal != null ? x.FornecedorPrincipal.NomeFantasia : null,
                x.Estoques.Sum(stock => stock.QuantidadeAtual),
                x.QuantidadeMinima,
                x.QuantidadeMaxima,
                x.Ativo,
                x.BloqueadoParaMovimentacao))
            .ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ServiceResult<ProductFormDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetDetalhadoAsync(id, cancellationToken);
        if (entity is null)
        {
            return ServiceResult<ProductFormDto?>.Ok(null);
        }

        return ServiceResult<ProductFormDto?>.Ok(ToFormDto(entity));
    }

    public async Task<ServiceResult<ProductFormDto>> SaveAsync(SaveProductCommand command, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        if (command.QuantidadeMinima < 0 || command.QuantidadeMaxima <= 0 || command.EstoqueIdeal < 0)
        {
            return ServiceResult<ProductFormDto>.Fail("Os niveis de estoque precisam ser maiores ou iguais a zero.");
        }

        if (command.QuantidadeMaxima < command.QuantidadeMinima)
        {
            return ServiceResult<ProductFormDto>.Fail("A quantidade maxima nao pode ser menor que a minima.");
        }

        if (!await categoriaRepository.AnyAsync(x => x.Id == command.CategoriaId && x.Ativo, cancellationToken))
        {
            return ServiceResult<ProductFormDto>.Fail("Categoria invalida.");
        }

        if (!await unidadeRepository.AnyAsync(x => x.Id == command.UnidadeMedidaId && x.Ativo, cancellationToken))
        {
            return ServiceResult<ProductFormDto>.Fail("Unidade de medida invalida.");
        }

        if (command.FornecedorPrincipalId.HasValue && !await fornecedorRepository.AnyAsync(x => x.Id == command.FornecedorPrincipalId.Value && x.Ativo, cancellationToken))
        {
            return ServiceResult<ProductFormDto>.Fail("Fornecedor principal invalido.");
        }

        if (await repository.AnyAsync(x => (x.CodigoInterno == command.CodigoInterno || x.SKU == command.Sku) && x.Id != command.Id, cancellationToken))
        {
            return ServiceResult<ProductFormDto>.Fail("Codigo interno ou SKU ja cadastrado.");
        }

        Produto entity;
        var acao = TipoAcaoAuditoria.Criacao;

        if (command.Id.HasValue)
        {
            entity = await repository.GetByIdAsync(command.Id.Value, cancellationToken) ?? throw new InvalidOperationException("Produto nao encontrado.");
            ApplyCommand(entity, command);
            repository.Update(entity);
            acao = TipoAcaoAuditoria.Edicao;
        }
        else
        {
            entity = new Produto();
            ApplyCommand(entity, command);
            await repository.AddAsync(entity, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(Produto), entity.Id.ToString(), $"Produto {entity.Nome} salvo.", acao, cancellationToken);
        return ServiceResult<ProductFormDto>.Ok(ToFormDto(entity));
    }

    public async Task<ServiceResult> ToggleStatusAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ServiceResult.Fail("Produto nao encontrado.");
        }

        entity.Ativo = !entity.Ativo;
        repository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(Produto), entity.Id.ToString(), $"Produto {entity.Nome} {(entity.Ativo ? "ativado" : "inativado")}.", entity.Ativo ? TipoAcaoAuditoria.Ativacao : TipoAcaoAuditoria.Inativacao, cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default)
    {
        return await repository.Query()
            .Where(x => x.Ativo && !x.BloqueadoParaMovimentacao)
            .OrderBy(x => x.Nome)
            .Select(x => new LookupDto(x.Id, $"{x.CodigoInterno} - {x.Nome}"))
            .ToListAsync(cancellationToken);
    }

    private static void ApplyCommand(Produto entity, SaveProductCommand command)
    {
        entity.Nome = command.Nome;
        entity.Descricao = command.Descricao;
        entity.CodigoInterno = command.CodigoInterno;
        entity.SKU = command.Sku;
        entity.CodigoBarras = command.CodigoBarras;
        entity.CategoriaId = command.CategoriaId;
        entity.UnidadeMedidaId = command.UnidadeMedidaId;
        entity.FornecedorPrincipalId = command.FornecedorPrincipalId;
        entity.QuantidadeMinima = command.QuantidadeMinima;
        entity.QuantidadeMaxima = command.QuantidadeMaxima;
        entity.EstoqueIdeal = command.EstoqueIdeal;
        entity.Perecivel = command.Perecivel;
        entity.ControlaValidade = command.ControlaValidade;
        entity.Ativo = command.Ativo;
        entity.BloqueadoParaMovimentacao = command.BloqueadoParaMovimentacao;
    }

    private static ProductFormDto ToFormDto(Produto entity)
    {
        return new ProductFormDto
        {
            Id = entity.Id,
            Nome = entity.Nome,
            Descricao = entity.Descricao,
            CodigoInterno = entity.CodigoInterno,
            Sku = entity.SKU,
            CodigoBarras = entity.CodigoBarras,
            CategoriaId = entity.CategoriaId,
            UnidadeMedidaId = entity.UnidadeMedidaId,
            FornecedorPrincipalId = entity.FornecedorPrincipalId,
            QuantidadeMinima = entity.QuantidadeMinima,
            QuantidadeMaxima = entity.QuantidadeMaxima,
            EstoqueIdeal = entity.EstoqueIdeal,
            Perecivel = entity.Perecivel,
            ControlaValidade = entity.ControlaValidade,
            Ativo = entity.Ativo,
            BloqueadoParaMovimentacao = entity.BloqueadoParaMovimentacao
        };
    }
}

public class ParametroSistemaService(
    IParametroSistemaRepository repository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : IParametroSistemaService
{
    public async Task<SaveSystemParametersCommand> GetAsync(CancellationToken cancellationToken = default)
    {
        var entity = await repository.ObterAtivoAsync(cancellationToken);
        return new SaveSystemParametersCommand(
            entity.LimiteAjusteSemAprovacao,
            entity.DiasSemMovimentacaoParaAlerta,
            entity.PermitirMovimentacaoProdutoInativo,
            entity.ExigirJustificativaEmAjuste,
            entity.Ativo);
    }

    public async Task<ServiceResult> SaveAsync(SaveSystemParametersCommand command, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var entity = await repository.ObterAtivoAsync(cancellationToken);
        entity.LimiteAjusteSemAprovacao = command.LimiteAjusteSemAprovacao;
        entity.DiasSemMovimentacaoParaAlerta = command.DiasSemMovimentacaoParaAlerta;
        entity.PermitirMovimentacaoProdutoInativo = command.PermitirMovimentacaoProdutoInativo;
        entity.ExigirJustificativaEmAjuste = command.ExigirJustificativaEmAjuste;
        entity.Ativo = command.Ativo;

        repository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(ParametroSistema), entity.Id.ToString(), "Parametros do sistema atualizados.", TipoAcaoAuditoria.Parametro, cancellationToken);
        return ServiceResult.Ok();
    }
}
