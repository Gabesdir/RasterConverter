using System.Reflection;
using Microsoft.OpenApi.Models;
using RasterConverter.Converters;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(opt => { opt.Limits.MaxRequestBodySize = 256_000_000; });

IServiceCollection services = builder.Services;

// Converters
services.AddSingleton<IFileConverterFactory, ConverterFactory>();
services.AddSingleton<FileConverterService>();
services.AddTransient<XPdfConverter>();
services.AddSingleton<TiffConverterV4>();

//MVC
services.AddMvc();

services.AddSwaggerGen(opt =>
{
    AssemblyName? asm = Assembly.GetEntryAssembly()?.GetName();
    opt.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API",
        Version = "v" + asm?.Version ?? "unknown_assembly",
        Description = "Api",
    });

    opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{asm?.Name}.xml"));
});

WebApplication app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "API"); });

app.UseRouting();

app.MapDefaultControllerRoute();

app.Run();