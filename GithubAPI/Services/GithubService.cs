using GithubAPI.DbRepositories;
using GithubAPI.Models;
using GithubAPI.Models.DTO;
using System.Net.Http.Headers;

namespace GithubAPI.Services
{
    public class GithubService : IGithubService
    {
        private readonly HttpClient _httpClient;
        private readonly IGithubRepoRepository _repository;
        private readonly IConfiguration _configuration;

        public GithubService(HttpClient httpClient, IGithubRepoRepository repository, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _repository = repository;
            _configuration = configuration;
        }

        public async Task<int> SyncRepositoriesAsync()
        {
            var username = _configuration["GitHub:Username"];
            var token = _configuration["GitHub:Token"];

            using var request = new HttpRequestMessage(HttpMethod.Get, $"user/repos?per_page=100");

            request.Headers.UserAgent.ParseAdd("GithubRepositorySync");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var githubRepositories =
                await response.Content.ReadFromJsonAsync<List<GithubRepoDTO>>();

            if (githubRepositories == null)
                return 0;

            var count = 0;

            foreach (var githubRepo in githubRepositories)
            {
                var existing = await _repository.GetByGitHubIdAsync(githubRepo.Id);

                if (existing == null)
                {
                    var repository = new Repository
                    {
                        GitHubId = githubRepo.Id,
                        Name = githubRepo.Name,
                        FullName = githubRepo.Full_Name,
                        Description = githubRepo.Description,
                        HtmlUrl = githubRepo.Html_Url,
                        Language = githubRepo.Language,
                        IsPrivate = githubRepo.Private,
                        CreatedAt = githubRepo.Created_At,
                        UpdatedAt = githubRepo.Updated_At
                    };

                    await _repository.AddAsync(repository);
                }
                else
                {
                    existing.Name = githubRepo.Name;
                    existing.FullName = githubRepo.Full_Name;
                    existing.Description = githubRepo.Description;
                    existing.HtmlUrl = githubRepo.Html_Url;
                    existing.Language = githubRepo.Language;
                    existing.IsPrivate = githubRepo.Private;
                    existing.CreatedAt = githubRepo.Created_At;
                    existing.UpdatedAt = githubRepo.Updated_At;

                    await _repository.UpdateAsync(existing);
                }

                count++;
            }

            await _repository.SaveChangesAsync();
            return count;
        }

    }
}
