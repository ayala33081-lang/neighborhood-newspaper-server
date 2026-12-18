using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class CustomerProfileService : ICustomerProfileService
{
    private readonly ICustomerProfileRepository _repository;
    private readonly IMapper _mapper;

    public CustomerProfileService(ICustomerProfileRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<CustomerProfileDto>> GetAllAsync()
    {
        var profiles = await _repository.GetAllAsync();
        return _mapper.Map<List<CustomerProfileDto>>(profiles);
    }

    public async Task<CustomerProfileDto?> GetByIdAsync(int id)
    {
        var profile = await _repository.GetByIdAsync(id);
        return profile == null ? null : _mapper.Map<CustomerProfileDto>(profile);
    }

    public async Task<CustomerProfileDto?> GetByUserIdAsync(int userId)
    {
        var profile = await _repository.GetByUserIdAsync(userId);
        return profile == null ? null : _mapper.Map<CustomerProfileDto>(profile);
    }

    public async Task<CustomerProfileDto> AddAsync(CustomerProfilePostDto dto)
    {
        if (await _repository.GetByUserIdAsync(dto.UserId) != null)
            throw new BusinessRuleException("ללקוח הזה כבר יש פרופיל.");

        var profile = _mapper.Map<CustomerProfile>(dto);   // IsRegular = false כברירת מחדל
        var created = await _repository.AddAsync(profile);
        return _mapper.Map<CustomerProfileDto>(created);
    }

    // IsRegular לא משתנה כאן (יש לזה פעולה נפרדת)
    public async Task<bool> UpdateAsync(int id, CustomerProfileUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;

        _mapper.Map(dto, existing);
        var updated = await _repository.UpdateAsync(existing);
        return updated != null;
    }

    public async Task<CustomerProfileDto?> SetRegularAsync(int id, bool isRegular)
    {
        var profile = await _repository.SetRegularAsync(id, isRegular);
        return profile == null ? null : _mapper.Map<CustomerProfileDto>(profile);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);
}