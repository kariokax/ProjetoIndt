using PropostaService.Application.Common;
using PropostaService.Application.DTOs;
using PropostaService.Application.Ports;

namespace PropostaService.Application.UseCases;

public class AlterarStatusPropostaUseCase
{
    private readonly IPropostaRepository _repository;

    public AlterarStatusPropostaUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<PropostaResponse>> ExecuteAsync(Guid id, UpdateStatusRequest request, CancellationToken cancellationToken)
    {
        var proposta = await _repository.GetByIdAsync(id, cancellationToken);
        if (proposta is null)
        {
            return Result<PropostaResponse>.NotFound($"Proposta {id} não encontrada.");
        }

        proposta.AlterarStatus(request.Status);
        await _repository.SaveChangesAsync(cancellationToken);

        return Result<PropostaResponse>.Ok(proposta.ToResponse());
    }
}
