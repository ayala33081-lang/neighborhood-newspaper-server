using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using NeighborhoodNewspaper.Api.Filters;
using NeighborhoodNewspaper.Api.Extensions;
using NeighborhoodNewspaper.Api.Models;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[TypeFilter(typeof(BusinessRuleExceptionFilter))]
public class CustomerProfilesController : ControllerBase
{
    private readonly ICustomerProfileService _service;

    public CustomerProfilesController(ICustomerProfileService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<CustomerProfileDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerProfileDto>> GetById(int id)
    {
        var profile = await _service.GetByIdAsync(id);
        return profile == null ? NotFound() : Ok(profile);
    }

    [HttpGet("by-user/{userId}")]
    public async Task<ActionResult<CustomerProfileDto>> GetByUserId(int userId)
    {
        var profile = await _service.GetByUserIdAsync(userId);
        return profile == null ? NotFound() : Ok(profile);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerProfileDto>> Post(CustomerProfilePostDto dto)
    {
        var created = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.CustomerId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, CustomerProfileUpdateDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    // סימון / הסרת סימון "לקוח קבוע"
    [HttpPut("{id}/regular")]
    public async Task<ActionResult<CustomerProfileDto>> SetRegular(int id, [FromQuery] bool isRegular)
    {
        var profile = await _service.SetRegularAsync(id, isRegular);
        return profile == null ? NotFound() : Ok(profile);
    }

    // יצירת פרופיל עם לוגו (טופס multipart)
    [HttpPost("with-logo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<CustomerProfileWithLogoDto>> PostWithLogo([FromForm] CustomerProfileWithLogoRequest request)
    {
        if (request.Logo.Length == 0)
            return BadRequest("הקובץ ריק.");

        var dto = new CustomerProfilePostDto { UserId = request.UserId, BusinessName = request.BusinessName };

        await using var stream = request.Logo.OpenReadStream();
        var created = await _service.AddWithLogoAsync(dto, new ImageUpload(stream, request.Logo.FileName));

        created.LogoUrl = this.FileDownloadUrl(created.LogoFileId);
        return CreatedAtAction(nameof(GetWithLogo), new { id = created.CustomerId }, created);
    }

    // החלפת הלוגו של לקוח קיים
    [HttpPut("{id:int}/logo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<CustomerProfileWithLogoDto>> PutLogo(int id, [FromForm] LogoUploadRequest request)
    {
        if (request.Logo.Length == 0)
            return BadRequest("הקובץ ריק.");

        await using var stream = request.Logo.OpenReadStream();
        var profile = await _service.SetLogoAsync(id, new ImageUpload(stream, request.Logo.FileName));
        if (profile == null) return NotFound();

        profile.LogoUrl = this.FileDownloadUrl(profile.LogoFileId);
        return Ok(profile);
    }

    [HttpGet("{id:int}/with-logo")]
    public async Task<ActionResult<CustomerProfileWithLogoDto>> GetWithLogo(int id)
    {
        var profile = await _service.GetWithLogoByIdAsync(id);
        if (profile == null) return NotFound();

        profile.LogoUrl = this.FileDownloadUrl(profile.LogoFileId);
        return Ok(profile);
    }

    // מסך "פרופיל עסק": הפרופיל של המשתמש המחובר, עם הלוגו
    [HttpGet("by-user/{userId:int}/with-logo")]
    public async Task<ActionResult<CustomerProfileWithLogoDto>> GetWithLogoByUser(int userId)
    {
        var profile = await _service.GetWithLogoByUserIdAsync(userId);
        if (profile == null) return NotFound();

        profile.LogoUrl = this.FileDownloadUrl(profile.LogoFileId);
        return Ok(profile);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}