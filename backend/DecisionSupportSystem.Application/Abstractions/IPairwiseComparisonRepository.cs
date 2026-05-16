using DecisionSupportSystem.Domain.Entities;

namespace DecisionSupportSystem.Application.Abstractions;

public interface IPairwiseComparisonRepository
{
    Task AddRangeAsync(IEnumerable<PairwiseComparison> comparisons);
    Task<List<PairwiseComparison>> GetByLprIdAsync(long lprId);
    Task<List<PairwiseComparison>> GetAllAsync();
    Task DeleteByLprIdAsync(long lprId);
}
