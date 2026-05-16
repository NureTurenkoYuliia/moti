using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetVotingProfile;

public class GetVotingProfileQueryHandler : IRequestHandler<GetVotingProfileQuery, List<VotingProfileDto>>
{
    private readonly IResultRepository _repository;

    public GetVotingProfileQueryHandler(IResultRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<VotingProfileDto>> Handle(GetVotingProfileQuery request, CancellationToken ct)
    {
        var results = await _repository.GetPairwiseComparisonResults();

        var grouped = results.GroupBy(x => x.LprId);

        return grouped
            .Select(group => new VotingProfileDto
            {
                LprName = group.First().Lpr.Name,
                Alternatives = group
                    .OrderBy(x => x.Rank)
                    .Select(x => x.Alternative.Name)
                    .ToList()
            })
            .ToList();
    }
}