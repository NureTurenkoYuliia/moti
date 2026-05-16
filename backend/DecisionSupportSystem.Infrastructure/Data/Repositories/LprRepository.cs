using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionSupportSystem.Infrastructure.Data.Repositories;

public class LprRepository : ILprRepository
{
    private readonly ApplicationDbContext _context;

    public LprRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Lpr>> GetAllAsync()
        => await _context.Lprs.ToListAsync();

    public async Task<Lpr?> GetByIdAsync(long id)
        => await _context.Lprs.FirstOrDefaultAsync(x => x.Id == id);

    public async Task AddAsync(Lpr lpr)
    {
        await _context.Lprs.AddAsync(lpr);
        await _context.SaveChangesAsync();
    }
}