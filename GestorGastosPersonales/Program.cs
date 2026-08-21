using GestorGastosPersonales.Data;
using Microsoft.EntityFrameworkCore;
using GestorGastosPersonales.Repositories;
using GestorGastosPersonales.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// DbContext
builder.Services.AddDbContext<GestorGastosDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IMovimientoRepository, MovimientoRepository>();


builder.Services.AddScoped<ICuentaService, CuentaService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();

// Configurar pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
