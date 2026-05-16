using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionSupportSystem.Infrastructure.Data.Repositories;

public class CollectiveResultRepository : ICollectiveResultRepository
{
    private readonly ApplicationDbContext _context;

    public CollectiveResultRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CollectiveResult>> GetAllAsync()
        => await _context.CollectiveResults.ToListAsync();

    public async Task AddAsync(CollectiveResult result)
    {
        await _context.CollectiveResults.AddAsync(result);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<CollectiveResult> results)
    {
        if (results == null || !results.Any()) return;

        await _context.CollectiveResults.AddRangeAsync(results);
        await _context.SaveChangesAsync();
    }

    public void RemoveRange(IEnumerable<CollectiveResult> results)
    {
        _context.CollectiveResults.RemoveRange(results);
    }

    public async Task<IEnumerable<CollectiveResult>> GetBordaCollectiveResults()
    {
        return await _context.CollectiveResults
            .Include(x => x.Alternative)
            .Where(x => x.Method == "Borda")
            .ToListAsync();
    }

    public async Task<IEnumerable<CollectiveResult>> GetSimpsonCollectiveResults()
    {
        return await _context.CollectiveResults
            .Include(x => x.Alternative)
            .Where(x => x.Method == "Simpson")
            .ToListAsync();
    }

    public async Task<IEnumerable<CollectiveResult>> GetWeightedBordaCollectiveResults()
    {
        return await _context.CollectiveResults
            .Include(x => x.Alternative)
            .Where(x => x.Method == "WeightedBorda")
            .ToListAsync();
    }
}
