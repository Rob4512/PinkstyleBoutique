using Microsoft.EntityFrameworkCore;
using PinkstyleBoutique.Web.Components;
using PinkstyleBoutique.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Conexión a SQL Server con Entity Framework Core
builder.Services.AddDbContext<AppBdContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Servicios de Blazor Server con límite de 10 MB para subir fotos desde la PC
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(options =>
    {
        options.MaximumReceiveMessageSize = 10 * 1024 * 1024;
    });

builder.Services.AddSignalR(options =>
{
    options.MaximumReceiveMessageSize = 10 * 1024 * 1024;
});

var app = builder.Build();

// 3. Configuración del pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();