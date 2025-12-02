using Microsoft.EntityFrameworkCore;
using PropostaService.Application.Ports;
using PropostaService.Domain.Entities;
using PropostaService.Infrastructure.Data;

namespace PropostaService.Infrastructure.Repositories;

public class EfPropostaRepository : IPropostaRepository
{
    private readonly PropostaDbContext _context;

    public EfPropostaRepository(PropostaDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Proposta proposta, CancellationToken cancellationToken)
    {
        await _context.Propostas.AddAsync(proposta, cancellationToken);
    }

    public async Task<List<Proposta>> ListAsync(CancellationToken cancellationToken)
    {
        return await _context.Propostas.AsNoTracking()
            .OrderByDescending(p => p.CriadaEm)
            .ToListAsync(cancellationToken);
    }

    public async Task<Proposta?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Propostas.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
