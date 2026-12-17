using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.Api.Filters;
using NeighborhoodNewspaper.Api.Models;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[TypeFilter(typeof(BusinessRuleExceptionFilter))]
public class FilesController : ControllerBase
{
    private readonly IFileService _service;

    public FilesController(IFileService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<FileDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FileDto>> GetById(int id)
    {
        var file = await _service.GetByIdAsync(id);
        return file == null ? NotFound() : Ok(file);
    }

    [HttpGet("by-ad/{adId:int}")]
    public async Task<ActionResult<List<FileDto>>> GetByAd(int adId)
        => Ok(await _service.GetByAdIdAsync(adId));

    [HttpGet("by-message/{messageId:int}")]
    public async Task<ActionResult<List<FileDto>>> GetByMessage(int messageId)
        => Ok(await _service.GetByMessageIdAsync(messageId));

    // הורדת הקובץ עצמו
    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id)
    {
        var content = await _service.DownloadAsync(id);
        return content == null
            ? NotFound()
            : File(content.Stream, content.MimeType, content.FileName);
    }

    // העלאת קובץ למודעה או להודעה
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<FileDto>> Upload([FromForm] FileUploadRequest request)
    {
        if (request.File.Length == 0)
            return BadRequest("הקובץ ריק.");

        var dto = new FilePostDto
        {
            UploadedBy = request.UploadedBy,
            AdId = request.AdId,
            MessageId = request.MessageId,
            FileName = request.File.FileName,
            MimeType = string.IsNullOrWhiteSpace(request.File.ContentType)
                ? "application/octet-stream"
                : request.File.ContentType,
            Size = request.File.Length
        };

        await using var stream = request.File.OpenReadStream();
        var created = await _service.UploadAsync(dto, stream);
        return CreatedAtAction(nameof(GetById), new { id = created.FileId }, created);
    }

    // שינוי שם הקובץ בלבד
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, FileUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}