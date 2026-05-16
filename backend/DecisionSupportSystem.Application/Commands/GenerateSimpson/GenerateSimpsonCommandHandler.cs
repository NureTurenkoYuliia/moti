using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GenerateSimpson;

public class GenerateSimpsonCommandHandler : IRequestHandler<GenerateSimpsonCommand>
{
    private readonly ICollectiveResultRepository _collectiveRepository;
    private readonly IAlternativeRepository _alternativeRepository;
    private readonly IPairwiseComparisonRepository _comparisonRepository;

    public GenerateSimpsonCommandHandler(
        ICollectiveResultRepository collectiveRepository,
        IAlternativeRepository alternativeRepository,
        IPairwiseComparisonRepository comparisonRepository)
    {
        _collectiveRepository = collectiveRepository;
        _alternativeRepository = alternativeRepository;
        _comparisonRepository = comparisonRepository;
    }

    public async Task Handle(GenerateSimpsonCommand request, CancellationToken ct)
    {
        var old = await _collectiveRepository.GetSimpsonCollectiveResults();

        _collectiveRepository.RemoveRange(old);

        var comparisons = await _comparisonRepository.GetAllAsync();
        var alternatives = await _alternativeRepository.GetAllAsync();
        var scores = new Dictionary<long, int>();

        foreach (var alt in alternatives)
        {
            var defeats = new List<int>();

            foreach (var opponent in alternatives)
            {
                if (alt.Id == opponent.Id) continue;

                var losses = comparisons.Count(x =>
                    x.Alternative1Id == opponent.Id &&
                    x.Alternative2Id == alt.Id &&
                    x.WinnerAlternativeId == opponent.Id);

                defeats.Add(losses);
            }

            var worstDefeat = defeats.Max();

            scores[alt.Id] = worstDefeat;
        }

        var ranking = scores
            .OrderByDescending(x => x.Value)
            .Select((x, index) => new CollectiveResult
            {
                AlternativeId = x.Key,
                Score = x.Value,
                Rank = index + 1,
                Method = "Simpson",
                CreatedAt = DateTime.UtcNow
            })
            .ToList();

        await _collectiveRepository.AddRangeAsync(ranking);
    }
}