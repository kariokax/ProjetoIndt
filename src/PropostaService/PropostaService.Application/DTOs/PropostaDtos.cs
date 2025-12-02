using PropostaService.Domain.Entities;

namespace PropostaService.Application.DTOs;

public record CreatePropostaRequest(string ClienteDocumento, decimal Premio);

public record PropostaResponse(Guid Id, PropostaStatus Status, DateTime CriadaEm, string ClienteDocumento, decimal Premio);

public record UpdateStatusRequest(PropostaStatus Status);

public record PropostaStatusResponse(Guid PropostaId, PropostaStatus Status);
