using MediatR;

namespace DecisionSupportSystem.Application.Commands.GenerateResult;

public record GenerateResultCommand (long LprId) : IRequest;