using StockManagementSystem.Application.Extensions;
using StockManagementSystem.Domain.Contracts;
using StockManagementSystem.Infrastructure.Extensions;
using StockManagementSystem.Infrastructure.Seeding;
using StockManagementSystem.Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administracao", policy => policy.RequireRole(UserRoles.Administrador));
    options.AddPolicy("OperacaoEstoque", policy => policy.RequireRole(UserRoles.Administrador, UserRoles.OperadorEstoque));
    options.AddPolicy("VisualizacaoGestao", policy => policy.RequireRole(UserRoles.Administrador, UserRoles.Gestor));
    options.AddPolicy("EstoqueLeitura", policy => policy.RequireRole(UserRoles.Administrador, UserRoles.OperadorEstoque, UserRoles.Gestor));
    options.AddPolicy("AprovacaoGestor", policy => policy.RequireRole(UserRoles.Administrador, UserRoles.Gestor));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

app.Run();
