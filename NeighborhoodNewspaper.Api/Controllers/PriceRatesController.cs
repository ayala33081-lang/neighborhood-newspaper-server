using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PriceRatesController : ControllerBase
{
    private readonly IPriceRateService _service;

    public PriceRatesController(IPriceRateService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<PriceRateDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<PriceRateDto>> GetById(int id)
    {
        var rate = await _service.GetByIdAsync(id);
        return rate == null ? NotFound() : Ok(rate);
    }

    // מחשב מחיר לפי גודל, מיקום, סוג לקוח ותאריך הוצאת הגיליון
    [HttpGet("calculate")]
    public async Task<ActionResult<decimal>> Calculate(
        int sizeId, int placementId, string customerType, DateTime issueDate)
    {
        var price = await _service.CalculatePriceAsync(sizeId, placementId, customerType, issueDate);
        return price == null ? NotFound("לא נמצא תעריף מתאים") : Ok(price);
    }

    [HttpPost]
    public async Task<ActionResult<PriceRateDto>> Post(PriceRatePostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.PriceRateId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, PriceRateUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}