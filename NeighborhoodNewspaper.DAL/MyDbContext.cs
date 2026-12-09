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
        public DbSet<DesignTask> DesignTasks { get; set; }
        public DbSet<DesignVersion> DesignVersions { get; set; }
        public DbSet<DesignReview> DesignReviews { get; set; }
        public DbSet<MessageThread> Threads { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Issue> Issues { get; set; }
        public DbSet<IssuePlacement> IssuePlacements { get; set; }
        public DbSet<BillingDocument> BillingDocuments { get; set; }
        public DbSet<BillingLine> BillingLines { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ביטול מחיקה מדורגת בכל ה-FK (מונע שגיאת "multiple cascade paths" ב-SQL Server)
            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
                fk.DeleteBehavior = DeleteBehavior.Restrict;

            // דיוק לשדות כסף
            modelBuilder.Entity<Ad>().Property(a => a.ActualPrice).HasPrecision(18, 2);
            modelBuilder.Entity<PriceRate>().Property(p => p.Price).HasPrecision(18, 2);
            modelBuilder.Entity<BillingDocument>().Property(b => b.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<BillingLine>().Property(b => b.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<AdSize>().Property(s => s.PageFraction).HasPrecision(18, 2);
        }
    }

}
