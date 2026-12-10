using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssuesController : ControllerBase
{
    private readonly IIssueService _service;

    public IssuesController(IIssueService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<IssueDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("current")]
    public async Task<ActionResult<IssueDto>> GetCurrent()
    {
        var issue = await _service.GetCurrentAsync();
        return issue == null ? NotFound() : Ok(issue);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IssueDto>> GetById(int id)
    {
        var issue = await _service.GetByIdAsync(id);
        return issue == null ? NotFound() : Ok(issue);
    }

    [HttpGet("{id}/page-count-valid")]
    public async Task<ActionResult<bool>> IsPageCountValid(int id)
    {
        var result = await _service.IsPageCountValidAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<IssueDto>> Post(IssuePostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.IssueId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, IssueUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    // מעבר סטטוס: פתוח, בעריכה, נעול, נשלח. רק קדימה.
    [HttpPut("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromQuery] string newStatus)
        => await _service.ChangeStatusAsync(id, newStatus)
            ? NoContent()
            : BadRequest("הגיליון לא נמצא, או שמעבר הסטטוס אינו מותר");

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}