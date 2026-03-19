using StockManagementSystem.Domain.Common;

namespace StockManagementSystem.Domain.Entities;

public class Fornecedor : SoftDeletableEntity
{
    public string RazaoSocial { get; set; } = string.Empty;

    public string NomeFantasia { get; set; } = string.Empty;

    public string Cnpj { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public ICollection<Produto> ProdutosPrincipais { get; set; } = new List<Produto>();
}
