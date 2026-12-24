using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class CustomerProfileService : ICustomerProfileService
{
    private readonly ICustomerProfileRepository _repository;
    private readonly IFileService _files;
    private readonly IMapper _mapper;

    public CustomerProfileService(ICustomerProfileRepository repository, IFileService files, IMapper mapper)
    {
        _repository = repository;
        _files = files;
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

    // ---------- לוגו ----------

    public async Task<CustomerProfileWithLogoDto?> GetWithLogoByIdAsync(int id)
    {
        var profile = await _repository.GetByIdAsync(id);
        return profile == null ? null : _mapper.Map<CustomerProfileWithLogoDto>(profile);
    }

    public async Task<CustomerProfileWithLogoDto?> GetWithLogoByUserIdAsync(int userId)
    {
        var profile = await _repository.GetByUserIdAsync(userId);
        return profile == null ? null : _mapper.Map<CustomerProfileWithLogoDto>(profile);
    }

    // יצירת פרופיל עם לוגו. התמונה נבדקת לפני כל כתיבה
    public async Task<CustomerProfileWithLogoDto> AddWithLogoAsync(CustomerProfilePostDto dto, ImageUpload logo)
    {
        var validated = await ImageValidator.ValidateAsync(logo);
        await using var content = validated.Content;

        var created = await AddAsync(dto);   // כולל בדיקת פרופיל כפול
        var profile = (await _repository.GetByIdAsync(created.CustomerId))!;
        await ApplyLogoAsync(profile, validated, logo.FileName);

        return (await GetWithLogoByIdAsync(created.CustomerId))!;
    }

    // החלפת לוגו. null = הלקוח לא נמצא
    public async Task<CustomerProfileWithLogoDto?> SetLogoAsync(int customerId, ImageUpload logo)
    {
        var validated = await ImageValidator.ValidateAsync(logo);
        await using var content = validated.Content;

        var profile = await _repository.GetByIdAsync(customerId);
        if (profile == null) return null;

        await ApplyLogoAsync(profile, validated, logo.FileName);
        return await GetWithLogoByIdAsync(customerId);
    }

    // שומר את הלוגו החדש, מעדכן את הפרופיל, ומוחק את הלוגו הישן מהאחסון
    private async Task ApplyLogoAsync(CustomerProfile profile, ValidatedImage image, string originalFileName)
    {
        var oldLogoId = profile.LogoFileId;

        var file = await _files.UploadUnattachedAsync(new FilePostDto
        {
            UploadedBy = profile.UserId,
            FileName = Path.GetFileName(originalFileName),
            MimeType = image.MimeType,
            Size = image.Content.Length
        }, image.Content);

        try
        {
            await _repository.SetLogoAsync(profile.CustomerId, file.FileId);
        }
        catch
        {
            await _files.DeleteAsync(file.FileId);
            throw;
        }

        if (oldLogoId != null)
            await _files.DeleteAsync(oldLogoId.Value);
    }
}