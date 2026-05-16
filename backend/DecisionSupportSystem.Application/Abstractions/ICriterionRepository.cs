using DecisionSupportSystem.Domain.Entities;

namespace DecisionSupportSystem.Application.Abstractions;

public interface ICriterionRepository
{
    Task<IEnumerable<Criterion>> GetAllAsync();
    Task<Criterion?> GetByIdAsync(long id);
    Task AddAsync(Criterion criterion);
    Task UpdateAsync(Criterion criterion);
    Task DeleteAsync(Criterion criterion);
}