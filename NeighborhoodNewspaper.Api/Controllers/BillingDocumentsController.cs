using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillingDocumentsController : ControllerBase
{
    private readonly IBillingDocumentService _service;

    public BillingDocumentsController(IBillingDocumentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<BillingDocumentDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("by-customer/{customerId}")]
    public async Task<ActionResult<List<BillingDocumentDto>>> GetByCustomer(int customerId)
        => Ok(await _service.GetByCustomerAsync(customerId));

    [HttpGet("by-issue/{issueId}")]
    public async Task<ActionResult<List<BillingDocumentDto>>> GetByIssue(int issueId)
        => Ok(await _service.GetByIssueAsync(issueId));

    [HttpGet("{id}")]
    public async Task<ActionResult<BillingDocumentDto>> GetById(int id)
    {
        var document = await _service.GetByIdAsync(id);
        return document == null ? NotFound() : Ok(document);
    }

    [HttpPost]
    public async Task<ActionResult<BillingDocumentDto>> Post(BillingDocumentPostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.BillingDocumentId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, BillingDocumentUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    // מחשב מחדש את הסכום מסכום שורות החיוב
    [HttpPost("{id}/recalculate")]
    public async Task<ActionResult<decimal>> Recalculate(int id)
    {
        var total = await _service.RecalculateTotalAsync(id);
        return total == null ? NotFound() : Ok(total);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}