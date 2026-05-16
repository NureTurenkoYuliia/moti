using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionSupportSystem.Infrastructure.Data.Repositories;

public class CriterionRepository : ICriterionRepository
{
    private readonly ApplicationDbContext _context;

    public CriterionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Criterion>> GetAllAsync()
        => await _context.Criteria.ToListAsync();

    public async Task<Criterion?> GetByIdAsync(long id)
        => await _context.Criteria.FirstOrDefaultAsync(x => x.Id == id);

    public async Task AddAsync(Criterion criterion)
    {
        await _context.Criteria.AddAsync(criterion);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Criterion criterion)
    {
        _context.Criteria.Update(criterion);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Criterion criterion)
    {
        _context.Criteria.Remove(criterion);
        await _context.SaveChangesAsync();
    }
}