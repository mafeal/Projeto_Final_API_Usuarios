using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Projeto_Final_API_Usuarios.Data;
using Projeto_Final_API_Usuarios.Endpoints;
using Projeto_Final_API_Usuarios.Middlewares;
using Projeto_Final_API_Usuarios.Repositories;
using Projeto_Final_API_Usuarios.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["ApiKey"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Name = "x-api-Key",
            In = ParameterLocation.Header,
            Description = "Chave de API"
        };

        document.Paths ??= new OpenApiPaths();

        // Aplica a todos os endpoints descritos neste documento.
        foreach (var path in document.Paths.Values)
        {
            if (path.Operations is null)
            {
                continue;
            }

            foreach (var operation in path.Operations.Values)
            {
                operation.Security ??= [];
                operation.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("ApiKey", document)] = []
                });
            }
        }

        return Task.CompletedTask;
    });
});
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddDbContext<UsuariosDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Lê o array do appsettings.json (retorna array vazio se não estiver configurado)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

const string AllowFrontendPolicy = "AllowFrontendPolicy";
builder.Services.AddCors(op =>
{
    op.AddPolicy(name: AllowFrontendPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    // camelCase nas propriedades (já é o padrão no ASP.NET Core; explícito aqui para a aula)
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;

    // omitir propriedades nulas na resposta
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

    // serializar e aceitar enums como string
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());

    // aceitar números escritos como string na leitura ("123" -> 123)
    options.SerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString;
});

var app = builder.Build();

app.UseExceptionHandler("/Error");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(op =>
    {
        op.SwaggerEndpoint("/openapi/v1.json", "API - Usuários");
    });
}

// 2. Cria o banco e aplica as Migrations automaticamente ao rodar o projeto
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UsuariosDbContext>();
    db.Database.Migrate();
}

app.UseHttpsRedirection();
app.UseCors(AllowFrontendPolicy);
app.UseMiddleware<RequisicaoIdConfigMiddleware>();
app.MapUsuarios();
app.MapErrorEndpoint();
app.Run();
