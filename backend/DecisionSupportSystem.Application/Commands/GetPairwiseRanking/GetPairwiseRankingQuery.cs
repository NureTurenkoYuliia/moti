using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;

namespace DecisionSupportSystem.Application.Commands.GetPairwiseRanking;

public record GetPairwiseRankingQuery(long lprId) : IRequest<List<PairwiseRankingDto>>;