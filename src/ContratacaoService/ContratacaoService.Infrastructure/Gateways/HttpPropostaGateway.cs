using System.Net;
using System.Net.Http.Json;
using ContratacaoService.Application.Common;
using ContratacaoService.Application.DTOs;
using ContratacaoService.Application.Ports;
using Microsoft.Extensions.Configuration;

namespace ContratacaoService.Infrastructure.Gateways;

public class HttpPropostaGateway : IPropostaGateway
{
    private readonly HttpClient _httpClient;

    public HttpPropostaGateway(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        var baseUrl = configuration["PropostaService__BaseUrl"] ?? configuration["PropostaService:BaseUrl"] ?? "http://localhost:5001";
        _httpClient.BaseAddress = new Uri(baseUrl);
    }

    public async Task<Result<PropostaStatusResponse>> ObterStatusAsync(Guid propostaId, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/propostas/{propostaId}/status", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return Result<PropostaStatusResponse>.NotFound($"Proposta {propostaId} não encontrada.");
            }

            if (!response.IsSuccessStatusCode)
            {
                return Result<PropostaStatusResponse>.Invalid($"Não foi possível obter status da proposta {propostaId}.");
            }

            var status = await response.Content.ReadFromJsonAsync<PropostaStatusResponse>(cancellationToken: cancellationToken);
            if (status is null)
            {
                return Result<PropostaStatusResponse>.Invalid("Resposta inválida do PropostaService.");
            }

            return Result<PropostaStatusResponse>.Ok(status);
        }
        catch (TaskCanceledException)
        {
            return Result<PropostaStatusResponse>.Invalid("PropostaService não respondeu a tempo.");
        }
        catch (HttpRequestException ex)
        {
            return Result<PropostaStatusResponse>.Invalid($"Erro ao consultar PropostaService: {ex.Message}");
        }
    }
}
