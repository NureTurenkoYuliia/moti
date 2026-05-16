namespace DecisionSupportSystem.Application.DTOs.Alternative;

public class UpdateAlternativeRequest
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}