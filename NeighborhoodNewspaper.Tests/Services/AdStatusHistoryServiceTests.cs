using AutoMapper;
using Moq;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Services;

public class AdStatusHistoryServiceTests
{
    [Fact]
    public async Task AddAsync_WhenAdMissing_ReturnsNullWithoutLogging()
    {
        var ads = new Mock<IAdRepository>();
        ads.Setup(a => a.GetByIdAsync(7)).ReturnsAsync((Ad?)null);
        var history = new Mock<IAdStatusHistoryRepository>();
        var service = new AdStatusHistoryService(history.Object, ads.Object, new Mock<IMapper>().Object);

        Assert.Null(await service.AddAsync(new AdStatusHistoryPostDto { AdId = 7 }));
        history.Verify(h => h.LogChangeAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
    }
}
