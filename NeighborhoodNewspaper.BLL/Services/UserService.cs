using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public UserService(IUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _repository.GetAllAsync();
        return _mapper.Map<List<UserDto>>(users);
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        return user == null ? null : _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto?> GetByGoogleIdAsync(string googleId)
    {
        var user = await _repository.GetByGoogleIdAsync(googleId);
        return user == null ? null : _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto?> GetByEmailAsync(string email)
    {
        var user = await _repository.GetByEmailAsync(email);
        return user == null ? null : _mapper.Map<UserDto>(user);
    }

    // משתמש חדש תמיד נוצר כלקוח (התפקיד נקבע ב-Repository)
    public async Task<UserDto> CreateCustomerAsync(UserPostDto dto)
    {
        var existing = await _repository.GetByGoogleIdAsync(dto.GoogleId)
                       ?? await _repository.GetByEmailAsync(dto.Email);
        if (existing != null)
            throw new BusinessRuleException("משתמש עם אותו חשבון Google או אימייל כבר קיים.");

        var user = _mapper.Map<User>(dto);
        var created = await _repository.CreateCustomerAsync(user);
        return _mapper.Map<UserDto>(created);
    }

    // ה-Role נשאר כמו שהיה: ה-DTO לא מכיל אותו
    public async Task<bool> UpdateAsync(int id, UserUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;

        _mapper.Map(dto, existing);
        var updated = await _repository.UpdateAsync(existing);
        return updated != null;
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);
}