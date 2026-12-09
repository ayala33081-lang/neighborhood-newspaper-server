using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<CustomerProfile> CustomerProfiles { get; set; }
        public DbSet<Ad> Ads { get; set; }
        public DbSet<AdStatusHistory> AdStatusHistories { get; set; }
        public DbSet<FileRecord> Files { get; set; }
        public DbSet<AdSize> AdSizes { get; set; }
        public DbSet<Placement> Placements { get; set; }
        public DbSet<PriceRate> PriceRates { get; set; }
        public DbSet<Notification> Notifications { get; set; }
    }
}
