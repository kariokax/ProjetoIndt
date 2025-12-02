using PropostaService.Application.Common;
using PropostaService.Application.DTOs;
using PropostaService.Application.Ports;
using PropostaService.Domain.Entities;

namespace PropostaService.Application.UseCases;

public class CriarPropostaUseCase
{
    private readonly IPropostaRepository _repository;

    public CriarPropostaUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<PropostaResponse>> ExecuteAsync(CreatePropostaRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ClienteDocumento))
        {
            return Result<PropostaResponse>.Invalid("ClienteDocumento é obrigatório.");
        }

        if (request.Premio <= 0)
        {
            return Result<PropostaResponse>.Invalid("Prêmio deve ser maior que zero.");
        }

        var proposta = new Proposta(Guid.NewGuid(), request.ClienteDocumento.Trim(), request.Premio);
        await _repository.AddAsync(proposta, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Result<PropostaResponse>.Ok(proposta.ToResponse());
    }
}
