using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public interface IAdRepository
    {
        // CRUD
        Task<List<Ad>> GetAllAsync();
        Task<Ad?> GetByIdAsync(int id);
        Task<Ad> AddAsync(Ad ad);
        Task<Ad?> UpdateAsync(Ad ad);
        Task<bool> DeleteAsync(int id);

        // פונקציות כלליות
        Task<List<Ad>> GetByCustomerIdAsync(int customerId);
        Task<List<Ad>> GetByStatusAsync(string status);
        Task<List<Ad>> GetByCustomerAndStatusAsync(int customerId, string status);

        Task<Ad> SubmitAsync(Ad ad);
        Task<Ad?> ResubmitAsync(int sourceAdId);
        Task<Ad?> UpdateStatusAsync(int adId, string newStatus);
        Task<Ad?> SetActualPriceAsync(int adId, decimal price);
    }
}
