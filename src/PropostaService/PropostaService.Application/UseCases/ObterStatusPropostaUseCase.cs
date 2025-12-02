using PropostaService.Application.Common;
using PropostaService.Application.DTOs;
using PropostaService.Application.Ports;

namespace PropostaService.Application.UseCases;

public class ObterStatusPropostaUseCase
{
    private readonly IPropostaRepository _repository;

    public ObterStatusPropostaUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<PropostaStatusResponse>> ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        var proposta = await _repository.GetByIdAsync(id, cancellationToken);
        if (proposta is null)
        {
            return Result<PropostaStatusResponse>.NotFound($"Proposta {id} não encontrada.");
        }

        return Result<PropostaStatusResponse>.Ok(proposta.ToStatusResponse());
    }
}
