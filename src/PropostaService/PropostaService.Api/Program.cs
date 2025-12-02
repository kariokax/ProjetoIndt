using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using PropostaService.Api;
using PropostaService.Application.DTOs;
using PropostaService.Application.UseCases;
using PropostaService.Infrastructure.Data;
using PropostaService.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddPropostaInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks();

builder.Services.AddScoped<CriarPropostaUseCase>();
builder.Services.AddScoped<ListarPropostasUseCase>();
builder.Services.AddScoped<ObterPropostaPorIdUseCase>();
builder.Services.AddScoped<AlterarStatusPropostaUseCase>();
builder.Services.AddScoped<ObterStatusPropostaUseCase>();

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PropostaDbContext>();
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

app.MapPost("/propostas", async (CreatePropostaRequest request, CriarPropostaUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(request, ct);
    return result.ToHttpResult(p => Results.Created($"/propostas/{p.Id}", p));
})
.WithName("CriarProposta")
.WithOpenApi();

app.MapGet("/propostas", async (ListarPropostasUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(ct);
    return result.ToHttpResult();
})
.WithName("ListarPropostas")
.WithOpenApi();

app.MapGet("/propostas/{id:guid}", async (Guid id, ObterPropostaPorIdUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(id, ct);
    return result.ToHttpResult();
})
.WithName("ObterPropostaPorId")
.WithOpenApi();

app.MapGet("/propostas/{id:guid}/status", async (Guid id, ObterStatusPropostaUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(id, ct);
    return result.ToHttpResult();
})
.WithName("ObterStatusProposta")
.WithOpenApi();

app.MapPatch("/propostas/{id:guid}/status", async (Guid id, UpdateStatusRequest request, AlterarStatusPropostaUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(id, request, ct);
    return result.ToHttpResult();
})
.WithName("AlterarStatusProposta")
.WithOpenApi();

app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
