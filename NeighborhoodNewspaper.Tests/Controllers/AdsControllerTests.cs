using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class AdsControllerTests
{
    [Fact] public async Task GetAll_ReturnsOkWithAds(){var x=new List<AdDto>();var s=new Mock<IAdService>();s.Setup(a=>a.GetAllAsync()).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new AdsController(s.Object).GetAll()).Result).Value);}
    [Fact] public async Task GetById_WhenMissing_ReturnsNotFound(){var s=new Mock<IAdService>();s.Setup(a=>a.GetByIdAsync(1)).ReturnsAsync((AdDto?)null);Assert.IsType<NotFoundResult>((await new AdsController(s.Object).GetById(1)).Result);}
    [Fact] public async Task GetByCustomer_WithoutStatus_UsesCustomerQuery(){var s=new Mock<IAdService>();s.Setup(a=>a.GetByCustomerIdAsync(2)).ReturnsAsync(new List<AdDto>());await new AdsController(s.Object).GetByCustomer(2,null);s.Verify(a=>a.GetByCustomerIdAsync(2),Times.Once);s.Verify(a=>a.GetByCustomerAndStatusAsync(It.IsAny<int>(),It.IsAny<string>()),Times.Never);}
    [Fact] public async Task GetByCustomer_WithStatus_UsesCombinedQuery(){var s=new Mock<IAdService>();s.Setup(a=>a.GetByCustomerAndStatusAsync(2,"Submitted")).ReturnsAsync(new List<AdDto>());await new AdsController(s.Object).GetByCustomer(2,"Submitted");s.Verify(a=>a.GetByCustomerAndStatusAsync(2,"Submitted"),Times.Once);s.Verify(a=>a.GetByCustomerIdAsync(It.IsAny<int>()),Times.Never);}
    [Fact] public async Task GetPrice_WhenMissing_ReturnsNotFound(){var s=new Mock<IAdService>();s.Setup(a=>a.CalculatePriceAsync(It.IsAny<AdPriceRequestDto>())).ReturnsAsync((AdPriceResultDto?)null);Assert.IsType<NotFoundResult>((await new AdsController(s.Object).GetPrice(new())).Result);}
    [Fact] public async Task Post_ReturnsCreatedAtGetById(){var x=new AdDto{AdId=5};var s=new Mock<IAdService>();s.Setup(a=>a.SubmitAsync(It.IsAny<AdPostDto>())).ReturnsAsync(x);var r=Assert.IsType<CreatedAtActionResult>((await new AdsController(s.Object).Post(new())).Result);Assert.Equal(nameof(AdsController.GetById),r.ActionName);Assert.Equal(5,r.RouteValues!["id"]);}
    [Fact] public async Task Resubmit_WhenMissing_ReturnsNotFound(){var s=new Mock<IAdService>();s.Setup(a=>a.ResubmitAsync(1)).ReturnsAsync((AdDto?)null);Assert.IsType<NotFoundResult>((await new AdsController(s.Object).Resubmit(1)).Result);}
    [Fact] public async Task Approve_PassesChangedByAndReturnsOk(){var x=new AdDto{AdId=1};var s=new Mock<IAdService>();s.Setup(a=>a.ApproveAsync(1,9)).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new AdsController(s.Object).Approve(1,9)).Result).Value);s.Verify(a=>a.ApproveAsync(1,9),Times.Once);}
    [Fact] public async Task Reject_PassesChangedByAndReturnsOk(){var x=new AdDto{AdId=1};var s=new Mock<IAdService>();s.Setup(a=>a.RejectAsync(1,It.IsAny<AdRejectDto>(),9)).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new AdsController(s.Object).Reject(1,new(),9)).Result).Value);s.Verify(a=>a.RejectAsync(1,It.IsAny<AdRejectDto>(),9),Times.Once);}
    [Fact] public async Task Put_WhenFalse_ReturnsNotFound(){var s=new Mock<IAdService>();s.Setup(a=>a.UpdateAsync(1,It.IsAny<AdUpdateDto>())).ReturnsAsync(false);Assert.IsType<NotFoundResult>(await new AdsController(s.Object).Put(1,new()));}
    [Fact] public async Task Delete_WhenTrue_ReturnsNoContent(){var s=new Mock<IAdService>();s.Setup(a=>a.DeleteAsync(1)).ReturnsAsync(true);Assert.IsType<NoContentResult>(await new AdsController(s.Object).Delete(1));}
}
