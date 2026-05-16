using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetWeightedBorda;

public record GetWeightedBordaQuery : IRequest<List<CollectiveResultDto>>;