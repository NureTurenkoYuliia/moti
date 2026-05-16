using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetSimpson;

public class GetSimpsonQueryHandler : IRequestHandler<GetSimpsonQuery, List<SimpsonResultDto>>
{
    private readonly ICollectiveResultRepository _collectiveRepository;

    public GetSimpsonQueryHandler(ICollectiveResultRepository collectiveRepository)
    {
        _collectiveRepository = collectiveRepository;
    }

    public async Task<List<SimpsonResultDto>> Handle(GetSimpsonQuery request, CancellationToken ct)
    {
        var results = await _collectiveRepository.GetSimpsonCollectiveResults();
        
        return results
            .Select(x => new SimpsonResultDto
            {
                AlternativeName = x.Alternative.Name,
                WorstDefeat = (int)x.Score,
                Rank = x.Rank
            }).ToList();
    }
}