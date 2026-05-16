namespace DecisionSupportSystem.Domain.Entities;

public class PairwiseComparison : BaseEntity
{
    public long LprId { get; set; }
    public Lpr Lpr { get; set; } = null!;

    public long? Alternative1Id { get; set; }
    public Alternative? Alternative1 { get; set; }

    public long? Alternative2Id { get; set; }
    public Alternative? Alternative2 { get; set; }

    public long WinnerAlternativeId { get; set; }

    public double Score1 { get; set; }
    public double Score2 { get; set; }

    public string Result { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
