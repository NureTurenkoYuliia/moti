using DecisionSupportSystem.Application.Commands.GenerateBorda;
using DecisionSupportSystem.Application.Commands.GenerateSimpson;
using DecisionSupportSystem.Application.Commands.GenerateWeightedBorda;
using DecisionSupportSystem.Application.Commands.GetBorda;
using DecisionSupportSystem.Application.Commands.GetSimpson;
using DecisionSupportSystem.Application.Commands.GetVotingProfile;
using DecisionSupportSystem.Application.Commands.GetWeightedBorda;
using DecisionSupportSystem.Application.DTOs.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DecisionSupportSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CollectiveController : ControllerBase
{
    private readonly IMediator _mediator;

    public CollectiveController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("voting-profile")]
    public async Task<ActionResult<List<VotingProfileDto>>> GetVotingProfile(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetVotingProfileQuery(), ct));
    }

    [HttpPost("borda")]
    public async Task<IActionResult> GenerateBorda(CancellationToken ct)
    {
        await _mediator.Send(new GenerateBordaCommand(), ct);
        return Ok();
    }

    [HttpGet("borda")]
    public async Task<ActionResult<List<CollectiveResultDto>>> GetBorda(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetBordaQuery(), ct));
    }

    [HttpPost("simpson")]
    public async Task<IActionResult> GenerateSimpson(CancellationToken ct)
    {
        await _mediator.Send(new GenerateSimpsonCommand(), ct);
        return Ok();
    }

    [HttpGet("simpson")]
    public async Task<ActionResult<List<SimpsonResultDto>>> GetSimpson(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetSimpsonQuery(), ct));
    }

    [HttpPost("weighted-borda")]
    public async Task<IActionResult> GenerateWeightedBorda(CancellationToken ct)
    {
        await _mediator.Send(new GenerateWeightedBordaCommand(), ct);
        return Ok();
    }

    [HttpGet("weighted-borda")]
    public async Task<ActionResult<List<CollectiveResultDto>>> GetWeightedBorda(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetWeightedBordaQuery(), ct));
    }
}
