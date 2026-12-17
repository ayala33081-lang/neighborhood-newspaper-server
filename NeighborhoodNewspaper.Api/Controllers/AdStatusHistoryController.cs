using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.Api.Filters;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[TypeFilter(typeof(BusinessRuleExceptionFilter))]
public class AdStatusHistoryController : ControllerBase
{
    private readonly IAdStatusHistoryService _service;

    public AdStatusHistoryController(IAdStatusHistoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AdStatusHistoryDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdStatusHistoryDto>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpGet("by-ad/{adId:int}")]
    public async Task<ActionResult<List<AdStatusHistoryDto>>> GetByAd(int adId)
        => Ok(await _service.GetByAdIdAsync(adId));

    [HttpPost]
    public async Task<ActionResult<AdStatusHistoryDto>> Post(AdStatusHistoryPostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return created == null
            ? NotFound()
            : CreatedAtAction(nameof(GetById), new { id = created.AdStatusHistoryId }, created);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}