using ContratacaoService.Application.DTOs;
using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Application.UseCases;

internal static class ContratacaoMappingExtensions
{
    public static ContratacaoResponse ToResponse(this Contratacao contratacao) =>
        new(contratacao.Id, contratacao.PropostaId, contratacao.DataContratacao);
}
