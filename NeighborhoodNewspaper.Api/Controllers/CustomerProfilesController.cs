using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using NeighborhoodNewspaper.Api.Filters;

namespace NeighborhoodNewspaper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiController]
[Route("api/[controller]")]
[TypeFilter(typeof(BusinessRuleExceptionFilter))]
public class UsersController : ControllerBase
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

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}