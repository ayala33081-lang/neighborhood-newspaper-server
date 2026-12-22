using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class ThreadsControllerTests
{
    [Fact] public async Task GetAll_ReturnsOk(){var x=new List<ThreadDto>();var s=new Mock<IThreadService>();s.Setup(a=>a.GetAllAsync()).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new ThreadsController(s.Object).GetAll()).Result).Value);}
    [Fact] public async Task GetById_WhenMissing_ReturnsNotFound(){var s=new Mock<IThreadService>();s.Setup(a=>a.GetByIdAsync(1)).ReturnsAsync((ThreadDetailsDto?)null);Assert.IsType<NotFoundResult>((await new ThreadsController(s.Object).GetById(1)).Result);}
    [Fact] public async Task GetByCustomer_ReturnsOk(){var x=new List<ThreadDto>();var s=new Mock<IThreadService>();s.Setup(a=>a.GetByCustomerIdAsync(2)).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new ThreadsController(s.Object).GetByCustomer(2)).Result).Value);}
    [Fact] public async Task GetByAd_WhenMissing_ReturnsNotFound(){var s=new Mock<IThreadService>();s.Setup(a=>a.GetByAdIdAsync(2)).ReturnsAsync((ThreadDto?)null);Assert.IsType<NotFoundResult>((await new ThreadsController(s.Object).GetByAd(2)).Result);}
    [Fact] public async Task GetGeneral_WhenFound_ReturnsOk(){var x=new ThreadDto{ThreadId=3};var s=new Mock<IThreadService>();s.Setup(a=>a.GetGeneralByCustomerIdAsync(2)).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new ThreadsController(s.Object).GetGeneral(2)).Result).Value);}
    [Fact] public async Task Post_ReturnsCreatedAtGetById(){var x=new ThreadDto{ThreadId=4};var s=new Mock<IThreadService>();s.Setup(a=>a.AddAsync(It.IsAny<ThreadPostDto>())).ReturnsAsync(x);var r=Assert.IsType<CreatedAtActionResult>((await new ThreadsController(s.Object).Post(new())).Result);Assert.Equal(nameof(ThreadsController.GetById),r.ActionName);Assert.Equal(4,r.RouteValues!["id"]);}
    [Fact] public async Task Delete_WhenTrue_ReturnsNoContent(){var s=new Mock<IThreadService>();s.Setup(a=>a.DeleteAsync(1)).ReturnsAsync(true);Assert.IsType<NoContentResult>(await new ThreadsController(s.Object).Delete(1));}
}
