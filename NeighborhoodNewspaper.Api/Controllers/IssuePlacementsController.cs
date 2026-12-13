using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssuePlacementsController : ControllerBase
{
    private readonly IIssuePlacementService _service;

    public IssuePlacementsController(IIssuePlacementService service)
    {
        _service = service;
    }

    [HttpGet("by-issue/{issueId}")]
    public async Task<ActionResult<List<IssuePlacementDto>>> GetByIssue(int issueId)
        => Ok(await _service.GetByIssueAsync(issueId));

    [HttpGet("{id}")]
    public async Task<ActionResult<IssuePlacementDto>> GetById(int id)
    {
        var placement = await _service.GetByIdAsync(id);
        return placement == null ? NotFound() : Ok(placement);
    }

    [HttpPost]
    public async Task<ActionResult<IssuePlacementDto>> Post(IssuePlacementPostDto dto)
    {
        var created = await _service.AddAsync(dto);
        if (created == null) return BadRequest("הגיליון לא קיים או שהוא נעול");
        return CreatedAtAction(nameof(GetById), new { id = created.IssuePlacementId }, created);
    }

    // שינוי ידני של המנהלת
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, IssuePlacementUpdateDto dto)
        => await _service.UpdateManuallyAsync(id, dto)
            ? NoContent()
            : BadRequest("השיבוץ לא נמצא או שהגיליון נעול");

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id)
            ? NoContent()
            : BadRequest("השיבוץ לא נמצא או שהגיליון נעול");
}