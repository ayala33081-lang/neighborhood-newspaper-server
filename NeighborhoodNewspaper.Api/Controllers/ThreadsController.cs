using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.Api.Filters;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[TypeFilter(typeof(BusinessRuleExceptionFilter))]
public class ThreadsController : ControllerBase
{
    private readonly IThreadService _service;

    public ThreadsController(IThreadService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ThreadDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    // שרשור כולל ההודעות שלו
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ThreadDetailsDto>> GetById(int id)
    {
        var thread = await _service.GetByIdAsync(id);
        return thread == null ? NotFound() : Ok(thread);
    }

    [HttpGet("by-customer/{customerId:int}")]
    public async Task<ActionResult<List<ThreadDto>>> GetByCustomer(int customerId)
        => Ok(await _service.GetByCustomerIdAsync(customerId));

    // שרשור המודעה (לקוח מול מנהלת)
    [HttpGet("by-ad/{adId:int}")]
    public async Task<ActionResult<ThreadDto>> GetByAd(int adId)
    {
        var thread = await _service.GetByAdIdAsync(adId);
        return thread == null ? NotFound() : Ok(thread);
    }

    // השיחה הכללית של לקוח
    [HttpGet("general/{customerId:int}")]
    public async Task<ActionResult<ThreadDto>> GetGeneral(int customerId)
    {
        var thread = await _service.GetGeneralByCustomerIdAsync(customerId);
        return thread == null ? NotFound() : Ok(thread);
    }

    // AdId ריק = שיחה כללית
    [HttpPost]
    public async Task<ActionResult<ThreadDto>> Post(ThreadPostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.ThreadId }, created);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}