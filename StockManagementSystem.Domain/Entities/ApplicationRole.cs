using Microsoft.AspNetCore.Identity;

namespace StockManagementSystem.Domain.Entities;

public class ApplicationRole : IdentityRole<Guid>
{
    public string? Descricao { get; set; }
}
