using ContratacaoService.Application.Common;
using ContratacaoService.Application.DTOs;
using ContratacaoService.Application.Ports;

namespace ContratacaoService.Application.UseCases;

public class ObterContratacaoPorIdUseCase
{
    private readonly IContratacaoRepository _repository;

    public ObterContratacaoPorIdUseCase(IContratacaoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ContratacaoResponse>> ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        var contratacao = await _repository.GetByIdAsync(id, cancellationToken);
        if (contratacao is null)
        {
            return Result<ContratacaoResponse>.NotFound($"Contratação {id} não encontrada.");
        }

        return Result<ContratacaoResponse>.Ok(contratacao.ToResponse());
    }
}
