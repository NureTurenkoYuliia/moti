using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionSupportSystem.Infrastructure.Data.Repositories;

public class AlternativeRepository : IAlternativeRepository
{
    private readonly ApplicationDbContext _context;

    public AlternativeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Alternative>> GetAllAsync()
        => await _context.Alternatives.ToListAsync();

    public async Task<Alternative?> GetByIdAsync(long id)
        => await _context.Alternatives.FirstOrDefaultAsync(x => x.Id == id);

    public async Task AddAsync(Alternative alternative)
    {
        await _context.Alternatives.AddAsync(alternative);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Alternative alternative)
    {
        _context.Alternatives.Update(alternative);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Alternative alternative)
    {
        _context.Alternatives.Remove(alternative);
        await _context.SaveChangesAsync();
    }
}