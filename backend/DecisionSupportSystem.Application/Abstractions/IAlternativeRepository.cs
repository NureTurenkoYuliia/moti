using DecisionSupportSystem.Domain.Entities;

namespace DecisionSupportSystem.Application.Abstractions;

public interface IAlternativeRepository
{
    Task<List<Alternative>> GetAllAsync();
    Task<Alternative?> GetByIdAsync(long id);
    Task AddAsync(Alternative alternative);
    Task UpdateAsync(Alternative alternative);
    Task DeleteAsync(Alternative alternative);
}
