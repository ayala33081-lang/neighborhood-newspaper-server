using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillingLinesController : ControllerBase
{
    private readonly IBillingLineService _service;

    public BillingLinesController(IBillingLineService service)
    {
        _service = service;
    }

    [HttpGet("by-document/{billingDocumentId}")]
    public async Task<ActionResult<List<BillingLineDto>>> GetByDocument(int billingDocumentId)
        => Ok(await _service.GetByDocumentAsync(billingDocumentId));

    [HttpGet("{id}")]
    public async Task<ActionResult<BillingLineDto>> GetById(int id)
    {
        var line = await _service.GetByIdAsync(id);
        return line == null ? NotFound() : Ok(line);
    }

    [HttpPost]
    public async Task<ActionResult<BillingLineDto>> Post(BillingLinePostDto dto)
    {
        var created = await _service.AddAsync(dto);
        if (created == null) return BadRequest("מסמך החיוב לא נמצא");
        return CreatedAtAction(nameof(GetById), new { id = created.BillingLineId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, BillingLineUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}