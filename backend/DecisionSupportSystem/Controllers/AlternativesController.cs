using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.DTOs.Alternative;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DecisionSupportSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlternativesController : ControllerBase
{
    private readonly IAlternativeRepository _repository;

    public AlternativesController(IAlternativeRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var alternatives = await _repository.GetAllAsync();
        return Ok(alternatives);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        var alternative = await _repository.GetByIdAsync(id);

        if (alternative == null)
        {
            return NotFound(new { message = $"Alternative with ID {id} not found." });
        }

        return Ok(alternative);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateAlternativeRequest request)
    {
        var alternative = new Alternative
        {
            Name = request.Name,
            Description = request.Description
        };

        await _repository.AddAsync(alternative);
        return Ok(alternative);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, UpdateAlternativeRequest request)
    {
        var alternative = await _repository.GetByIdAsync(id);
        if (alternative is null)
            return NotFound();

        alternative.Name = request.Name;
        alternative.Description = request.Description;

        await _repository.UpdateAsync(alternative);
        return Ok(alternative);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var alternative = await _repository.GetByIdAsync(id);
        if (alternative is null)
            return NotFound();

        await _repository.DeleteAsync(alternative);
        return NoContent();
    }
}
