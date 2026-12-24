using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public interface ICustomerProfileRepository
    {
        Task<List<CustomerProfile>> GetAllAsync();
        Task<CustomerProfile?> GetByIdAsync(int id);
        Task<CustomerProfile> AddAsync(CustomerProfile profile);
        Task<CustomerProfile?> UpdateAsync(CustomerProfile profile);
        Task<bool> DeleteAsync(int id);

        Task<CustomerProfile?> GetByUserIdAsync(int userId);
        Task<CustomerProfile?> SetRegularAsync(int customerId, bool isRegular);
        Task<CustomerProfile?> SetLogoAsync(int customerId, int? logoFileId);
    }
}
