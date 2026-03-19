namespace StockManagementSystem.Domain.Contracts;

public static class UserRoles
{
    public const string Administrador = "Administrador";
    public const string OperadorEstoque = "Operador de Estoque";
    public const string Gestor = "Gestor";

    public static readonly string[] All = [Administrador, OperadorEstoque, Gestor];
}
