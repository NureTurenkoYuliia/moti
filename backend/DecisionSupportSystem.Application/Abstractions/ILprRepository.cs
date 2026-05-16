using DecisionSupportSystem.Domain.Entities;

namespace DecisionSupportSystem.Application.Abstractions;

public interface ILprRepository
{
    Task<IEnumerable<Lpr>> GetAllAsync();
    Task<Lpr?> GetByIdAsync(long id);
    Task AddAsync(Lpr lpr);
}