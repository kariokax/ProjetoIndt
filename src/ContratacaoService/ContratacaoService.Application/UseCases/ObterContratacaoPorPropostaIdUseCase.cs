using ContratacaoService.Application.Common;
using ContratacaoService.Application.DTOs;
using ContratacaoService.Application.Ports;

namespace ContratacaoService.Application.UseCases;

public class ObterContratacaoPorPropostaIdUseCase
{
    private readonly IContratacaoRepository _repository;

    public ObterContratacaoPorPropostaIdUseCase(IContratacaoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ContratacaoResponse>> ExecuteAsync(Guid propostaId, CancellationToken cancellationToken)
    {
        var contratacao = await _repository.GetByPropostaIdAsync(propostaId, cancellationToken);
        if (contratacao is null)
        {
            return Result<ContratacaoResponse>.NotFound($"Contratação não encontrada para proposta {propostaId}.");
        }

        return Result<ContratacaoResponse>.Ok(contratacao.ToResponse());
    }
}
