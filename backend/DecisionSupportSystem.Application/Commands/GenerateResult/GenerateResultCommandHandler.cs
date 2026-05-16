using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Domain.Entities;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GenerateResult;

public class GenerateResultCommandHandler : IRequestHandler<GenerateResultCommand>
{
    private readonly IAlternativeRepository _alternativeRepository;
    private readonly IVectorRepository _vectorRepository;
    private readonly ICriterionRepository _criterionRepository;
    private readonly IResultRepository _resultRepository;

    public GenerateResultCommandHandler(
        IAlternativeRepository alternativeRepository,
        IVectorRepository vectorRepository,
        ICriterionRepository criterionRepository,
        IResultRepository resultRepository)
    {
        _alternativeRepository = alternativeRepository;
        _vectorRepository = vectorRepository;
        _criterionRepository = criterionRepository;
        _resultRepository = resultRepository;
    }

    public async Task Handle(GenerateResultCommand command, CancellationToken ct)
    {
        var alternatives = await _alternativeRepository.GetAllAsync();
        var criteria = await _criterionRepository.GetAllAsync();
        var vectors = await _vectorRepository.GetAllAsync();

        await _resultRepository.DeleteByLprAndMethodAsync(command.LprId, "WeightedSum");

        var results = new List<Result>();

        foreach (var alternative in alternatives)
        {
            double totalScore = 0;

            var alternativeVectors = vectors
                .Where(v => v.LprId == command.LprId && v.AlternativeId == alternative.Id)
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

                double normalizedValue;

                if (criterion.IsBenefit)
                {
                    normalizedValue =
                        maxValue == 0 ? 0 : vector.Value / maxValue;
                }
                else
                {
                    normalizedValue =
                        vector.Value == 0 ? 0: minValue / vector.Value;
                }

                totalScore += normalizedValue * criterion.Weight;
            }

            results.Add(new Result
            {
                AlternativeId = alternative.Id,
                LprId = command.LprId,
                Score = Math.Round(totalScore, 3),
                Method = "WeightedSum",
                CreatedAt = DateTime.UtcNow
            });
        }

        var rankedResults = results
            .OrderByDescending(r => r.Score)
            .ToList();

        for (int i = 0; i < rankedResults.Count; i++)
        {
            rankedResults[i].Rank = i + 1;
        }

        await _resultRepository.AddRangeAsync(rankedResults);
    }
}