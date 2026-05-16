using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.DTOs.Criterion;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DecisionSupportSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CriteriaController : ControllerBase
{
    private readonly ICriterionRepository _repository;

    public CriteriaController(ICriterionRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var criteria = await _repository.GetAllAsync();
        return Ok(criteria);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        var criterion = await _repository.GetByIdAsync(id);

        if (criterion == null)
        {
            return NotFound(new { message = $"Criterion with ID {id} not found." });
        }

        return Ok(criterion);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCriterionRequest request)
    {
        var criterion = new Criterion
        {
            Name = request.Name,
            Type = request.Type,
            ScaleType = request.ScaleType,
            IsBenefit = request.IsBenefit,
            Weight = request.Weight
        };

        await _repository.AddAsync(criterion);
        return Ok(criterion);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, UpdateCriterionRequest request)
    {
        var criterion = await _repository.GetByIdAsync(id);
        if (criterion is null)
            return NotFound();

        criterion.Name = request.Name;
        criterion.Type = request.Type;
        criterion.ScaleType = request.ScaleType;
        criterion.IsBenefit = request.IsBenefit;
        criterion.Weight = request.Weight;

        await _repository.UpdateAsync(criterion);
        return Ok(criterion);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var criterion = await _repository.GetByIdAsync(id);
        if (criterion is null)
            return NotFound();

        await _repository.DeleteAsync(criterion);
        return NoContent();
    }
}
