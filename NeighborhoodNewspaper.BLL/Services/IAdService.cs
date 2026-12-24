using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IAdService
{
    Task<List<AdDto>> GetAllAsync();
    Task<AdDto?> GetByIdAsync(int id);
    Task<List<AdDto>> GetByCustomerIdAsync(int customerId);
    Task<List<AdDto>> GetByStatusAsync(string status);
    Task<List<AdDto>> GetByCustomerAndStatusAsync(int customerId, string status);

    Task<AdPriceResultDto?> CalculatePriceAsync(AdPriceRequestDto dto);
    Task<AdDto> SubmitAsync(AdPostDto dto);
    Task<AdDto?> ResubmitAsync(int sourceAdId);
    Task<bool> UpdateAsync(int id, AdUpdateDto dto);
    Task<AdDto?> ApproveAsync(int adId, int changedBy);
    Task<AdDto?> RejectAsync(int adId, AdRejectDto dto, int changedBy);
    Task<bool> DeleteAsync(int id);
    Task<AdWithImageDto> SubmitWithImageAsync(AdPostDto dto, ImageUpload image);
    Task<AdWithImageDto?> GetWithImageByIdAsync(int id);
}