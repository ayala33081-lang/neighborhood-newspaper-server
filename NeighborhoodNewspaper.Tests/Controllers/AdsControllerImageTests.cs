using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.Api.Models;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class AdsControllerImageTests
{
    [Fact]
    public async Task PostWithImage_WhenImageIsEmpty_ReturnsBadRequestAndDoesNotCallService()
    {
        var service = new Mock<IAdService>();
        var controller = new AdsController(service.Object);
        var emptyFile = new FormFile(new MemoryStream(), 0, 0, "Image", "ad.png");
        var request = new AdWithImageUploadRequest { CustomerId = 1, SizeId = 1, Text = "hello", Image = emptyFile };

        var result = await controller.PostWithImage(request);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        service.Verify(s => s.SubmitWithImageAsync(It.IsAny<AdPostDto>(), It.IsAny<ImageUpload>()), Times.Never);
    }

    [Fact]
    public async Task GetWithImage_WhenAdDoesNotExist_ReturnsNotFound()
    {
        var service = new Mock<IAdService>();
        service.Setup(s => s.GetWithImageByIdAsync(7)).ReturnsAsync((AdWithImageDto?)null);
        var controller = new AdsController(service.Object);

        var result = await controller.GetWithImage(7);

        Assert.IsType<NotFoundResult>(result.Result);
    }
}