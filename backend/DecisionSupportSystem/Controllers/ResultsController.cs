using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.Commands.GenerateResult;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DecisionSupportSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResultsController : ControllerBase
{
    private readonly IResultRepository _repository;
    private readonly IMediator _mediator;

    public ResultsController(IResultRepository repository, IMediator mediator)
    {
        _repository = repository;
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vectors = await _repository.GetAllAsync();
        return Ok(vectors);
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateResultCommand command, CancellationToken ct)
    {
        await _mediator.Send(command, ct);

        return Ok(new
        {
            Message = "Results generated successfully"
        });
    }
}