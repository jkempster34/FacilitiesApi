using FacilitiesApi.Models;
using FacilitiesApi.Repositories;
using FacilitiesApi.RequestModels;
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
    public async Task<IActionResult> AddLender([FromBody] CreateLenderRequest lender)
    {
        var dbLender = new Lender
        {
            Name = lender.Name
        };
        
        await _repository.AddLender(dbLender);
        
        return Created();
    }
}