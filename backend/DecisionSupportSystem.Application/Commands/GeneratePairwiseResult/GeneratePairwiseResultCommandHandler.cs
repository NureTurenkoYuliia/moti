using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GeneratePairwiseResult;

public class GeneratePairwiseResultCommandHandler : IRequestHandler<GeneratePairwiseResultCommand>
{
    private readonly IAlternativeRepository _alternativeRepository;
    private readonly ICriterionRepository _criterionRepository;
    private readonly IVectorRepository _vectorRepository;
    private readonly IResultRepository _resultRepository;
    private readonly IPairwiseComparisonRepository _comparisonRepository;

    public GeneratePairwiseResultCommandHandler(
        IAlternativeRepository alternativeRepository,
        ICriterionRepository criterionRepository,
        IVectorRepository vectorRepository,
        IResultRepository resultRepository,
        IPairwiseComparisonRepository comparisonRepository)
    {
        _alternativeRepository = alternativeRepository;
        _criterionRepository = criterionRepository;
        _vectorRepository = vectorRepository;
        _resultRepository = resultRepository;
        _comparisonRepository = comparisonRepository;
    }

    public async Task Handle(GeneratePairwiseResultCommand request, CancellationToken ct)
    {
        var alternatives = await _alternativeRepository.GetAllAsync();
        var criteria = await _criterionRepository.GetAllAsync();
        var vectors = (await _vectorRepository
            .GetAllAsync())
            .Where(v => v.LprId == request.LprId)
            .ToList();

        var alternativeScores = new Dictionary<long, double>();

        await _resultRepository.DeleteByLprAndMethodAsync(request.LprId, "PairwiseComparison");
        await _comparisonRepository.DeleteByLprIdAsync(request.LprId);

        foreach (var alternative in alternatives)
        {
            double totalScore = 0;

            var alternativeVectors = vectors
                .Where(v => v.AlternativeId == alternative.Id)
                .ToList();

            foreach (var vector in alternativeVectors)
            {
                var criterion = criteria
                    .First(c => c.Id == vector.CriterionId);

                var criterionVectors = vectors
                    .Where(v => v.CriterionId == criterion.Id)
                    .ToList();

                var maxValue = criterionVectors.Max(v => v.Value);
                var minValue = criterionVectors.Min(v => v.Value);

                double normalized;

                if (criterion.IsBenefit)
                {
                    normalized =
                        maxValue == 0
                        ? 0
                        : vector.Value / maxValue;
                }
                else
                {
                    normalized =
                        vector.Value == 0
                        ? 0
                        : minValue / vector.Value;
                }

                totalScore += normalized * criterion.Weight;
            }

            alternativeScores.Add(alternative.Id, totalScore);
        }

        var comparisons = new List<PairwiseComparison>();
        var wins = alternatives.ToDictionary(x => x.Id, x => 0);

        for (int i = 0; i < alternatives.Count; i++)
        {
            for (int j = i + 1; j < alternatives.Count; j++)
            {
                var alt1 = alternatives[i];
                var alt2 = alternatives[j];

                var score1 = alternativeScores[alt1.Id];
                var score2 = alternativeScores[alt2.Id];

                long winnerId;
                string result;

                if (score1 >= score2)
                {
                    winnerId = alt1.Id;
                    wins[alt1.Id]++;
                    result = ">";
                }
                else
                {
                    winnerId = alt2.Id;
                    wins[alt2.Id]++;
                    result = "<";
                }

                comparisons.Add(new PairwiseComparison
                {
                    LprId = request.LprId,
                    Alternative1Id = alt1.Id,
                    Alternative2Id = alt2.Id,
                    WinnerAlternativeId = winnerId,
                    Score1 = Math.Round(score1, 3),
                    Score2 = Math.Round(score2, 3),
                    Result = result,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await _comparisonRepository.AddRangeAsync(comparisons);

        var ranked = wins
            .OrderByDescending(x => x.Value)
            .Select((x, index) => new Result
            {
                AlternativeId = x.Key,
                LprId = request.LprId,
                Score = x.Value,
                Rank = index + 1,
                Method = "PairwiseComparison",
                CreatedAt = DateTime.UtcNow
            })
            .ToList();

        await _resultRepository.AddRangeAsync(ranked);
    }
}