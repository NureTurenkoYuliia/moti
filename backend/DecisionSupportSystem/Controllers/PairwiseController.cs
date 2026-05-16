using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.Commands.GeneratePairwiseResult;
using DecisionSupportSystem.Application.Commands.GetPairwiseRanking;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DecisionSupportSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PairwiseController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IPairwiseComparisonRepository _repository;

    public PairwiseController(IMediator mediator, IPairwiseComparisonRepository comparisonRepository)
    {
        _mediator = mediator;
        _repository = comparisonRepository;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GeneratePairwiseResultCommand command, CancellationToken ct)
    {
        await _mediator.Send(command, ct);

        return Ok();
    }


    [HttpGet("{lprId}")]
    public async Task<IActionResult> GetByLpr(int lprId, CancellationToken ct)
    {
        var result = await _repository.GetByLprIdAsync(lprId);

        return Ok(result);
    }

    [HttpGet("{lprId}/ranking")]
    public async Task<IActionResult> GetRanking(int lprId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetPairwiseRankingQuery(lprId));
        return Ok(result);
    }
}