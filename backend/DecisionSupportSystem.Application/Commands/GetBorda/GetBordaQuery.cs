using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetBorda;

public record GetBordaQuery : IRequest<List<CollectiveResultDto>>;
