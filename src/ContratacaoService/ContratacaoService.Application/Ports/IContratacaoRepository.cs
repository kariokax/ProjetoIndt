using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Application.Ports;

public interface IContratacaoRepository
{
    Task AddAsync(Contratacao contratacao, CancellationToken cancellationToken);
    Task<Contratacao?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Contratacao?> GetByPropostaIdAsync(Guid propostaId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
