using ApiActivosFijos.Interface;
using ApiActivosFijos.Interfaces;
using ApiActivosFijos.Models;
using ApiActivosFijos.Services;
using Microsoft.OpenApi.Models;
using System.Reflection;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Alegra API",
        Version = "v1",
        Description = "Por Daniel Féliz"
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

builder.Services.Configure<AlegraConfig>(
    builder.Configuration.GetSection("AlegraConfig"));
builder.Services.AddHttpClient<AlegraApiService>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<ReporteActivoFijoService>();

builder.Services.AddScoped<IFacturaProveedorService, FacturaProveedorService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularCORS",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // Angular
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Alegra API V1");
    });
}

app.UseAuthorization();

app.MapControllers();

app.UseCors("AngularCORS");

app.Run();
