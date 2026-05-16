using DecisionSupportSystem.Domain.Entities;

namespace DecisionSupportSystem.Application.Abstractions;

public interface IResultRepository
{
    Task<IEnumerable<Result>> GetAllAsync();
    Task AddAsync(Result result);
    Task AddRangeAsync(IEnumerable<Result> results);
    Task<IEnumerable<Result>> GetPairwiseComparisonResults();
    Task DeleteByLprAndMethodAsync(long lprId, string method);
}
