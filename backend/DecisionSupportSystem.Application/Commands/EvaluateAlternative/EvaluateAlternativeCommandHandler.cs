using DecisionSupportSystem.Application.Abstractions;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.EvaluateAlternative;

public class EvaluateAlternativeCommandHandler : IRequestHandler<EvaluateAlternativeCommand>
{
    private readonly IVectorRepository _vectorRepository;
    private readonly ILprRepository _lprRepository;
    private readonly IAlternativeRepository _alternativeRepository;
    private readonly ICriterionRepository _criterionRepository;

    public EvaluateAlternativeCommandHandler(
        IVectorRepository vectorRepository,
        ILprRepository lprRepository,
        IAlternativeRepository alternativeRepository,
        ICriterionRepository criterionRepository)
    {
        _vectorRepository = vectorRepository;
        _lprRepository = lprRepository;
        _alternativeRepository = alternativeRepository;
        _criterionRepository = criterionRepository;
    }

    public async Task Handle(EvaluateAlternativeCommand command, CancellationToken cancellationToken)
    {
        if (command.Value < 0)
            throw new Exception("Value cannot be negative.");

        var lpr = await _lprRepository.GetByIdAsync(command.LprId);
        if (lpr is null)
            throw new Exception("Lpr not found.");

        var alternative = await _alternativeRepository.GetByIdAsync(command.AlternativeId);
        if (alternative is null)
            throw new Exception("Alternative not found.");

        var criterion = await _criterionRepository.GetByIdAsync(command.CriterionId);
        if (criterion is null)
            throw new Exception("Criterion not found.");

        var existing = await _vectorRepository
            .ExistsAsync(command.LprId, command.AlternativeId, command.CriterionId);

        if (existing) return;
        
        var vector = new Domain.Entities.Vector
        {
            LprId = command.LprId,
            AlternativeId = command.AlternativeId,
            CriterionId = command.CriterionId,
            Value = command.Value
        };

        await _vectorRepository.AddAsync(vector);
    }
}
