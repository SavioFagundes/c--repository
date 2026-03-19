using Microsoft.AspNetCore.Mvc.Rendering;
using StockManagementSystem.Application.DTOs;
using StockManagementSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace StockManagementSystem.Web.ViewModels;

public class CategoryIndexViewModel
{
    public string? Termo { get; init; }
    public bool? Ativo { get; init; }
    public IReadOnlyCollection<CategoryListItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
}

public class CategoryFormViewModel
{
    public Guid? Id { get; set; }
    [Required]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;
    [StringLength(400)]
    public string? Descricao { get; set; }
    public bool Ativo { get; set; } = true;
}

public class SupplierIndexViewModel
{
    public string? Termo { get; init; }
    public bool? Ativo { get; init; }
    public IReadOnlyCollection<SupplierListItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
}

public class SupplierFormViewModel
{
    public Guid? Id { get; set; }
    [Required]
    public string RazaoSocial { get; set; } = string.Empty;
    [Required]
    public string NomeFantasia { get; set; } = string.Empty;
    [Required]
    public string Cnpj { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Telefone { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
}

public class UnitIndexViewModel
{
    public string? Termo { get; init; }
    public bool? Ativo { get; init; }
    public IReadOnlyCollection<UnitListItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
}

public class UnitFormViewModel
{
    public Guid? Id { get; set; }
    [Required]
    public string Nome { get; set; } = string.Empty;
    [Required]
    public string Sigla { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativo { get; set; } = true;
}

public class LocationIndexViewModel
{
    public string? Termo { get; init; }
    public bool? Ativo { get; init; }
    public IReadOnlyCollection<LocationListItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
}

public class LocationFormViewModel
{
    public Guid? Id { get; set; }
    [Required]
    public string Nome { get; set; } = string.Empty;
    [Required]
    public string Codigo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativo { get; set; } = true;
}

public class MovementReasonIndexViewModel
{
    public string? Termo { get; init; }
    public IReadOnlyCollection<MovementReasonListItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
}

public class MovementReasonFormViewModel
{
    public Guid? Id { get; set; }
    [Required]
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public TipoMovimentacaoEstoque TipoMovimentacao { get; set; }
    public bool Critico { get; set; }
    public bool RequerDocumentoReferencia { get; set; }
    public bool Ativo { get; set; } = true;
}

public class AdjustmentTypeIndexViewModel
{
    public string? Termo { get; init; }
    public IReadOnlyCollection<AdjustmentTypeListItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
}

public class AdjustmentTypeFormViewModel
{
    public Guid? Id { get; set; }
    [Required]
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public TipoAjusteEstoque Natureza { get; set; }
    public bool ExigeJustificativa { get; set; }
    public bool RequerAprovacaoGestor { get; set; }
    public bool Ativo { get; set; } = true;
}

public class ProductIndexViewModel
{
    public string? Termo { get; init; }
    public Guid? CategoriaId { get; init; }
    public bool? Ativo { get; init; }
    public bool? EstoqueBaixo { get; init; }
    public IReadOnlyCollection<ProductListItemDto> Items { get; init; } = [];
    public PaginationViewModel Pagination { get; init; } = new();
    public List<SelectListItem> Categorias { get; init; } = [];
}

public class ProductFormViewModel
{
    public Guid? Id { get; set; }
    [Required]
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    [Required]
    public string CodigoInterno { get; set; } = string.Empty;
    [Required]
    public string Sku { get; set; } = string.Empty;
    public string? CodigoBarras { get; set; }
    [Required]
    public Guid CategoriaId { get; set; }
    [Required]
    public Guid UnidadeMedidaId { get; set; }
    public Guid? FornecedorPrincipalId { get; set; }
    [Range(0, 999999)]
    public decimal QuantidadeMinima { get; set; }
    [Range(0.01, 999999)]
    public decimal QuantidadeMaxima { get; set; }
    [Range(0, 999999)]
    public decimal EstoqueIdeal { get; set; }
    public bool Perecivel { get; set; }
    public bool ControlaValidade { get; set; }
    public bool Ativo { get; set; } = true;
    public bool BloqueadoParaMovimentacao { get; set; }
    public List<SelectListItem> Categorias { get; set; } = [];
    public List<SelectListItem> UnidadesMedida { get; set; } = [];
    public List<SelectListItem> Fornecedores { get; set; } = [];
}
