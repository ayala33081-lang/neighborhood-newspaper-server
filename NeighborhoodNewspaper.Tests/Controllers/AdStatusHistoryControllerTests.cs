using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class AdStatusHistoryControllerTests
{
    [Fact] public async Task GetAll_ReturnsOkWithHistory(){var x=new List<AdStatusHistoryDto>();var s=new Mock<IAdStatusHistoryService>();s.Setup(a=>a.GetAllAsync()).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new AdStatusHistoryController(s.Object).GetAll()).Result).Value);}
    [Fact] public async Task GetById_WhenMissing_ReturnsNotFound(){var s=new Mock<IAdStatusHistoryService>();s.Setup(a=>a.GetByIdAsync(1)).ReturnsAsync((AdStatusHistoryDto?)null);Assert.IsType<NotFoundResult>((await new AdStatusHistoryController(s.Object).GetById(1)).Result);}
    [Fact] public async Task GetByAd_ReturnsOkWithHistory(){var x=new List<AdStatusHistoryDto>();var s=new Mock<IAdStatusHistoryService>();s.Setup(a=>a.GetByAdIdAsync(2)).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new AdStatusHistoryController(s.Object).GetByAd(2)).Result).Value);}
    [Fact] public async Task Post_WhenMissing_ReturnsNotFound(){var s=new Mock<IAdStatusHistoryService>();s.Setup(a=>a.AddAsync(It.IsAny<AdStatusHistoryPostDto>())).ReturnsAsync((AdStatusHistoryDto?)null);Assert.IsType<NotFoundResult>((await new AdStatusHistoryController(s.Object).Post(new())).Result);}
    [Fact] public async Task Post_WhenCreated_ReturnsCreatedAtGetById(){var x=new AdStatusHistoryDto{AdStatusHistoryId=6};var s=new Mock<IAdStatusHistoryService>();s.Setup(a=>a.AddAsync(It.IsAny<AdStatusHistoryPostDto>())).ReturnsAsync(x);var r=Assert.IsType<CreatedAtActionResult>((await new AdStatusHistoryController(s.Object).Post(new())).Result);Assert.Equal(nameof(AdStatusHistoryController.GetById),r.ActionName);Assert.Equal(6,r.RouteValues!["id"]);}
    [Fact] public async Task Delete_WhenFalse_ReturnsNotFound(){var s=new Mock<IAdStatusHistoryService>();s.Setup(a=>a.DeleteAsync(1)).ReturnsAsync(false);Assert.IsType<NotFoundResult>(await new AdStatusHistoryController(s.Object).Delete(1));}
}
