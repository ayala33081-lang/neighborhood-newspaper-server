using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.Api.Filters;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using NeighborhoodNewspaper.Api.Extensions;
using NeighborhoodNewspaper.Api.Models;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[TypeFilter(typeof(BusinessRuleExceptionFilter))]
public class AdsController : ControllerBase
{
    private readonly IAdService _service;

    public AdsController(IAdService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AdDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdDto>> GetById(int id)
    {
        var ad = await _service.GetByIdAsync(id);
        return ad == null ? NotFound() : Ok(ad);
    }

    // המודעות של לקוח, עם סינון אופציונלי לפי סטטוס: ?status=Submitted
    [HttpGet("by-customer/{customerId:int}")]
    public async Task<ActionResult<List<AdDto>>> GetByCustomer(int customerId, [FromQuery] string? status)
    {
        var ads = string.IsNullOrWhiteSpace(status)
            ? await _service.GetByCustomerIdAsync(customerId)
            : await _service.GetByCustomerAndStatusAsync(customerId, status);
        return Ok(ads);
    }

    [HttpGet("by-status/{status}")]
    public async Task<ActionResult<List<AdDto>>> GetByStatus(string status)
        => Ok(await _service.GetByStatusAsync(status));

    // חישוב מחיר לפני שליחה (לא שומר כלום). Price ריק = אין תעריף תקף
    [HttpGet("price")]
    public async Task<ActionResult<AdPriceResultDto>> GetPrice([FromQuery] AdPriceRequestDto dto)
    {
        var result = await _service.CalculatePriceAsync(dto);
        return result == null ? NotFound() : Ok(result);
    }

    // הגשת מודעה
    [HttpPost]
    public async Task<ActionResult<AdDto>> Post(AdPostDto dto)
    {
        var created = await _service.SubmitAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.AdId }, created);
    }

    // הגשה מחדש של מודעה קודמת
    [HttpPost("{id:int}/resubmit")]
    public async Task<ActionResult<AdDto>> Resubmit(int id)
    {
        var created = await _service.ResubmitAsync(id);
        return created == null
            ? NotFound()
            : CreatedAtAction(nameof(GetById), new { id = created.AdId }, created);
    }

    // הגשת מודעה עם תמונה (טופס multipart). הבדיקות עצמן ב-Service
    [HttpPost("with-image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]   // תמונה עד 5MB + שדות הטופס
    public async Task<ActionResult<AdWithImageDto>> PostWithImage([FromForm] AdWithImageUploadRequest request)
    {
        if (request.Image.Length == 0)
            return BadRequest("הקובץ ריק.");

        var dto = new AdPostDto
        {
            CustomerId = request.CustomerId,
            SizeId = request.SizeId,
            PreferredPlacementId = request.PreferredPlacementId,
            Text = request.Text
        };

        await using var stream = request.Image.OpenReadStream();
        var created = await _service.SubmitWithImageAsync(dto, new ImageUpload(stream, request.Image.FileName));

        created.ImageUrl = this.FileDownloadUrl(created.ImageFileId);
        return CreatedAtAction(nameof(GetWithImage), new { id = created.AdId }, created);
    }

    // החזרת המודעה עם כתובת התמונה. התמונה עצמה נטענת מ-GET api/Files/{id}/download
    [HttpGet("{id:int}/with-image")]
    public async Task<ActionResult<AdWithImageDto>> GetWithImage(int id)
    {
        var ad = await _service.GetWithImageByIdAsync(id);
        if (ad == null) return NotFound();

        ad.ImageUrl = this.FileDownloadUrl(ad.ImageFileId);
        return Ok(ad);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, AdUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    // changedBy זמני: אחרי שיהיה אימות Google הוא ייקח מהטוקן
    [HttpPut("{id:int}/approve")]
    public async Task<ActionResult<AdDto>> Approve(int id, [FromQuery] int changedBy)
    {
        var ad = await _service.ApproveAsync(id, changedBy);
        return ad == null ? NotFound() : Ok(ad);
    }

    [HttpPut("{id:int}/reject")]
    public async Task<ActionResult<AdDto>> Reject(int id, AdRejectDto dto, [FromQuery] int changedBy)
    {
        var ad = await _service.RejectAsync(id, dto, changedBy);
        return ad == null ? NotFound() : Ok(ad);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}