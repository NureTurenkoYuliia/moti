using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GenerateWeightedBorda;

public class GenerateWeightedBordaCommandHandler : IRequestHandler<GenerateWeightedBordaCommand>
{
    private readonly IResultRepository _resultRepository;
    private readonly ICollectiveResultRepository _collectiveRepository;

    public GenerateWeightedBordaCommandHandler(IResultRepository resultRepository,
        ICollectiveResultRepository collectiveRepository)
    {
        _resultRepository = resultRepository;
        _collectiveRepository = collectiveRepository;
    }

    public async Task Handle(GenerateWeightedBordaCommand request, CancellationToken ct)
    {
        var old = await _collectiveRepository.GetWeightedBordaCollectiveResults();

        _collectiveRepository.RemoveRange(old);

        var results = await _resultRepository.GetPairwiseComparisonResults();

        var alternativesCount = results
            .Select(x => x.AlternativeId)
            .Distinct()
            .Count();

        var scores = new Dictionary<long, double>();

        foreach (var item in results)
        {
            var points = (alternativesCount - item.Rank) * item.Lpr.Range;

            if (!scores.ContainsKey(item.AlternativeId))
            {
                scores[item.AlternativeId] = 0;
            }

            scores[item.AlternativeId] += points;
        }

        var ranking = scores
            .OrderByDescending(x => x.Value)
            .Select((x, index) => new CollectiveResult
            {
                AlternativeId = x.Key,
                Score = x.Value,
                Rank = index + 1,
                Method = "WeightedBorda",
                CreatedAt = DateTime.UtcNow
            })
            .ToList();

        await _collectiveRepository.AddRangeAsync(ranking);
    }
}