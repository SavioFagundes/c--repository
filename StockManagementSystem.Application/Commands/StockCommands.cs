using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.Commands;

public record CreateMovementCommand(
    TipoMovimentacaoEstoque TipoMovimentacao,
    Guid ProdutoId,
    Guid? LocalizacaoOrigemId,
    Guid? LocalizacaoDestinoId,
    decimal Quantidade,
    string Motivo,
    Guid? MotivoMovimentacaoId,
    Guid? TipoAjusteCadastroId,
    string? DocumentoReferencia,
    string? Observacao,
    DateTime? DataValidade,
    bool AprovadoPorGestor,
    Guid UsuarioResponsavelId);

public record CreateInventoryCommand(string Nome, string? Observacao, Guid UsuarioResponsavelId);

public record CountInventoryItemCommand(Guid InventarioId, Guid ProdutoId, Guid LocalizacaoEstoqueId, decimal QuantidadeContada, string? MotivoAjuste, Guid? TipoAjusteCadastroId);

public record FinalizeInventoryCommand(Guid InventarioId, Guid UsuarioResponsavelId, bool AprovadoPorGestor);

public record ReportFilterCommand(DateTime? DataInicio, DateTime? DataFim, Guid? ProdutoId, Guid? CategoriaId, Guid? FornecedorId, TipoMovimentacaoEstoque? TipoMovimentacao, Guid? LocalizacaoId, Guid? UsuarioId, bool ApenasEstoqueBaixo, bool ApenasProdutosInativos);
