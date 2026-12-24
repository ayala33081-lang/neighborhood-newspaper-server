using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public class CustomerProfileRepository : ICustomerProfileRepository
    {
        private readonly MyDbContext _context;

        public CustomerProfileRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerProfile>> GetAllAsync()
        {
            return await _context.CustomerProfiles
                .Include(c => c.User)
                .AsNoTracking()
                .ToListAsync();
        }

        // לקוח בודד: כולל המשתמש והמודעות שלו
        public async Task<CustomerProfile?> GetByIdAsync(int id)
        {
            return await _context.CustomerProfiles
                .Include(c => c.User)
                .Include(c => c.Ads)
                .AsSplitQuery()
                .FirstOrDefaultAsync(c => c.CustomerId == id);
        }

        public async Task<CustomerProfile> AddAsync(CustomerProfile profile)
        {
            await _context.CustomerProfiles.AddAsync(profile);
            await _context.SaveChangesAsync();
            return profile;
        }

        public async Task<CustomerProfile?> UpdateAsync(CustomerProfile profile)
        {
            var existing = await _context.CustomerProfiles.FindAsync(profile.CustomerId);
            if (existing == null)
                return null;

            existing.BusinessName = profile.BusinessName;
            existing.IsRegular = profile.IsRegular;
            // UserId לא משתנה. .

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var profile = await _context.CustomerProfiles.FindAsync(id);
            if (profile == null)
                return false;

            _context.CustomerProfiles.Remove(profile);
            await _context.SaveChangesAsync();
            return true;
        }

        // ---------- פונקציות כלליות ----------

        public async Task<CustomerProfile?> GetByUserIdAsync(int userId)
        {
            return await _context.CustomerProfiles
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        // סימון / הסרת סימון "לקוח קבוע"
        public async Task<CustomerProfile?> SetRegularAsync(int customerId, bool isRegular)
        {
            var profile = await _context.CustomerProfiles.FindAsync(customerId);
            if (profile == null)
                return null;

            profile.IsRegular = isRegular;
            await _context.SaveChangesAsync();
            return profile;
        }

        // קביעת הלוגו של הלקוח (המפתח של הקובץ בטבלת Files)
        public async Task<CustomerProfile?> SetLogoAsync(int customerId, int? logoFileId)
        {
            var profile = await _context.CustomerProfiles.FindAsync(customerId);
            if (profile == null)
                return null;

            profile.LogoFileId = logoFileId;
            await _context.SaveChangesAsync();
            return profile;
        }
    }
}
