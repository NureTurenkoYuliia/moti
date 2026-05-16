using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetWeightedBorda;

internal class GetWeightedBordaQueryHandler : IRequestHandler<GetWeightedBordaQuery, List<CollectiveResultDto>>
{
    private readonly ICollectiveResultRepository _collectiveRepository;

    public GetWeightedBordaQueryHandler(ICollectiveResultRepository collectiveRepository)
    {
        _collectiveRepository = collectiveRepository;
    }

    public async Task<List<CollectiveResultDto>> Handle(GetWeightedBordaQuery request, CancellationToken ct)
    {
        var results = await _collectiveRepository.GetWeightedBordaCollectiveResults();

        return results
            .Select(x => new CollectiveResultDto
            {
                AlternativeName = x.Alternative.Name,
                Score = x.Score,
                Rank = x.Rank
            }).ToList();
    }
}