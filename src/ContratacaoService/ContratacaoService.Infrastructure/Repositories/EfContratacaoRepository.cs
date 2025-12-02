using Microsoft.EntityFrameworkCore;
using ContratacaoService.Application.Ports;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Infrastructure.Data;

namespace ContratacaoService.Infrastructure.Repositories;

public class EfContratacaoRepository : IContratacaoRepository
{
    private readonly ContratacaoDbContext _context;

    public EfContratacaoRepository(ContratacaoDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Contratacao contratacao, CancellationToken cancellationToken)
    {
        await _context.Contratacoes.AddAsync(contratacao, cancellationToken);
    }

    public async Task<Contratacao?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Contratacoes.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Contratacao?> GetByPropostaIdAsync(Guid propostaId, CancellationToken cancellationToken)
    {
        return await _context.Contratacoes.FirstOrDefaultAsync(c => c.PropostaId == propostaId, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
