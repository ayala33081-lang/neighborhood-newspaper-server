using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IAdStatusHistoryService
{
    Task<List<AdStatusHistoryDto>> GetAllAsync();
    Task<AdStatusHistoryDto?> GetByIdAsync(int id);
    Task<List<AdStatusHistoryDto>> GetByAdIdAsync(int adId);
    Task<AdStatusHistoryDto?> AddAsync(AdStatusHistoryPostDto dto);
    Task<bool> DeleteAsync(int id);
}