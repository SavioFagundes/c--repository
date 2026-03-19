using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.Commands;

public record SaveCategoryCommand(Guid? Id, string Nome, string? Descricao, bool Ativo);

public record SaveSupplierCommand(Guid? Id, string RazaoSocial, string NomeFantasia, string Cnpj, string Email, string Telefone, bool Ativo);

public record SaveUnitCommand(Guid? Id, string Nome, string Sigla, string? Descricao, bool Ativo);

public record SaveLocationCommand(Guid? Id, string Nome, string Codigo, string? Descricao, bool Ativo);

public record SaveMovementReasonCommand(Guid? Id, string Nome, string? Descricao, TipoMovimentacaoEstoque TipoMovimentacao, bool Critico, bool RequerDocumentoReferencia, bool Ativo);

public record SaveAdjustmentTypeCommand(Guid? Id, string Nome, string? Descricao, TipoAjusteEstoque Natureza, bool ExigeJustificativa, bool RequerAprovacaoGestor, bool Ativo);

public record SaveProductCommand(
    Guid? Id,
    string Nome,
    string? Descricao,
    string CodigoInterno,
    string Sku,
    string? CodigoBarras,
    Guid CategoriaId,
    Guid UnidadeMedidaId,
    Guid? FornecedorPrincipalId,
    decimal QuantidadeMinima,
    decimal QuantidadeMaxima,
    decimal EstoqueIdeal,
    bool Perecivel,
    bool ControlaValidade,
    bool Ativo,
    bool BloqueadoParaMovimentacao);

public record SaveSystemParametersCommand(decimal LimiteAjusteSemAprovacao, int DiasSemMovimentacaoParaAlerta, bool PermitirMovimentacaoProdutoInativo, bool ExigirJustificativaEmAjuste, bool Ativo);
