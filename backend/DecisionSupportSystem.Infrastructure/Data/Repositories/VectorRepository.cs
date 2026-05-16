using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionSupportSystem.Infrastructure.Data.Repositories;

public class VectorRepository : IVectorRepository
{
    private readonly ApplicationDbContext _context;

    public VectorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Vector>> GetAllAsync()
        => await _context.Vectors.ToListAsync();
    public async Task<Vector?> GetByIdAsync(long id)
        => await _context.Vectors.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<IEnumerable<Vector>> GetByAlternativeIdAsync(long alternativeId)
        => await _context.Vectors
            .Where(x => x.AlternativeId == alternativeId)
            .ToListAsync();

    public async Task<bool> ExistsAsync(long lprId, long alternativeId, long criterionId)
        => await _context.Vectors
            .AnyAsync(x => x.AlternativeId == alternativeId && x.CriterionId == criterionId && x.LprId == lprId);

    public async Task AddAsync(Vector vector)
    {
        await _context.Vectors.AddAsync(vector);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Vector vector)
    {
        _context.Vectors.Update(vector);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Vector vector)
    {
        _context.Vectors.Remove(vector);
        await _context.SaveChangesAsync();
    }
}