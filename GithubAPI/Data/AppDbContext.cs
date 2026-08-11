using GithubAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GithubAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<Repository> Repositories => Set<Repository>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Repository>()
                .HasIndex(x => x.GitHubId)
                .IsUnique();
        }
    }
}
