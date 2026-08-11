namespace GithubAPI.Services
{
    public interface IGithubService
    {
        Task<int> SyncRepositoriesAsync();
    }
}
