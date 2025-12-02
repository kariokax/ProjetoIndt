using System.Net;
using System.Net.Http.Json;
using ContratacaoService.Application.DTOs;
using FluentAssertions;

namespace ContratacaoService.Tests.Integration;

public class ContratacaoEndpointsTests : IClassFixture<ContratacaoApiFactory>
{
    private readonly HttpClient _client;

    public ContratacaoEndpointsTests(ContratacaoApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_contratacoes_deve_criar_quando_proposta_aprovada()
    {
        var propostaId = Guid.NewGuid();
        var request = new CreateContratacaoRequest(propostaId);

        var response = await _client.PostAsJsonAsync("/contratacoes", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var contratacao = await response.Content.ReadFromJsonAsync<ContratacaoResponse>();
        contratacao.Should().NotBeNull();
        contratacao!.PropostaId.Should().Be(propostaId);

        var getResponse = await _client.GetAsync($"/contratacoes?propostaId={propostaId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var existente = await getResponse.Content.ReadFromJsonAsync<ContratacaoResponse>();
        existente!.Id.Should().Be(contratacao.Id);
    }
}
