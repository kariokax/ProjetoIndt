using ContratacaoService.Application.Common;
using ContratacaoService.Application.DTOs;

namespace ContratacaoService.Application.Ports;

public interface IPropostaGateway
{
    Task<Result<PropostaStatusResponse>> ObterStatusAsync(Guid propostaId, CancellationToken cancellationToken);
}
