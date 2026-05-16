namespace DecisionSupportSystem.Application.DTOs.Results;

public class SimpsonResultDto
{
    public string AlternativeName { get; set; } = string.Empty;

    public int WorstDefeat { get; set; }

    public int Rank { get; set; }
}
