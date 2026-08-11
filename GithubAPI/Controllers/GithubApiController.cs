using GithubAPI.DbRepositories;
using GithubAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GithubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GithubApiController : ControllerBase
    {
        private readonly IGithubService _githubService;
        private readonly IGithubRepoRepository _repository;

        public GithubApiController(IGithubService githubService, IGithubRepoRepository repository)
        {
            _githubService = githubService;
            _repository = repository;
        }

        [HttpPost("sync")]
        public async Task<IActionResult> Sync()
        {
            var count = await _githubService.SyncRepositoriesAsync();

            return Ok(new
            {
                message = "Repository synchronization completed.",
                recordsProcessed = count
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var repositories = await _repository.GetAllAsync();
            return Ok(repositories);
        }
    }
}
