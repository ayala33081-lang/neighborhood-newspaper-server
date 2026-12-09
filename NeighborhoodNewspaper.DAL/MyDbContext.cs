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
    }

}
