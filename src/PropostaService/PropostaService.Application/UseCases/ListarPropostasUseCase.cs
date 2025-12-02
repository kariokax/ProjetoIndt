using PropostaService.Application.Common;
using PropostaService.Application.DTOs;
using PropostaService.Application.Ports;

namespace PropostaService.Application.UseCases;

public class ListarPropostasUseCase
{
    private readonly IPropostaRepository _repository;

    public ListarPropostasUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<PropostaResponse>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var propostas = await _repository.ListAsync(cancellationToken);
        var result = propostas.Select(p => p.ToResponse()).ToList();
        return Result<List<PropostaResponse>>.Ok(result);
    }
}
