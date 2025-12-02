using PropostaService.Application.DTOs;
using PropostaService.Domain.Entities;

namespace PropostaService.Application.UseCases;

internal static class PropostaMappingExtensions
{
    public static PropostaResponse ToResponse(this Proposta proposta) =>
        new(proposta.Id, proposta.Status, proposta.CriadaEm, proposta.ClienteDocumento, proposta.Premio);

    public static PropostaStatusResponse ToStatusResponse(this Proposta proposta) =>
        new(proposta.Id, proposta.Status);
}
