namespace ContratacaoService.Application.DTOs;

public record CreateContratacaoRequest(Guid PropostaId);

public record ContratacaoResponse(Guid Id, Guid PropostaId, DateTime DataContratacao);

public record PropostaStatusResponse(Guid PropostaId, string Status);
