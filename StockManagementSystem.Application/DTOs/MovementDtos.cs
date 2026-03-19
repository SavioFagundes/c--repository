using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.DTOs;

public record MovementListItemDto(
    Guid Id,
    DateTime DataMovimentacao,
    TipoMovimentacaoEstoque TipoMovimentacao,
    string Produto,
    string? LocalizacaoOrigem,
    string? LocalizacaoDestino,
    decimal Quantidade,
    string Motivo,
    string UsuarioResponsavel,
    string? DocumentoReferencia,
    bool Aprovado);
