using Microsoft.AspNetCore.Mvc.Rendering;
using StockManagementSystem.Application.DTOs;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace StockManagementSystem.Web.ViewModels;

public class StockIndexViewModel
{
    public string? Termo { get; init; }
    public Guid? CategoriaId { get; init; }
    public Guid? LocalizacaoId { get; init; }
    public bool? ApenasBaixo { get; init; }
    public IReadOnlyCollection<StockBalanceItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
    public List<SelectListItem> Categorias { get; init; } = [];
    public List<SelectListItem> Localizacoes { get; init; } = [];
}

public class MovementIndexViewModel
{
    public DateTime? DataInicio { get; init; }
    public DateTime? DataFim { get; init; }
    public Guid? ProdutoId { get; init; }
    public Guid? LocalizacaoId { get; init; }
    public string? Usuario { get; init; }
    public string? TipoMovimentacao { get; init; }
    public IReadOnlyCollection<MovementListItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
    public List<SelectListItem> Produtos { get; init; } = [];
    public List<SelectListItem> Localizacoes { get; init; } = [];
}

public class MovementFormViewModel
{
    public TipoMovimentacaoEstoque TipoMovimentacao { get; set; }
    [Required]
    public Guid ProdutoId { get; set; }
    public Guid? LocalizacaoOrigemId { get; set; }
    public Guid? LocalizacaoDestinoId { get; set; }
    [Range(0.01, 999999)]
    public decimal Quantidade { get; set; }
    [Required]
    public string Motivo { get; set; } = string.Empty;
    public Guid? MotivoMovimentacaoId { get; set; }
    public Guid? TipoAjusteCadastroId { get; set; }
    public string? DocumentoReferencia { get; set; }
    public string? Observacao { get; set; }
    public DateTime? DataValidade { get; set; }
    public bool AprovadoPorGestor { get; set; }
    public LookupListsViewModel Lookups { get; set; } = new();
}

public class InventoryIndexViewModel
{
    public string? Termo { get; init; }
    public IReadOnlyCollection<InventoryListItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
}

public class InventoryFormViewModel
{
    [Required]
    public string Nome { get; set; } = string.Empty;
    public string? Observacao { get; set; }
}

public class InventoryCountItemViewModel
{
    public Guid InventarioId { get; set; }
    [Required]
    public Guid ProdutoId { get; set; }
    [Required]
    public Guid LocalizacaoEstoqueId { get; set; }
    [Range(0, 999999)]
    public decimal QuantidadeContada { get; set; }
    public string? MotivoAjuste { get; set; }
    public Guid? TipoAjusteCadastroId { get; set; }
    public LookupListsViewModel Lookups { get; set; } = new();
}

public class InventoryDetailsViewModel
{
    public InventoryDetailsDto Inventory { get; init; } = new();
    public InventoryCountItemViewModel CountForm { get; init; } = new();
}

public class AuditIndexViewModel
{
    public string? Termo { get; init; }
    public IReadOnlyCollection<AuditLogDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
}

public class ParametersViewModel
{
    [Range(0, 999999)]
    public decimal LimiteAjusteSemAprovacao { get; set; }
    [Range(1, 365)]
    public int DiasSemMovimentacaoParaAlerta { get; set; }
    public bool PermitirMovimentacaoProdutoInativo { get; set; }
    public bool ExigirJustificativaEmAjuste { get; set; }
    public bool Ativo { get; set; }
}

public class ReportsViewModel
{
    public ReportFilterCommand Filter { get; init; } = new(null, null, null, null, null, null, null, null, false, false);
    public ReportResultDto? Result { get; init; }
    public LookupListsViewModel Lookups { get; init; } = new();
}
