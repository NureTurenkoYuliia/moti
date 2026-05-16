using MediatR;

namespace DecisionSupportSystem.Application.Commands.EvaluateAlternative;

public record EvaluateAlternativeCommand(
    long LprId,
    long AlternativeId,
    long CriterionId,
    double Value) : IRequest;