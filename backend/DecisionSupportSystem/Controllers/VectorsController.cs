using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.Commands.EvaluateAlternative;
using DecisionSupportSystem.Application.DTOs.Vectors;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DecisionSupportSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VectorsController : ControllerBase
{
    private readonly IVectorRepository _repository;
    private readonly IMediator _mediator;

    public VectorsController(IVectorRepository repository, IMediator mediator)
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

    [HttpPost("evaluate")]
    public async Task<IActionResult> Evaluate([FromBody] EvaluateAlternativeCommand command, CancellationToken ct)
    {
        await _mediator.Send(command, ct);

        return Ok(new
        {
            Message = "Alternative evaluated successfully"
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateVectorDto request)
    {
        var vector = await _repository.GetByIdAsync(id);
        if (vector is null)
            return NotFound();

        vector.Value = request.Value;

        await _repository.UpdateAsync(vector);
        return Ok(vector);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var vector = await _repository.GetByIdAsync(id);
        if (vector is null)
            return NotFound();

        await _repository.DeleteAsync(vector);
        return NoContent();
    }
}