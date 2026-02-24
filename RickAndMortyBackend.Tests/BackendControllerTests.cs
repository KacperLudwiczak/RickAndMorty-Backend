using Microsoft.AspNetCore.Mvc;
using Moq;
using RickAndMortyBackend.Api.Controllers;
using RickAndMortyBackend.Api.DTOs;
using RickAndMortyBackend.Api.Services;

namespace RickAndMortyBackend.Tests;

public class BackendControllerTests
{
    [Fact]
    public async Task Search_ReturnOk_WhenResults()
    {
        // ARRANGE
        var mockService = new Mock<IBackendService>();
        var results = new List<SearchResult> 
        { 
            new SearchResult { Name = "Rick", Type = "character", Url = "http://test-url" } 
        };
        mockService.Setup(s => s.SearchAsync("rick", 30))
            .ReturnsAsync(results);
        var controller = new BackendController(mockService.Object);

        // ACT
        var result = await controller.Search("rick", 30);

        // ASSERT
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedList = Assert.IsAssignableFrom<IEnumerable<SearchResult>>(okResult.Value);
        Assert.Single(returnedList); 
    }

    [Fact]
    public async Task Search_ReturnBadRequest_WhenTermParameterIsMissing()
    {
        // ARRANGE
        var mockService = new Mock<IBackendService>();
        var controller = new BackendController(mockService.Object);

        // ACT
        var result = await controller.Search("", 10);

        // ASSERT
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Search term is required.", badRequestResult.Value);
    }

    [Fact]
    public async Task Search_ReturnOkWithEmptyList_WhenNoResultsFound()
    {
        // ARRANGE
        var mockService = new Mock<IBackendService>();
        mockService.Setup(s => s.SearchAsync("???", null))
            .ReturnsAsync(new List<SearchResult>());          
        var controller = new BackendController(mockService.Object);

        // ACT
        var result = await controller.Search("???", null);

        // ASSERT
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedList = Assert.IsAssignableFrom<IEnumerable<SearchResult>>(okResult.Value);
        Assert.Empty(returnedList); 
    }

    [Fact]
    public async Task GetTopPairs_ReturnOk_WhenResultsExist()
    {
        // ARRANGE
        var mockService = new Mock<IBackendService>();
        var pairs = new List<PairResult>
        {
            new PairResult 
            { 
                Character1 = new CharacterDto { Name = "Rick Sanchez", Url = "url1" },
                Character2 = new CharacterDto { Name = "Morty Smith", Url = "url2" },
                Episodes = 51
            }
        };
        mockService.Setup(s => s.GetTopPairsAsync(10, 60, 5))
            .ReturnsAsync(pairs);           
        var controller = new BackendController(mockService.Object);

        // ACT
        var result = await controller.GetTopPairs(10, 60, 5);

        // ASSERT
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedList = Assert.IsAssignableFrom<IEnumerable<PairResult>>(okResult.Value);
        Assert.Single(returnedList);
    }

    [Fact]
    public async Task GetTopPairs_UsesDefaultLimit_WhenLimitIsNotProvided()
    {
        // ARRANGE
        var mockService = new Mock<IBackendService>();
        mockService.Setup(s => s.GetTopPairsAsync(null, null, 20))
            .ReturnsAsync(new List<PairResult>());        
        var controller = new BackendController(mockService.Object);

        // ACT
        var result = await controller.GetTopPairs(null, null);

        // ASSERT
        Assert.IsType<OkObjectResult>(result);
        mockService.Verify(s => s.GetTopPairsAsync(null, null, 20), Times.Once);
    }
}