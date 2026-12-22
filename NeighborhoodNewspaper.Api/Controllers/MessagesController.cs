using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.Api.Filters;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using NeighborhoodNewspaper.Api.Extensions;
using NeighborhoodNewspaper.Api.Models;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[TypeFilter(typeof(BusinessRuleExceptionFilter))]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _service;

    public MessagesController(IMessageService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<MessageDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MessageDto>> GetById(int id)
    {
        var message = await _service.GetByIdAsync(id);
        if (message == null) return NotFound();

        SetFileUrls(message);
        return Ok(message);
    }

    [HttpGet("by-thread/{threadId:int}")]
    public async Task<ActionResult<List<MessageDto>>> GetByThread(int threadId)
    {
        var messages = await _service.GetByThreadIdAsync(threadId);
        messages.ForEach(SetFileUrls);
        return Ok(messages);
    }
    // שליחת הודעה. 404 אם השרשור לא קיים
    [HttpPost]
    public async Task<ActionResult<MessageDto>> Post(MessagePostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return created == null
            ? NotFound()
            : CreatedAtAction(nameof(GetById), new { id = created.MessageId }, created);
    }

    // שליחת הודעה עם תמונה מצורפת. 404 אם השרשור לא קיים
    [HttpPost("with-image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<MessageDto>> PostWithImage([FromForm] MessageWithImageRequest request)
    {
        if (request.Image.Length == 0)
            return BadRequest("הקובץ ריק.");

        var dto = new MessagePostDto
        {
            ThreadId = request.ThreadId,
            SenderId = request.SenderId,
            Body = request.Body ?? string.Empty
        };

        await using var stream = request.Image.OpenReadStream();
        var created = await _service.AddWithImageAsync(dto, new ImageUpload(stream, request.Image.FileName));
        if (created == null) return NotFound();

        SetFileUrls(created);
        return CreatedAtAction(nameof(GetById), new { id = created.MessageId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, MessageUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();

    // ---------- קריאה וספירה ----------

    [HttpPut("{id:int}/read")]
    public async Task<ActionResult<MessageDto>> MarkAsRead(int id)
    {
        var message = await _service.MarkAsReadAsync(id);
        return message == null ? NotFound() : Ok(message);
    }

    // סימון כל ההודעות בשרשור (שלא נשלחו על ידי הקורא) כנקראו
    [HttpPut("by-thread/{threadId:int}/read")]
    public async Task<ActionResult> MarkThreadAsRead(int threadId, [FromQuery] int readerUserId)
    {
        var count = await _service.MarkThreadAsReadAsync(threadId, readerUserId);
        return Ok(new { markedCount = count });
    }

    [HttpGet("by-thread/{threadId:int}/unread-count")]
    public async Task<ActionResult<int>> CountUnreadByThread(int threadId, [FromQuery] int userId)
        => Ok(await _service.CountUnreadByThreadAsync(threadId, userId));

    [HttpGet("unread-count/by-customer/{customerId:int}")]
    public async Task<ActionResult<int>> CountUnreadForCustomer(int customerId, [FromQuery] int userId)
        => Ok(await _service.CountUnreadForCustomerAsync(customerId, userId));

    private void SetFileUrls(MessageDto message)
    {
        foreach (var file in message.Files)
            file.DownloadUrl = this.FileDownloadUrl(file.FileId);
    }

}