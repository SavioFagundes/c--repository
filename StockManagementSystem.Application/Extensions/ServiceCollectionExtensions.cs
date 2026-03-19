using Microsoft.Extensions.DependencyInjection;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Application.Services;

namespace StockManagementSystem.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuditoriaService, AuditoriaService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IFornecedorService, FornecedorService>();
        services.AddScoped<IUnidadeMedidaService, UnidadeMedidaService>();
        services.AddScoped<ILocalizacaoEstoqueService, LocalizacaoEstoqueService>();
        services.AddScoped<IMotivoMovimentacaoService, MotivoMovimentacaoService>();
        services.AddScoped<ITipoAjusteService, TipoAjusteService>();
        services.AddScoped<IProdutoService, ProdutoService>();
        services.AddScoped<IParametroSistemaService, ParametroSistemaService>();
        services.AddScoped<IEstoqueService, EstoqueService>();
        services.AddScoped<IMovimentacaoEstoqueService, MovimentacaoEstoqueService>();
        services.AddScoped<IInventarioService, InventarioService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IRelatorioService, RelatorioService>();

        return services;
    }
}
