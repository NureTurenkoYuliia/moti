using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionSupportSystem.Infrastructure.Data.Repositories;

public class PairwiseComparisonRepository : IPairwiseComparisonRepository
{
    private readonly ApplicationDbContext _context;

    public PairwiseComparisonRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddRangeAsync(IEnumerable<PairwiseComparison> comparisons)
    {
        await _context.PairwiseComparisons
            .AddRangeAsync(comparisons);

        await _context.SaveChangesAsync();
    }

    public async Task<List<PairwiseComparison>> GetByLprIdAsync(long lprId)
    {
        return await _context.PairwiseComparisons
            .Where(x => x.LprId == lprId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<PairwiseComparison>> GetAllAsync()
        => await _context.PairwiseComparisons.ToListAsync();

    public async Task DeleteByLprIdAsync(long lprId)
    {
        var items = await _context.PairwiseComparisons
            .Where(x => x.LprId == lprId)
            .ToListAsync();

        _context.PairwiseComparisons.RemoveRange(items);

        await _context.SaveChangesAsync();
    }
}