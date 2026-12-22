using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class CustomerProfilesControllerTests
{
    [Fact] public async Task GetAll_ReturnsOkWithProfiles() { var x=new List<CustomerProfileDto>(); var s=new Mock<ICustomerProfileService>(); s.Setup(a=>a.GetAllAsync()).ReturnsAsync(x); Assert.Same(x,Assert.IsType<OkObjectResult>((await new CustomerProfilesController(s.Object).GetAll()).Result).Value); }
    [Fact] public async Task GetById_WhenMissing_ReturnsNotFound() { var s=new Mock<ICustomerProfileService>(); s.Setup(a=>a.GetByIdAsync(1)).ReturnsAsync((CustomerProfileDto?)null); Assert.IsType<NotFoundResult>((await new CustomerProfilesController(s.Object).GetById(1)).Result); }
    [Fact] public async Task GetByUserId_WhenFound_ReturnsOk() { var x=new CustomerProfileDto{CustomerId=2}; var s=new Mock<ICustomerProfileService>(); s.Setup(a=>a.GetByUserIdAsync(3)).ReturnsAsync(x); Assert.Same(x,Assert.IsType<OkObjectResult>((await new CustomerProfilesController(s.Object).GetByUserId(3)).Result).Value); }
    [Fact] public async Task Post_ReturnsCreatedAtGetById() { var x=new CustomerProfileDto{CustomerId=4}; var s=new Mock<ICustomerProfileService>(); s.Setup(a=>a.AddAsync(It.IsAny<CustomerProfilePostDto>())).ReturnsAsync(x); var r=Assert.IsType<CreatedAtActionResult>((await new CustomerProfilesController(s.Object).Post(new())).Result); Assert.Equal(nameof(CustomerProfilesController.GetById),r.ActionName); Assert.Equal(4,r.RouteValues!["id"]); }
    [Fact] public async Task Put_WhenTrue_ReturnsNoContent() { var s=new Mock<ICustomerProfileService>(); s.Setup(a=>a.UpdateAsync(1,It.IsAny<CustomerProfileUpdateDto>())).ReturnsAsync(true); Assert.IsType<NoContentResult>(await new CustomerProfilesController(s.Object).Put(1,new())); }
    [Fact] public async Task SetRegular_WhenMissing_ReturnsNotFound() { var s=new Mock<ICustomerProfileService>(); s.Setup(a=>a.SetRegularAsync(1,true)).ReturnsAsync((CustomerProfileDto?)null); Assert.IsType<NotFoundResult>((await new CustomerProfilesController(s.Object).SetRegular(1,true)).Result); }
    [Fact] public async Task Delete_WhenFalse_ReturnsNotFound() { var s=new Mock<ICustomerProfileService>(); s.Setup(a=>a.DeleteAsync(1)).ReturnsAsync(false); Assert.IsType<NotFoundResult>(await new CustomerProfilesController(s.Object).Delete(1)); }
}
