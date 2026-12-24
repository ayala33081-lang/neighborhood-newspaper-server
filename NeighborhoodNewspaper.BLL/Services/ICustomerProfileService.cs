using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface ICustomerProfileService
{
    Task<List<CustomerProfileDto>> GetAllAsync();
    Task<CustomerProfileDto?> GetByIdAsync(int id);
    Task<CustomerProfileDto?> GetByUserIdAsync(int userId);
    Task<CustomerProfileDto> AddAsync(CustomerProfilePostDto dto);
    Task<bool> UpdateAsync(int id, CustomerProfileUpdateDto dto);
    Task<CustomerProfileDto?> SetRegularAsync(int id, bool isRegular);
    Task<bool> DeleteAsync(int id);

    // לוגו
    Task<CustomerProfileWithLogoDto?> GetWithLogoByIdAsync(int id);
    Task<CustomerProfileWithLogoDto?> GetWithLogoByUserIdAsync(int userId);
    Task<CustomerProfileWithLogoDto> AddWithLogoAsync(CustomerProfilePostDto dto, ImageUpload logo);
    Task<CustomerProfileWithLogoDto?> SetLogoAsync(int customerId, ImageUpload logo);
}