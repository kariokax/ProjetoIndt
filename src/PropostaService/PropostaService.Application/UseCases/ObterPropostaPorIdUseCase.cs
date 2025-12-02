using PropostaService.Application.Common;
using PropostaService.Application.DTOs;
using PropostaService.Application.Ports;

namespace PropostaService.Application.UseCases;

public class ObterPropostaPorIdUseCase
{
    private readonly IPropostaRepository _repository;

    public ObterPropostaPorIdUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<PropostaResponse>> ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        var proposta = await _repository.GetByIdAsync(id, cancellationToken);
        if (proposta is null)
        {
            return Result<PropostaResponse>.NotFound($"Proposta {id} não encontrada.");
        }

        return Result<PropostaResponse>.Ok(proposta.ToResponse());
    }
}
