using FacilitiesApi.Models;
using FacilitiesApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FacilitiesApi.Controllers;

[ApiController]
[Route("[controller]")]
public class LendersController : ControllerBase
{
    private readonly ILenderRepository _repository;

    public LendersController(ILenderRepository repository)
    {
        _repository = repository;
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetLender(int id)
    {
        var lender = await _repository.GetLender(id);

        if (lender == null)
        {
            return NotFound($"No lender with ID: {id}");
        }
        
        return Ok(lender);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetLenders()
    {
        var lenders = await _repository.GetAllLenders();
        
        return Ok(lenders);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddLender([FromBody] Lender lender)
    {
        await _repository.AddLender(lender);
        
        return Created();
    }
}