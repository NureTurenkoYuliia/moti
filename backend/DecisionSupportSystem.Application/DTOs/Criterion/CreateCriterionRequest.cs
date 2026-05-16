using DecisionSupportSystem.Domain.Enums;

namespace DecisionSupportSystem.Application.DTOs.Criterion;

public class CreateCriterionRequest
{
    public string Name { get; set; } = null!;
    public CriterionType Type { get; set; }
    public ScaleType ScaleType { get; set; }
    public bool IsBenefit { get; set; }
    public double Weight { get; set; }
}