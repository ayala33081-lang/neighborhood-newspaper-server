using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class MessagesControllerTests
{
    [Fact] public async Task GetAll_ReturnsOk(){var x=new List<MessageDto>();var s=new Mock<IMessageService>();s.Setup(a=>a.GetAllAsync()).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new MessagesController(s.Object).GetAll()).Result).Value);}
    [Fact] public async Task GetById_WhenMissing_ReturnsNotFound(){var s=new Mock<IMessageService>();s.Setup(a=>a.GetByIdAsync(1)).ReturnsAsync((MessageDto?)null);Assert.IsType<NotFoundResult>((await new MessagesController(s.Object).GetById(1)).Result);}
    [Fact] public async Task GetByThread_ReturnsOk(){var x=new List<MessageDto>();var s=new Mock<IMessageService>();s.Setup(a=>a.GetByThreadIdAsync(2)).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new MessagesController(s.Object).GetByThread(2)).Result).Value);}
    [Fact] public async Task Post_WhenMissing_ReturnsNotFound(){var s=new Mock<IMessageService>();s.Setup(a=>a.AddAsync(It.IsAny<MessagePostDto>())).ReturnsAsync((MessageDto?)null);Assert.IsType<NotFoundResult>((await new MessagesController(s.Object).Post(new())).Result);}
    [Fact] public async Task Post_WhenCreated_ReturnsCreatedAtGetById(){var x=new MessageDto{MessageId=5};var s=new Mock<IMessageService>();s.Setup(a=>a.AddAsync(It.IsAny<MessagePostDto>())).ReturnsAsync(x);var r=Assert.IsType<CreatedAtActionResult>((await new MessagesController(s.Object).Post(new())).Result);Assert.Equal(nameof(MessagesController.GetById),r.ActionName);Assert.Equal(5,r.RouteValues!["id"]);}
    [Fact] public async Task Put_WhenFalse_ReturnsNotFound(){var s=new Mock<IMessageService>();s.Setup(a=>a.UpdateAsync(1,It.IsAny<MessageUpdateDto>())).ReturnsAsync(false);Assert.IsType<NotFoundResult>(await new MessagesController(s.Object).Put(1,new()));}
    [Fact] public async Task Delete_WhenTrue_ReturnsNoContent(){var s=new Mock<IMessageService>();s.Setup(a=>a.DeleteAsync(1)).ReturnsAsync(true);Assert.IsType<NoContentResult>(await new MessagesController(s.Object).Delete(1));}
    [Fact] public async Task MarkAsRead_WhenFound_ReturnsOk(){var x=new MessageDto{MessageId=1};var s=new Mock<IMessageService>();s.Setup(a=>a.MarkAsReadAsync(1)).ReturnsAsync(x);Assert.Same(x,Assert.IsType<OkObjectResult>((await new MessagesController(s.Object).MarkAsRead(1)).Result).Value);}
    [Fact] public async Task MarkThreadAsRead_ReturnsMarkedCount(){var s=new Mock<IMessageService>();s.Setup(a=>a.MarkThreadAsReadAsync(1,2)).ReturnsAsync(3);var r=Assert.IsType<OkObjectResult>(await new MessagesController(s.Object).MarkThreadAsRead(1,2));Assert.Equal(3,r.Value!.GetType().GetProperty("markedCount")!.GetValue(r.Value));}
    [Fact] public async Task CountUnreadByThread_ReturnsCount(){var s=new Mock<IMessageService>();s.Setup(a=>a.CountUnreadByThreadAsync(1,2)).ReturnsAsync(3);var r=Assert.IsType<OkObjectResult>((await new MessagesController(s.Object).CountUnreadByThread(1,2)).Result);Assert.Equal(3,r.Value);}
    [Fact] public async Task CountUnreadForCustomer_ReturnsCount(){var s=new Mock<IMessageService>();s.Setup(a=>a.CountUnreadForCustomerAsync(1,2)).ReturnsAsync(3);var r=Assert.IsType<OkObjectResult>((await new MessagesController(s.Object).CountUnreadForCustomer(1,2)).Result);Assert.Equal(3,r.Value);}
}
