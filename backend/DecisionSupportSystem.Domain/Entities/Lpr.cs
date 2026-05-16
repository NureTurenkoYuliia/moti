namespace DecisionSupportSystem.Domain.Entities;

public class Lpr : BaseEntity
{
    public string Name { get; set; } = null!;
    public int Range { get; set; }

    public ICollection<Result> Results { get; set; } = new List<Result>();
}
