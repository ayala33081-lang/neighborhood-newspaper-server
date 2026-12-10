using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _service;

    public NotificationsController(INotificationService service)
    {
        _service = service;
    }

    [HttpGet("by-user/{userId}")]
    public async Task<ActionResult<List<NotificationDto>>> GetByUser(int userId)
        => Ok(await _service.GetByUserAsync(userId));

    [HttpGet("unread/{userId}")]
    public async Task<ActionResult<List<NotificationDto>>> GetUnread(int userId)
        => Ok(await _service.GetUnreadByUserAsync(userId));

    [HttpGet("unread-count/{userId}")]
    public async Task<ActionResult<int>> CountUnread(int userId)
        => Ok(await _service.CountUnreadAsync(userId));

    [HttpGet("{id}")]
    public async Task<ActionResult<NotificationDto>> GetById(int id)
    {
        var notification = await _service.GetByIdAsync(id);
        return notification == null ? NotFound() : Ok(notification);
    }

    [HttpPost]
    public async Task<ActionResult<NotificationDto>> Post(NotificationPostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.NotificationId }, created);
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
        => await _service.MarkAsReadAsync(id) ? NoContent() : NotFound();

    [HttpPut("{id}/email-sent")]
    public async Task<IActionResult> MarkEmailSent(int id)
        => await _service.MarkEmailSentAsync(id) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}