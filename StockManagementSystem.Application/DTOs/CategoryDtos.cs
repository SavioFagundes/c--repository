namespace StockManagementSystem.Application.DTOs;

public record CategoryListItemDto(Guid Id, string Nome, string? Descricao, bool Ativo, int TotalProdutos, DateTime DataCriacao);

public record SupplierListItemDto(Guid Id, string RazaoSocial, string NomeFantasia, string Cnpj, string Email, string Telefone, bool Ativo);

public record UnitListItemDto(Guid Id, string Nome, string Sigla, string? Descricao, bool Ativo);

public record LocationListItemDto(Guid Id, string Nome, string Codigo, string? Descricao, bool Ativo, int TotalEstoques);

public record MovementReasonListItemDto(Guid Id, string Nome, string TipoMovimentacao, bool Critico, bool RequerDocumentoReferencia, bool Ativo);

public record AdjustmentTypeListItemDto(Guid Id, string Nome, string Natureza, bool ExigeJustificativa, bool RequerAprovacaoGestor, bool Ativo);
