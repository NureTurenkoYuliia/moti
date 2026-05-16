using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionSupportSystem.Infrastructure.Data.Repositories;

public class ResultRepository : IResultRepository
{
    private readonly ApplicationDbContext _context;

    public ResultRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Result>> GetAllAsync()
        => await _context.Results.ToListAsync();

    public async Task AddAsync(Result result)
    {
        await _context.Results.AddAsync(result);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<Result> results)
    {
        if (results == null || !results.Any()) return;

        await _context.Results.AddRangeAsync(results);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Result>> GetPairwiseComparisonResults()
    {
        return await _context.Results
            .Include(x => x.Lpr)
            .Include(x => x.Alternative)
            .Where(x => x.Method == "PairwiseComparison")
            .OrderBy(x => x.Rank)
            .ToListAsync();
    }

    public async Task DeleteByLprAndMethodAsync(long lprId, string method)
    {
        var items = await _context.Results
            .Where(x =>
                x.LprId == lprId &&
                x.Method == method)
            .ToListAsync();

        _context.Results.RemoveRange(items);

        await _context.SaveChangesAsync();
    }
}
