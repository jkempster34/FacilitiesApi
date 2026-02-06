using FacilitiesApi.Models;
using FacilitiesApi.Repositories;
using FacilitiesApi.RequestModels;
using FacilitiesApi.ResponseModels;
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
        
        var reponse = MapToResponse(lender);
        
        return Ok(reponse);
    }

    [HttpGet]
    public async Task<IActionResult> GetLenders()
    {
        var lenders = await _repository.GetAllLenders();
        
        var response = lenders.Select(lender => MapToResponse(lender));
        
        return Ok(response);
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
    
    private static LenderResponse MapToResponse(Lender lender)
    {
        return new LenderResponse 
        { 
            Id = lender.Id,
            Name = lender.Name, 
            Facilities = lender.Facilities 
                .Select(facility => new FacilityResponse { Id = facility.Id, Amount = facility.Amount }) 
                .ToList() 
        };
    }
}