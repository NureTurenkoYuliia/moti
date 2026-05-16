namespace DecisionSupportSystem.Application.DTOs.Results;

public class PairwiseRankingDto
{
    public long AlternativeId { get; set; }

    public string AlternativeName { get; set; } = string.Empty;

    public int Wins { get; set; }

    public int Rank { get; set; }
}
