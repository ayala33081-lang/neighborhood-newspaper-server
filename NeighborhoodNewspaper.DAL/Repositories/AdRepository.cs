using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public class AdRepository : IAdRepository
    {
        private readonly MyDbContext _context;

        private const string ReadyTrack = "Ready";
        private const string SubmittedStatus = "Submitted";

        public AdRepository(MyDbContext context)
        {
            _context = context;
        }

        // שאילתת בסיס לרשימות: רק מה שצריך להצגה (גודל, מיקום, לקוח)
        private IQueryable<Ad> ListQuery()
        {
            return _context.Ads
                .Include(a => a.Customer)
                .Include(a => a.Size)
                .Include(a => a.PreferredPlacement);
        }

        public async Task<List<Ad>> GetAllAsync()
        {
            return await ListQuery()
                .AsNoTracking()
                .ToListAsync();
        }

        // מודעה בודדת: כולל היסטוריה, קבצים ושרשורים
        public async Task<Ad?> GetByIdAsync(int id)
        {
            return await ListQuery()
                .Include(a => a.StatusHistory)
                .Include(a => a.Files)
                .Include(a => a.Threads)
                .AsSplitQuery()
                .FirstOrDefaultAsync(a => a.AdId == id);
        }

        public async Task<Ad> AddAsync(Ad ad)
        {
            await _context.Ads.AddAsync(ad);
            await _context.SaveChangesAsync();
            return ad;
        }

        public async Task<Ad?> UpdateAsync(Ad ad)
        {
            var existing = await _context.Ads.FindAsync(ad.AdId);
            if (existing == null)
                return null;

            existing.SizeId = ad.SizeId;
            existing.PreferredPlacementId = ad.PreferredPlacementId;
            existing.Text = ad.Text;
            existing.Track = ad.Track;
            existing.Status = ad.Status;
            existing.ActualPrice = ad.ActualPrice;
            existing.IsFiller = ad.IsFiller;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ad = await _context.Ads.FindAsync(id);
            if (ad == null)
                return false;

            _context.Ads.Remove(ad);
            await _context.SaveChangesAsync();
            return true;
        }

        // ---------- פונקציות כלליות ----------

        public async Task<List<Ad>> GetByCustomerIdAsync(int customerId)
        {
            return await ListQuery()
                .AsNoTracking()
                .Where(a => a.CustomerId == customerId)
                .OrderByDescending(a => a.AdId)
                .ToListAsync();
        }

        public async Task<List<Ad>> GetByStatusAsync(string status)
        {
            return await ListQuery()
                .AsNoTracking()
                .Where(a => a.Status == status)
                .ToListAsync();
        }

        public async Task<List<Ad>> GetByCustomerAndStatusAsync(int customerId, string status)
        {
            return await ListQuery()
                .AsNoTracking()
                .Where(a => a.CustomerId == customerId && a.Status == status)
                .ToListAsync();
        }

        // הגשת מודעה (בשלב שני רק מסלול "מוכנה")
        public async Task<Ad> SubmitAsync(Ad ad)
        {
            ad.Track = ReadyTrack;
            ad.Status = SubmittedStatus;
            ad.IsFiller = false;

            await _context.Ads.AddAsync(ad);
            await _context.SaveChangesAsync();
            return ad;
        }

        // הגשה מחדש: מודעה חדשה שמצביעה על הקודמת ב-SourceAdId
        public async Task<Ad?> ResubmitAsync(int sourceAdId)
        {
            var source = await _context.Ads
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AdId == sourceAdId);
            if (source == null)
                return null;

            var newAd = new Ad
            {
                CustomerId = source.CustomerId,
                SizeId = source.SizeId,
                PreferredPlacementId = source.PreferredPlacementId,
                SourceAdId = source.AdId,
                Track = ReadyTrack,
                Text = source.Text,
                Status = SubmittedStatus,
                ActualPrice = 0,      // המחיר יחושב מחדש ב-Service
                IsFiller = false
            };

            await _context.Ads.AddAsync(newAd);
            await _context.SaveChangesAsync();
            return newAd;
        }

        public async Task<Ad?> UpdateStatusAsync(int adId, string newStatus)
        {
            var ad = await _context.Ads.FindAsync(adId);
            if (ad == null)
                return null;

            ad.Status = newStatus;
            await _context.SaveChangesAsync();
            return ad;
        }

        public async Task<Ad?> SetActualPriceAsync(int adId, decimal price)
        {
            var ad = await _context.Ads.FindAsync(adId);
            if (ad == null)
                return null;

            ad.ActualPrice = price;
            await _context.SaveChangesAsync();
            return ad;
        }
    }
}
