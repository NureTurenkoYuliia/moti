using DecisionSupportSystem.Domain.Entities;

namespace DecisionSupportSystem.Application.Abstractions;

public interface IVectorRepository
{
    Task<IEnumerable<Vector>> GetAllAsync();
    Task<Vector?> GetByIdAsync(long id);
    Task<IEnumerable<Vector>> GetByAlternativeIdAsync(long alternativeId);
    Task<bool> ExistsAsync(long lprId, long alternativeId, long criterionId);
    Task AddAsync(Vector vector);
    Task UpdateAsync(Vector vector);
    Task DeleteAsync(Vector vector);
}