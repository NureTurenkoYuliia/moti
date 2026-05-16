namespace DecisionSupportSystem.Domain.Entities;

public class Result : BaseEntity
{
    public long AlternativeId { get; set; }
    public Alternative Alternative { get; set; } = null!;

    public long LprId { get; set; }
    public Lpr Lpr { get; set; } = null!;

    public double Score { get; set; }
    public int Rank { get; set; }
    public string Method { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
