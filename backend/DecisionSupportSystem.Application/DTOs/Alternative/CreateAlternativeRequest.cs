namespace DecisionSupportSystem.Application.DTOs.Alternative;

public class CreateAlternativeRequest
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}