using SistemaInventario.API.Data;
using SistemaInventario.API.Hubs;
using SistemaInventario.API.Interfaces;
using SistemaInventario.API.Repositories;
using SistemaInventario.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddScoped<DbConnection>();
builder.Services.AddScoped<IInventarioRepository, InventarioRepository>();
builder.Services.AddScoped<IInventarioService, InventarioService>();
builder.Services.AddScoped<IInventarioNotificador, InventarioNotificador>();

var mvcOrigins = builder.Configuration.GetSection("Cors:MvcOrigins").Get<string[]>()
    ?? ["https://localhost:7116", "http://localhost:5049"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("MvcClient", policy =>
        policy.WithOrigins(mvcOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("MvcClient");
app.MapControllers();
app.MapHub<InventarioHub>("/hubs/inventario");

app.Run();
