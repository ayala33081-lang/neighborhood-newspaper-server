using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlacementsController : ControllerBase
{
    private readonly IPlacementService _service;

    public PlacementsController(IPlacementService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<PlacementDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("special")]
    public async Task<ActionResult<List<PlacementDto>>> GetSpecial()
        => Ok(await _service.GetSpecialAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<PlacementDto>> GetById(int id)
    {
        var placement = await _service.GetByIdAsync(id);
        return placement == null ? NotFound() : Ok(placement);
    }

    [HttpPost]
    public async Task<ActionResult<PlacementDto>> Post(PlacementPostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.PlacementId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, PlacementUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}