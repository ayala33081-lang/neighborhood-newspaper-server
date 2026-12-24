using System.Text;
using AutoMapper;
using Moq;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Services;

public class CustomerProfileServiceLogoTests
{
    [Fact]
    public async Task SetLogoAsync_WithInvalidImage_ThrowsAndUploadsNothing()
    {
        var repository = new Mock<ICustomerProfileRepository>();
        var files = new Mock<IFileService>();
        var mapper = new Mock<IMapper>();
        var service = new CustomerProfileService(repository.Object, files.Object, mapper.Object);
        var notAnImage = new ImageUpload(new MemoryStream(Encoding.UTF8.GetBytes("text")), "logo.png");

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.SetLogoAsync(1, notAnImage));

        files.Verify(f => f.UploadUnattachedAsync(It.IsAny<FilePostDto>(), It.IsAny<Stream>()), Times.Never);
    }
}