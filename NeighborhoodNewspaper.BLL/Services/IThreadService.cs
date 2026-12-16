using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IThreadService
{
    Task<List<ThreadDto>> GetAllAsync();
    Task<ThreadDetailsDto?> GetByIdAsync(int id);
    Task<List<ThreadDto>> GetByCustomerIdAsync(int customerId);
    Task<ThreadDto?> GetByAdIdAsync(int adId);
    Task<ThreadDto?> GetGeneralByCustomerIdAsync(int customerId);
    Task<ThreadDto> AddAsync(ThreadPostDto dto);
    Task<bool> DeleteAsync(int id);
}