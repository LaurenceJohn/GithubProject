using GithubAPI.Data;
using GithubAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GithubAPI.DbRepositories
{
    public class GithubRepoRepository : IGithubRepoRepository
    {
        private readonly AppDbContext _context;

        public GithubRepoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Repository>> GetAllAsync()
        {
            return await _context.Repositories
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<Repository?> GetByGitHubIdAsync(long githubId)
        {
            return await _context.Repositories
                .FirstOrDefaultAsync(x => x.GitHubId == githubId);
        }

        public async Task AddAsync(Repository repository)
        {
            await _context.Repositories.AddAsync(repository);
        }

        public Task UpdateAsync(Repository repository)
        {
            _context.Repositories.Update(repository);

            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
