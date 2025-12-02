using ContratacaoService.Application.Common;
using ContratacaoService.Application.DTOs;
using ContratacaoService.Application.Ports;
using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Application.UseCases;

public class ContratarPropostaUseCase
{
    private readonly IContratacaoRepository _contratacaoRepository;
    private readonly IPropostaGateway _propostaGateway;

    public ContratarPropostaUseCase(IContratacaoRepository contratacaoRepository, IPropostaGateway propostaGateway)
    {
        _contratacaoRepository = contratacaoRepository;
        _propostaGateway = propostaGateway;
    }

    public async Task<Result<ContratacaoResponse>> ExecuteAsync(CreateContratacaoRequest request, CancellationToken cancellationToken)
    {
        if (request.PropostaId == Guid.Empty)
        {
            return Result<ContratacaoResponse>.Invalid("PropostaId é obrigatório.");
        }

        var existente = await _contratacaoRepository.GetByPropostaIdAsync(request.PropostaId, cancellationToken);
        if (existente is not null)
        {
            return Result<ContratacaoResponse>.Ok(existente.ToResponse());
        }

        var statusResult = await _propostaGateway.ObterStatusAsync(request.PropostaId, cancellationToken);
        if (!statusResult.IsSuccess)
        {
            return statusResult.Status == ResultStatus.NotFound
                ? Result<ContratacaoResponse>.NotFound(statusResult.Error ?? "Proposta não encontrada.")
                : Result<ContratacaoResponse>.Invalid(statusResult.Error ?? "Não foi possível validar a proposta.");
        }

        if (!string.Equals(statusResult.Value?.Status, "Aprovada", StringComparison.OrdinalIgnoreCase))
        {
            return Result<ContratacaoResponse>.Invalid("Proposta não está aprovada para contratação.");
        }

        var contratacao = new Contratacao(request.PropostaId);
        await _contratacaoRepository.AddAsync(contratacao, cancellationToken);
        await _contratacaoRepository.SaveChangesAsync(cancellationToken);

        return Result<ContratacaoResponse>.Ok(contratacao.ToResponse());
    }
}
