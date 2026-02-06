using FacilitiesApi.Controllers;
using FacilitiesApi.Models;
using FacilitiesApi.Repositories;
using FacilitiesApi.ResponseModels;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests;

public class LendersControllerTests
{
    [Fact]
    public async Task GetLender_WhenLenderExists_ReturnsOkWithLender()
    {
        var mockRepository = new Mock<ILenderRepository>();
        var lender = new Lender { Id = 1, Name = "Test Lender" };
        mockRepository.Setup(repo => repo.GetLender(1))
            .ReturnsAsync(lender);
        var controller = new LendersController(mockRepository.Object);
        
        var result = await controller.GetLender(1);
        
        var okResult = Assert.IsType<OkObjectResult>(result);
        // If the assertion passes, okResult will be the response from the API, cast to OkObjectResult
        var returnedLender = Assert.IsType<LenderResponse>(okResult.Value);
        Assert.Equal(1, returnedLender.Id);
        Assert.Equal("Test Lender", returnedLender.Name);
    }
    
    [Fact]
    public async Task GetLender_WhenLenderDoesNotExist_ReturnsNotFound()
    {
        var mockRepository = new Mock<ILenderRepository>();
        mockRepository.Setup(repo => repo.GetLender(1))
            .ReturnsAsync(null as Lender);
        // Moq needs to know the type of the value you're returning, even when that value is null.
        var controller = new LendersController(mockRepository.Object);
        
        var result = await controller.GetLender(1);
        
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(expected: "No lender with ID: 1", actual: notFoundResult.Value);
    }
}