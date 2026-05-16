namespace DecisionSupportSystem.Application.DTOs.Results;

public class CollectiveResultDto
{
    public string AlternativeName { get; set; } = string.Empty;

    public double Score { get; set; }

    public int Rank { get; set; }
}
