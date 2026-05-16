using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.DTOs.Lpr;
using DecisionSupportSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DecisionSupportSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LprsController : ControllerBase
{
    private readonly ILprRepository _repository;

    public LprsController(ILprRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var lprs = await _repository.GetAllAsync();
        return Ok(lprs);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterLprRequest request)
    {
        var lpr = new Lpr
        {
            Name = request.Name,
            Range = request.Range
        };

        await _repository.AddAsync(lpr);
        return Ok(lpr);
    }
}