using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GenerateBorda;

public class GenerateBordaCommandHandler : IRequestHandler<GenerateBordaCommand>
{
    private readonly IResultRepository _resultRepository;
    private readonly ICollectiveResultRepository _collectiveRepository;

    public GenerateBordaCommandHandler(IResultRepository resultRepository,
        ICollectiveResultRepository collectiveRepository)
    {
        _resultRepository = resultRepository;
        _collectiveRepository = collectiveRepository;
    }

    public async Task Handle(GenerateBordaCommand request, CancellationToken ct)
    {
        var old = await _collectiveRepository.GetBordaCollectiveResults();

        _collectiveRepository.RemoveRange(old);

        var results = await _resultRepository.GetPairwiseComparisonResults();

        var alternativesCount = results
            .Select(x => x.AlternativeId)
            .Distinct()
            .Count();

        var groupedByLpr = results.GroupBy(x => x.LprId);
        var bordaScores = new Dictionary<long, int>();

        foreach (var group in groupedByLpr)
        {
            foreach (var item in group)
            {
                var points = alternativesCount - item.Rank;

                if (!bordaScores.ContainsKey(item.AlternativeId))
                {
                    bordaScores[item.AlternativeId] = 0;
                }

                bordaScores[item.AlternativeId] += points;
            }
        }

        var ranking = bordaScores
            .OrderByDescending(x => x.Value)
            .Select((x, index) => new CollectiveResult
            {
                AlternativeId = x.Key,
                Score = x.Value,
                Rank = index + 1,
                Method = "Borda",
                CreatedAt = DateTime.UtcNow
            })
            .ToList();

        await _collectiveRepository.AddRangeAsync(ranking);
    }
}