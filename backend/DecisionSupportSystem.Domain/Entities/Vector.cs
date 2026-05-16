namespace DecisionSupportSystem.Domain.Entities;

public class Vector : BaseEntity
{
    public long LprId { get; set; }
    public Lpr Lpr { get; set; } = null!;

    public long AlternativeId { get; set; }
    public Alternative Alternative { get; set; } = null!;

    public long CriterionId { get; set; }
    public Criterion Criterion { get; set; } = null!;

    public double Value { get; set; }
}
