using DecisionSupportSystem.Domain.Enums;

namespace DecisionSupportSystem.Domain.Entities;

public class Criterion : BaseEntity
{
    public string Name { get; set; } = null!;
    public CriterionType Type { get; set; }
    public ScaleType ScaleType { get; set; }
    public bool IsBenefit { get; set; }
    public double Weight { get; set; }

    public ICollection<Vector> Vectors { get; set; } = new List<Vector>();
}
