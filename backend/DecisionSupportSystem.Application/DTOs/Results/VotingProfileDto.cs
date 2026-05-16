namespace DecisionSupportSystem.Application.DTOs.Results;

public class VotingProfileDto
{
    public string LprName { get; set; } = string.Empty;

    public List<string> Alternatives { get; set; }
}
