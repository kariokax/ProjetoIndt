using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using PropostaService.Application.DTOs;
using PropostaService.Domain.Entities;

namespace PropostaService.Tests.Integration;

public class PropostaEndpointsTests : IClassFixture<PropostaApiFactory>
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public PropostaEndpointsTests(PropostaApiFactory factory)
    {
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        _jsonOptions.Converters.Add(new JsonStringEnumConverter());
    }

    [Fact]
    public async Task Post_propostas_deve_criar_em_analise()
    {
        var request = new CreatePropostaRequest("12345678900", 1500m);

        var response = await _client.PostAsJsonAsync("/propostas", request, _jsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var proposta = await response.Content.ReadFromJsonAsync<PropostaResponse>(_jsonOptions);
        proposta.Should().NotBeNull();
        proposta!.Status.Should().Be(PropostaStatus.EmAnalise);
    }

    [Fact]
    public async Task Patch_status_deve_atualizar_status()
    {
        var criarResponse = await _client.PostAsJsonAsync("/propostas", new CreatePropostaRequest("12345678900", 1500m), _jsonOptions);
        var criada = await criarResponse.Content.ReadFromJsonAsync<PropostaResponse>(_jsonOptions);
        criada.Should().NotBeNull();

        var patchContent = JsonContent.Create(new UpdateStatusRequest(PropostaStatus.Aprovada), options: _jsonOptions);
        var patchResponse = await _client.PatchAsync($"/propostas/{criada!.Id}/status", patchContent);

        patchResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var atualizada = await patchResponse.Content.ReadFromJsonAsync<PropostaResponse>(_jsonOptions);
        atualizada!.Status.Should().Be(PropostaStatus.Aprovada);
    }
}
