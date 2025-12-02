using PropostaService.Domain.Entities;

namespace PropostaService.Application.Ports;

public interface IPropostaRepository
{
    Task AddAsync(Proposta proposta, CancellationToken cancellationToken);
    Task<List<Proposta>> ListAsync(CancellationToken cancellationToken);
    Task<Proposta?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
