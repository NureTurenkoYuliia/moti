using DecisionSupportSystem.Domain.Entities;

namespace DecisionSupportSystem.Application.Abstractions;

public interface ICollectiveResultRepository
{
    Task<IEnumerable<CollectiveResult>> GetAllAsync();
    Task AddAsync(CollectiveResult result);
    Task AddRangeAsync(IEnumerable<CollectiveResult> results);
    void RemoveRange(IEnumerable<CollectiveResult> results);
    Task<IEnumerable<CollectiveResult>> GetBordaCollectiveResults();
    Task<IEnumerable<CollectiveResult>> GetSimpsonCollectiveResults();
    Task<IEnumerable<CollectiveResult>> GetWeightedBordaCollectiveResults();
}
