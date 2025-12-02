using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using ContratacaoService.Api;
using ContratacaoService.Application.DTOs;
using ContratacaoService.Application.UseCases;
using ContratacaoService.Infrastructure.Data;
using ContratacaoService.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddContratacaoInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks();

builder.Services.AddScoped<ContratarPropostaUseCase>();
builder.Services.AddScoped<ObterContratacaoPorIdUseCase>();
builder.Services.AddScoped<ObterContratacaoPorPropostaIdUseCase>();

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ContratacaoDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Docker")
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseHttpsRedirection();
}

app.MapPost("/contratacoes", async (CreateContratacaoRequest request, ContratarPropostaUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(request, ct);
    return result.ToHttpResult(c => Results.Created($"/contratacoes/{c.Id}", c));
})
.WithName("CriarContratacao")
.WithOpenApi();

app.MapGet("/contratacoes/{id:guid}", async (Guid id, ObterContratacaoPorIdUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(id, ct);
    return result.ToHttpResult();
})
.WithName("ObterContratacaoPorId")
.WithOpenApi();

app.MapGet("/contratacoes", async (Guid propostaId, ObterContratacaoPorPropostaIdUseCase useCase, CancellationToken ct) =>
{
    if (propostaId == Guid.Empty)
    {
        return Results.Problem("propostaId é obrigatório.", statusCode: StatusCodes.Status400BadRequest);
    }

    var result = await useCase.ExecuteAsync(propostaId, ct);
    return result.ToHttpResult();
})
.WithName("ObterContratacaoPorPropostaId")
.WithOpenApi();

app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
