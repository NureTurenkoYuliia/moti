using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetVotingProfile;

public record GetVotingProfileQuery : IRequest<List<VotingProfileDto>>;