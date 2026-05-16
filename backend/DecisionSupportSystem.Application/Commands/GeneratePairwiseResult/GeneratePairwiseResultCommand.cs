using MediatR;

namespace DecisionSupportSystem.Application.Commands.GeneratePairwiseResult;

public record GeneratePairwiseResultCommand(int LprId) : IRequest;