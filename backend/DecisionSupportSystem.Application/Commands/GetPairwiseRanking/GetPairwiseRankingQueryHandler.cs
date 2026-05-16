using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetPairwiseRanking;

public class GetPairwiseRankingQueryHandler : IRequestHandler<GetPairwiseRankingQuery, List<PairwiseRankingDto>>
{
    private readonly IAlternativeRepository _alternativeRepository;
    private readonly IPairwiseComparisonRepository _comparisonRepository;

    public GetPairwiseRankingQueryHandler(
        IAlternativeRepository alternativeRepository,
        IPairwiseComparisonRepository comparisonRepository)
    {
        _alternativeRepository = alternativeRepository;
        _comparisonRepository = comparisonRepository;
    }

    public async Task<List<PairwiseRankingDto>> Handle(GetPairwiseRankingQuery query, CancellationToken ct)
    {
        var comparisons = await _comparisonRepository.GetByLprIdAsync(query.lprId);

        var alternativeIds = comparisons.SelectMany(x => new[]
            {x.Alternative1Id, x.Alternative2Id})
            .Where(id => id.HasValue)
            .Select(id => (long)id!)
            .Distinct().ToList();

        var wins = comparisons.GroupBy(x => x.WinnerAlternativeId)
            .ToDictionary(
                g => g.Key,
                g => g.Count());

        var ranking = new List<PairwiseRankingDto>();

        foreach (var alternativeId in alternativeIds)
        {
            var alternative = await _alternativeRepository
                .GetByIdAsync(alternativeId);

            ranking.Add(new PairwiseRankingDto
            {
                AlternativeId = alternativeId,
                AlternativeName = alternative!.Name,
                Wins = wins.ContainsKey(alternativeId)
                    ? wins[alternativeId]
                    : 0
            });
        }

        ranking = ranking
            .OrderByDescending(x => x.Wins)
            .ToList();

        for (int i = 0; i < ranking.Count; i++)
        {
            ranking[i].Rank = i + 1;
        }

        return ranking;
    }
}