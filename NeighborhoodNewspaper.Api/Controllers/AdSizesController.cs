using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdSizesController : ControllerBase
{
    private readonly IAdSizeService _service;

    public AdSizesController(IAdSizeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AdSizeDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<AdSizeDto>> GetById(int id)
    {
        var size = await _service.GetByIdAsync(id);
        return size == null ? NotFound() : Ok(size);
    }

    [HttpPost]
    public async Task<ActionResult<AdSizeDto>> Post(AdSizePostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.SizeId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, AdSizeUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}