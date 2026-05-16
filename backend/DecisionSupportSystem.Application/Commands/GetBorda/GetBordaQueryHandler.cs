using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetBorda;

public class GetBordaQueryHandler : IRequestHandler<GetBordaQuery, List<CollectiveResultDto>>
{
    private readonly ICollectiveResultRepository _collectiveRepository;

    public GetBordaQueryHandler(ICollectiveResultRepository collectiveRepository)
    {
        _collectiveRepository = collectiveRepository;
    }

    public async Task<List<CollectiveResultDto>> Handle(GetBordaQuery request, CancellationToken ct)
    {
        var results = await _collectiveRepository.GetBordaCollectiveResults();

        return results
            .Select(x => new CollectiveResultDto
            {
                AlternativeName = x.Alternative.Name,
                Score = x.Score,
                Rank = x.Rank
            }).ToList();
    }
}