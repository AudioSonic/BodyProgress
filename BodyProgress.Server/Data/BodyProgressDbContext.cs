using Microsoft.EntityFrameworkCore;

namespace BodyProgress.Server.Data
{
    public class BodyProgressDbContext : DbContext
    {
        public BodyProgressDbContext(DbContextOptions<BodyProgressDbContext> options) : base(options)
        {
            
        }

        public DbSet<DailyTask> DailyTasks { get; set; }
        public DbSet<Measurement> Measurements { get; set; }
        public DbSet<Milestone> Milestones { get; set; }
        public DbSet<ProgressPhoto> Photos { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
    }
}
