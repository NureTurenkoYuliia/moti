using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetSimpson;

public record GetSimpsonQuery : IRequest<List<SimpsonResultDto>>;