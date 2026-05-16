namespace DecisionSupportSystem.Domain.Entities;

public class Alternative : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public ICollection<Vector> Vectors { get; set; } = new List<Vector>();
    public ICollection<Result> Results { get; set; } = new List<Result>();
}