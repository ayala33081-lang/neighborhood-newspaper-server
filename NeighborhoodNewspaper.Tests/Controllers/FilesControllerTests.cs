using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.Api.Models;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class FilesControllerTests
{
    [Fact] public async Task GetById_WhenMissing_ReturnsNotFound(){var s=new Mock<IFileService>();s.Setup(a=>a.GetByIdAsync(1)).ReturnsAsync((FileDto?)null);Assert.IsType<NotFoundResult>((await new FilesController(s.Object).GetById(1)).Result);}
    [Fact] public async Task Upload_WhenEmpty_ReturnsBadRequest(){var s=new Mock<IFileService>();var form=new FormFile(new MemoryStream(),0,0,"file","x.txt");var r=await new FilesController(s.Object).Upload(new FileUploadRequest{File=form});Assert.IsType<BadRequestObjectResult>(r.Result);s.Verify(a=>a.UploadAsync(It.IsAny<FilePostDto>(),It.IsAny<Stream>()),Times.Never);}
    [Fact] public async Task Upload_WhenValid_BuildsDtoAndReturnsCreated(){var s=new Mock<IFileService>();var dto=new FileDto{FileId=7};s.Setup(a=>a.UploadAsync(It.IsAny<FilePostDto>(),It.IsAny<Stream>())).ReturnsAsync(dto);using var stream=new MemoryStream(new byte[]{1,2});var form=new FormFile(stream,0,2,"file","x.txt"){Headers=new HeaderDictionary(),ContentType="text/plain"};var r=Assert.IsType<CreatedAtActionResult>((await new FilesController(s.Object).Upload(new FileUploadRequest{File=form,UploadedBy=3,AdId=4})).Result);Assert.Equal(nameof(FilesController.GetById),r.ActionName);Assert.Equal(7,r.RouteValues!["id"]);s.Verify(a=>a.UploadAsync(It.Is<FilePostDto>(x=>x.UploadedBy==3&&x.AdId==4&&x.FileName=="x.txt"&&x.MimeType=="text/plain"&&x.Size==2),It.IsAny<Stream>()),Times.Once);}
    [Fact] public async Task Download_WhenMissing_ReturnsNotFound(){var s=new Mock<IFileService>();s.Setup(a=>a.DownloadAsync(1)).ReturnsAsync((FileContent?)null);Assert.IsType<NotFoundResult>(await new FilesController(s.Object).Download(1));}
    [Fact] public async Task Download_WhenFound_ReturnsFileStream(){var s=new Mock<IFileService>();var content=new FileContent(new MemoryStream(new byte[]{1}),"x.txt","text/plain");s.Setup(a=>a.DownloadAsync(1)).ReturnsAsync(content);Assert.IsType<FileStreamResult>(await new FilesController(s.Object).Download(1));}
    [Fact] public async Task Put_WhenTrue_ReturnsNoContent(){var s=new Mock<IFileService>();s.Setup(a=>a.UpdateAsync(1,It.IsAny<FileUpdateDto>())).ReturnsAsync(true);Assert.IsType<NoContentResult>(await new FilesController(s.Object).Put(1,new()));}
    [Fact] public async Task Delete_WhenFalse_ReturnsNotFound(){var s=new Mock<IFileService>();s.Setup(a=>a.DeleteAsync(1)).ReturnsAsync(false);Assert.IsType<NotFoundResult>(await new FilesController(s.Object).Delete(1));}
}
