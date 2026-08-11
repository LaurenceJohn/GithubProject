using GithubAPI.Models;

namespace GithubAPI.DbRepositories
{
    public interface IGithubRepoRepository
    {
        Task<List<Repository>> GetAllAsync();

        Task<Repository?> GetByGitHubIdAsync(long githubId);

        Task AddAsync(Repository repository);

        Task UpdateAsync(Repository repository);

        Task SaveChangesAsync();
    }
}
