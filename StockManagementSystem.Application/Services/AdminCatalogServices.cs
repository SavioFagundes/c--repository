using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.DTOs;
using StockManagementSystem.Application.Extensions;
using StockManagementSystem.Application.Interfaces.Repositories;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Domain.Entities;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.Services;

public class CategoryService(
    IRepository<Categoria> repository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : ICategoryService
{
    public async Task<PagedResult<CategoryListItemDto>> GetPagedAsync(string? termo, bool? ativo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = repository.Query()
            .Include(x => x.Produtos)
            .Where(x => string.IsNullOrWhiteSpace(termo) || x.Nome.Contains(termo) || (x.Descricao ?? string.Empty).Contains(termo))
            .Where(x => !ativo.HasValue || x.Ativo == ativo.Value)
            .OrderBy(x => x.Nome)
            .Select(x => new CategoryListItemDto(x.Id, x.Nome, x.Descricao, x.Ativo, x.Produtos.Count, x.DataCriacao));

        return await query.ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ServiceResult<CategoryListItemDto>> SaveAsync(SaveCategoryCommand command, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        if (await repository.AnyAsync(x => x.Nome == command.Nome && x.Id != command.Id, cancellationToken))
        {
            return ServiceResult<CategoryListItemDto>.Fail("Ja existe uma categoria com esse nome.");
        }

        Categoria entity;
        var acao = TipoAcaoAuditoria.Criacao;

        if (command.Id.HasValue)
        {
            entity = await repository.GetByIdAsync(command.Id.Value, cancellationToken) ?? throw new InvalidOperationException("Categoria nao encontrada.");
            entity.Nome = command.Nome;
            entity.Descricao = command.Descricao;
            entity.Ativo = command.Ativo;
            repository.Update(entity);
            acao = TipoAcaoAuditoria.Edicao;
        }
        else
        {
            entity = new Categoria
            {
                Nome = command.Nome,
                Descricao = command.Descricao,
                Ativo = command.Ativo
            };
            await repository.AddAsync(entity, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(Categoria), entity.Id.ToString(), $"Categoria {entity.Nome} salva.", acao, cancellationToken);
        return ServiceResult<CategoryListItemDto>.Ok(new CategoryListItemDto(entity.Id, entity.Nome, entity.Descricao, entity.Ativo, 0, entity.DataCriacao));
    }

    public async Task<ServiceResult> ToggleStatusAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ServiceResult.Fail("Categoria nao encontrada.");
        }

        entity.Ativo = !entity.Ativo;
        repository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(Categoria), entity.Id.ToString(), $"Categoria {entity.Nome} {(entity.Ativo ? "ativada" : "inativada")}.", entity.Ativo ? TipoAcaoAuditoria.Ativacao : TipoAcaoAuditoria.Inativacao, cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<CategoryListItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await repository.Query()
            .Where(x => x.Id == id)
            .Select(x => new CategoryListItemDto(x.Id, x.Nome, x.Descricao, x.Ativo, x.Produtos.Count, x.DataCriacao))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default)
    {
        return await repository.Query()
            .Where(x => x.Ativo)
            .OrderBy(x => x.Nome)
            .Select(x => new LookupDto(x.Id, x.Nome))
            .ToListAsync(cancellationToken);
    }
}

public class FornecedorService(
    IRepository<Fornecedor> repository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : IFornecedorService
{
    public async Task<PagedResult<SupplierListItemDto>> GetPagedAsync(string? termo, bool? ativo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = repository.Query()
            .Where(x => string.IsNullOrWhiteSpace(termo) || x.RazaoSocial.Contains(termo) || x.NomeFantasia.Contains(termo) || x.Cnpj.Contains(termo))
            .Where(x => !ativo.HasValue || x.Ativo == ativo.Value)
            .OrderBy(x => x.NomeFantasia)
            .Select(x => new SupplierListItemDto(x.Id, x.RazaoSocial, x.NomeFantasia, x.Cnpj, x.Email, x.Telefone, x.Ativo));

        return await query.ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ServiceResult<SupplierListItemDto>> SaveAsync(SaveSupplierCommand command, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        if (await repository.AnyAsync(x => x.Cnpj == command.Cnpj && x.Id != command.Id, cancellationToken))
        {
            return ServiceResult<SupplierListItemDto>.Fail("Ja existe um fornecedor com esse CNPJ.");
        }

        Fornecedor entity;
        var acao = TipoAcaoAuditoria.Criacao;

        if (command.Id.HasValue)
        {
            entity = await repository.GetByIdAsync(command.Id.Value, cancellationToken) ?? throw new InvalidOperationException("Fornecedor nao encontrado.");
            entity.RazaoSocial = command.RazaoSocial;
            entity.NomeFantasia = command.NomeFantasia;
            entity.Cnpj = command.Cnpj;
            entity.Email = command.Email;
            entity.Telefone = command.Telefone;
            entity.Ativo = command.Ativo;
            repository.Update(entity);
            acao = TipoAcaoAuditoria.Edicao;
        }
        else
        {
            entity = new Fornecedor
            {
                RazaoSocial = command.RazaoSocial,
                NomeFantasia = command.NomeFantasia,
                Cnpj = command.Cnpj,
                Email = command.Email,
                Telefone = command.Telefone,
                Ativo = command.Ativo
            };
            await repository.AddAsync(entity, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(Fornecedor), entity.Id.ToString(), $"Fornecedor {entity.NomeFantasia} salvo.", acao, cancellationToken);
        return ServiceResult<SupplierListItemDto>.Ok(new SupplierListItemDto(entity.Id, entity.RazaoSocial, entity.NomeFantasia, entity.Cnpj, entity.Email, entity.Telefone, entity.Ativo));
    }

    public async Task<ServiceResult> ToggleStatusAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ServiceResult.Fail("Fornecedor nao encontrado.");
        }

        entity.Ativo = !entity.Ativo;
        repository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(Fornecedor), entity.Id.ToString(), $"Fornecedor {entity.NomeFantasia} {(entity.Ativo ? "ativado" : "inativado")}.", entity.Ativo ? TipoAcaoAuditoria.Ativacao : TipoAcaoAuditoria.Inativacao, cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<SupplierListItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await repository.Query()
            .Where(x => x.Id == id)
            .Select(x => new SupplierListItemDto(x.Id, x.RazaoSocial, x.NomeFantasia, x.Cnpj, x.Email, x.Telefone, x.Ativo))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default)
    {
        return await repository.Query()
            .Where(x => x.Ativo)
            .OrderBy(x => x.NomeFantasia)
            .Select(x => new LookupDto(x.Id, x.NomeFantasia))
            .ToListAsync(cancellationToken);
    }
}

public class UnidadeMedidaService(
    IRepository<UnidadeMedida> repository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : IUnidadeMedidaService
{
    public async Task<PagedResult<UnitListItemDto>> GetPagedAsync(string? termo, bool? ativo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = repository.Query()
            .Where(x => string.IsNullOrWhiteSpace(termo) || x.Nome.Contains(termo) || x.Sigla.Contains(termo))
            .Where(x => !ativo.HasValue || x.Ativo == ativo.Value)
            .OrderBy(x => x.Nome)
            .Select(x => new UnitListItemDto(x.Id, x.Nome, x.Sigla, x.Descricao, x.Ativo));

        return await query.ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ServiceResult<UnitListItemDto>> SaveAsync(SaveUnitCommand command, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        if (await repository.AnyAsync(x => (x.Nome == command.Nome || x.Sigla == command.Sigla) && x.Id != command.Id, cancellationToken))
        {
            return ServiceResult<UnitListItemDto>.Fail("Ja existe uma unidade com esse nome ou sigla.");
        }

        UnidadeMedida entity;
        var acao = TipoAcaoAuditoria.Criacao;

        if (command.Id.HasValue)
        {
            entity = await repository.GetByIdAsync(command.Id.Value, cancellationToken) ?? throw new InvalidOperationException("Unidade nao encontrada.");
            entity.Nome = command.Nome;
            entity.Sigla = command.Sigla;
            entity.Descricao = command.Descricao;
            entity.Ativo = command.Ativo;
            repository.Update(entity);
            acao = TipoAcaoAuditoria.Edicao;
        }
        else
        {
            entity = new UnidadeMedida
            {
                Nome = command.Nome,
                Sigla = command.Sigla,
                Descricao = command.Descricao,
                Ativo = command.Ativo
            };
            await repository.AddAsync(entity, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(UnidadeMedida), entity.Id.ToString(), $"Unidade {entity.Nome} salva.", acao, cancellationToken);
        return ServiceResult<UnitListItemDto>.Ok(new UnitListItemDto(entity.Id, entity.Nome, entity.Sigla, entity.Descricao, entity.Ativo));
    }

    public async Task<ServiceResult<UnitListItemDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dto = await repository.Query()
            .Where(x => x.Id == id)
            .Select(x => new UnitListItemDto(x.Id, x.Nome, x.Sigla, x.Descricao, x.Ativo))
            .FirstOrDefaultAsync(cancellationToken);

        return ServiceResult<UnitListItemDto?>.Ok(dto);
    }

    public async Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default)
    {
        return await repository.Query()
            .Where(x => x.Ativo)
            .OrderBy(x => x.Nome)
            .Select(x => new LookupDto(x.Id, $"{x.Nome} ({x.Sigla})"))
            .ToListAsync(cancellationToken);
    }
}

public class LocalizacaoEstoqueService(
    IRepository<LocalizacaoEstoque> repository,
    IRepository<ProdutoEstoque> estoqueRepository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : ILocalizacaoEstoqueService
{
    public async Task<PagedResult<LocationListItemDto>> GetPagedAsync(string? termo, bool? ativo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = repository.Query()
            .GroupJoin(
                estoqueRepository.Query(),
                location => location.Id,
                stock => stock.LocalizacaoEstoqueId,
                (location, stock) => new { location, total = stock.Count() })
            .Where(x => string.IsNullOrWhiteSpace(termo) || x.location.Nome.Contains(termo) || x.location.Codigo.Contains(termo))
            .Where(x => !ativo.HasValue || x.location.Ativo == ativo.Value)
            .OrderBy(x => x.location.Nome)
            .Select(x => new LocationListItemDto(x.location.Id, x.location.Nome, x.location.Codigo, x.location.Descricao, x.location.Ativo, x.total));

        return await query.ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ServiceResult<LocationListItemDto>> SaveAsync(SaveLocationCommand command, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        if (await repository.AnyAsync(x => x.Codigo == command.Codigo && x.Id != command.Id, cancellationToken))
        {
            return ServiceResult<LocationListItemDto>.Fail("Ja existe uma localizacao com esse codigo.");
        }

        LocalizacaoEstoque entity;
        var acao = TipoAcaoAuditoria.Criacao;

        if (command.Id.HasValue)
        {
            entity = await repository.GetByIdAsync(command.Id.Value, cancellationToken) ?? throw new InvalidOperationException("Localizacao nao encontrada.");
            entity.Nome = command.Nome;
            entity.Codigo = command.Codigo;
            entity.Descricao = command.Descricao;
            entity.Ativo = command.Ativo;
            repository.Update(entity);
            acao = TipoAcaoAuditoria.Edicao;
        }
        else
        {
            entity = new LocalizacaoEstoque
            {
                Nome = command.Nome,
                Codigo = command.Codigo,
                Descricao = command.Descricao,
                Ativo = command.Ativo
            };
            await repository.AddAsync(entity, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(LocalizacaoEstoque), entity.Id.ToString(), $"Localizacao {entity.Nome} salva.", acao, cancellationToken);
        return ServiceResult<LocationListItemDto>.Ok(new LocationListItemDto(entity.Id, entity.Nome, entity.Codigo, entity.Descricao, entity.Ativo, 0));
    }

    public async Task<ServiceResult<LocationListItemDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dto = await repository.Query()
            .Where(x => x.Id == id)
            .Select(x => new LocationListItemDto(x.Id, x.Nome, x.Codigo, x.Descricao, x.Ativo, 0))
            .FirstOrDefaultAsync(cancellationToken);

        return ServiceResult<LocationListItemDto?>.Ok(dto);
    }

    public async Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default)
    {
        return await repository.Query()
            .Where(x => x.Ativo)
            .OrderBy(x => x.Nome)
            .Select(x => new LookupDto(x.Id, $"{x.Codigo} - {x.Nome}"))
            .ToListAsync(cancellationToken);
    }
}

public class MotivoMovimentacaoService(
    IRepository<MotivoMovimentacao> repository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : IMotivoMovimentacaoService
{
    public async Task<PagedResult<MovementReasonListItemDto>> GetPagedAsync(string? termo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = repository.Query()
            .Where(x => string.IsNullOrWhiteSpace(termo) || x.Nome.Contains(termo))
            .OrderBy(x => x.TipoMovimentacao)
            .ThenBy(x => x.Nome)
            .Select(x => new MovementReasonListItemDto(x.Id, x.Nome, x.TipoMovimentacao.ToString(), x.Critico, x.RequerDocumentoReferencia, x.Ativo));

        return await query.ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ServiceResult<MovementReasonListItemDto>> SaveAsync(SaveMovementReasonCommand command, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        if (await repository.AnyAsync(x => x.Nome == command.Nome && x.TipoMovimentacao == command.TipoMovimentacao && x.Id != command.Id, cancellationToken))
        {
            return ServiceResult<MovementReasonListItemDto>.Fail("Ja existe um motivo com esse nome para o tipo informado.");
        }

        MotivoMovimentacao entity;
        var acao = TipoAcaoAuditoria.Criacao;

        if (command.Id.HasValue)
        {
            entity = await repository.GetByIdAsync(command.Id.Value, cancellationToken) ?? throw new InvalidOperationException("Motivo nao encontrado.");
            entity.Nome = command.Nome;
            entity.Descricao = command.Descricao;
            entity.TipoMovimentacao = command.TipoMovimentacao;
            entity.Critico = command.Critico;
            entity.RequerDocumentoReferencia = command.RequerDocumentoReferencia;
            entity.Ativo = command.Ativo;
            repository.Update(entity);
            acao = TipoAcaoAuditoria.Edicao;
        }
        else
        {
            entity = new MotivoMovimentacao
            {
                Nome = command.Nome,
                Descricao = command.Descricao,
                TipoMovimentacao = command.TipoMovimentacao,
                Critico = command.Critico,
                RequerDocumentoReferencia = command.RequerDocumentoReferencia,
                Ativo = command.Ativo
            };
            await repository.AddAsync(entity, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(MotivoMovimentacao), entity.Id.ToString(), $"Motivo {entity.Nome} salvo.", acao, cancellationToken);
        return ServiceResult<MovementReasonListItemDto>.Ok(new MovementReasonListItemDto(entity.Id, entity.Nome, entity.TipoMovimentacao.ToString(), entity.Critico, entity.RequerDocumentoReferencia, entity.Ativo));
    }

    public async Task<ServiceResult<MovementReasonListItemDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dto = await repository.Query()
            .Where(x => x.Id == id)
            .Select(x => new MovementReasonListItemDto(x.Id, x.Nome, x.TipoMovimentacao.ToString(), x.Critico, x.RequerDocumentoReferencia, x.Ativo))
            .FirstOrDefaultAsync(cancellationToken);

        return ServiceResult<MovementReasonListItemDto?>.Ok(dto);
    }

    public async Task<IReadOnlyCollection<LookupDto>> GetByTypeAsync(string tipoMovimentacao, CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<TipoMovimentacaoEstoque>(tipoMovimentacao, out var parsed))
        {
            return [];
        }

        return await repository.Query()
            .Where(x => x.Ativo && x.TipoMovimentacao == parsed)
            .OrderBy(x => x.Nome)
            .Select(x => new LookupDto(x.Id, x.Nome))
            .ToListAsync(cancellationToken);
    }
}

public class TipoAjusteService(
    IRepository<TipoAjusteCadastro> repository,
    IUnitOfWork unitOfWork,
    IAuditoriaService auditoriaService) : ITipoAjusteService
{
    public async Task<PagedResult<AdjustmentTypeListItemDto>> GetPagedAsync(string? termo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = repository.Query()
            .Where(x => string.IsNullOrWhiteSpace(termo) || x.Nome.Contains(termo))
            .OrderBy(x => x.Nome)
            .Select(x => new AdjustmentTypeListItemDto(x.Id, x.Nome, x.Natureza.ToString(), x.ExigeJustificativa, x.RequerAprovacaoGestor, x.Ativo));

        return await query.ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ServiceResult<AdjustmentTypeListItemDto>> SaveAsync(SaveAdjustmentTypeCommand command, Guid usuarioId, CancellationToken cancellationToken = default)
    {
        if (await repository.AnyAsync(x => x.Nome == command.Nome && x.Id != command.Id, cancellationToken))
        {
            return ServiceResult<AdjustmentTypeListItemDto>.Fail("Ja existe um tipo de ajuste com esse nome.");
        }

        TipoAjusteCadastro entity;
        var acao = TipoAcaoAuditoria.Criacao;

        if (command.Id.HasValue)
        {
            entity = await repository.GetByIdAsync(command.Id.Value, cancellationToken) ?? throw new InvalidOperationException("Tipo de ajuste nao encontrado.");
            entity.Nome = command.Nome;
            entity.Descricao = command.Descricao;
            entity.Natureza = command.Natureza;
            entity.ExigeJustificativa = command.ExigeJustificativa;
            entity.RequerAprovacaoGestor = command.RequerAprovacaoGestor;
            entity.Ativo = command.Ativo;
            repository.Update(entity);
            acao = TipoAcaoAuditoria.Edicao;
        }
        else
        {
            entity = new TipoAjusteCadastro
            {
                Nome = command.Nome,
                Descricao = command.Descricao,
                Natureza = command.Natureza,
                ExigeJustificativa = command.ExigeJustificativa,
                RequerAprovacaoGestor = command.RequerAprovacaoGestor,
                Ativo = command.Ativo
            };
            await repository.AddAsync(entity, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditoriaService.RegistrarAsync(usuarioId, nameof(TipoAjusteCadastro), entity.Id.ToString(), $"Tipo de ajuste {entity.Nome} salvo.", acao, cancellationToken);
        return ServiceResult<AdjustmentTypeListItemDto>.Ok(new AdjustmentTypeListItemDto(entity.Id, entity.Nome, entity.Natureza.ToString(), entity.ExigeJustificativa, entity.RequerAprovacaoGestor, entity.Ativo));
    }

    public async Task<ServiceResult<AdjustmentTypeListItemDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dto = await repository.Query()
            .Where(x => x.Id == id)
            .Select(x => new AdjustmentTypeListItemDto(x.Id, x.Nome, x.Natureza.ToString(), x.ExigeJustificativa, x.RequerAprovacaoGestor, x.Ativo))
            .FirstOrDefaultAsync(cancellationToken);

        return ServiceResult<AdjustmentTypeListItemDto?>.Ok(dto);
    }

    public async Task<IReadOnlyCollection<LookupDto>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await repository.Query()
            .Where(x => x.Ativo)
            .OrderBy(x => x.Nome)
            .Select(x => new LookupDto(x.Id, x.Nome))
            .ToListAsync(cancellationToken);
    }
}
