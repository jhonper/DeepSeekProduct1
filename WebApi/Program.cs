using Api.Middleware;
using Application.Interfaces;
using Application.Mappings;
using Application.Services;
using AutoMapper;
using Core.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// Database
/*builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));*/

// Para ver las consultas SQL generadas por Entity Framework Core en la consola, EF Core mostrará: SQL generado, parámetros, queries, updates, inserts, deletes.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))
    .LogTo(Console.WriteLine, LogLevel.Information)
    .EnableSensitiveDataLogging());


// Dependency Injection
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddAutoMapper(typeof(MappingProfile));

// AutoMapper - este es más limpio, más explícito, y ligeramente más eficiente.
//builder.Services.AddAutoMapper(typeof(MappingProfile));

/*try
{
    builder.Services.AddAutoMapper(typeof(MappingProfile));
}
catch (ReflectionTypeLoadException ex)
{
    foreach (var loaderException in ex.LoaderExceptions)
    {
        Console.WriteLine(loaderException.Message);
    }

    throw;
}*/


//escanea TODOS los ensamblados cargados en la aplicación., Eso sirve cuando, tienes muchos proyectos, múltiples Profile, o varios assemblies separados.
// builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAnyFrontend", policy =>
    {
        policy.AllowAnyOrigin(); // Cambiar a orígenes específicos en producción
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});

// builder.Services.AddOpenApi();

var app = builder.Build();

// 👇 REGISTRAR TU MIDDLEWARE
app.UseMiddleware<FrontendLoggingMiddleware>();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAnyFrontend");
app.UseAuthorization();

/*         .Where(x => x.GetName().Name!.Equals("Microsoft.OpenApi", StringComparison.OrdinalIgnoreCase)
                  || x.GetName().Name!.StartsWith("Swashbuckle.", StringComparison.OrdinalIgnoreCase)))
{
    Console.WriteLine($"{a.GetName().Name} - Version={a.GetName().Version} - Location={a.Location}");
}*/



app.MapControllers();

/*
 // Migraciones automáticas en desarrollo
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (app.Environment.IsDevelopment())
    {
        await dbContext.Database.EnsureCreatedAsync();
    }
}
 */

app.Run();
