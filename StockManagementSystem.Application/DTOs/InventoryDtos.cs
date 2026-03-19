using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.DTOs;

public record InventoryListItemDto(Guid Id, string Nome, DateTime DataAbertura, DateTime? DataFechamento, StatusInventario Status, string Responsavel, int QuantidadeItens, bool RequerAprovacaoGestor);

public record InventoryItemDto(Guid Id, Guid ProdutoId, Guid LocalizacaoEstoqueId, string Produto, string Localizacao, decimal QuantidadeSistema, decimal QuantidadeContada, decimal Divergencia, string? MotivoAjuste, bool Ajustado, bool RequerAprovacaoGestor, Guid? TipoAjusteCadastroId);

public class InventoryDetailsDto
{
    public Guid Id { get; init; }

    public string Nome { get; init; } = string.Empty;

    public DateTime DataAbertura { get; init; }

    public DateTime? DataFechamento { get; init; }

    public StatusInventario Status { get; init; }

    public string Responsavel { get; init; } = string.Empty;

    public string? Observacao { get; init; }

    public bool RequerAprovacaoGestor { get; init; }

    public IReadOnlyCollection<InventoryItemDto> Itens { get; init; } = [];
}
