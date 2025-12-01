using GitHubSearch.Application.DTOs;
using GitHubSearch.Application.Services;
using GitHubSearch.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GitHubSearch.Api.Controllers
{
    [ApiController]
    [Route("api/repositories")]
    public class RepositoriesController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;
        private readonly IFavoriteService _favoriteService;

        public RepositoriesController(IGitHubService gitHubService, IFavoriteService favoriteService)
        {
            _gitHubService = gitHubService;
            _favoriteService = favoriteService;
        }

        [HttpGet("search")]
        public async Task<IEnumerable<RepositoryDto>> Search([FromQuery] string q)
        {
            var repos = await _gitHubService.SearchRepositoriesAsync(q);

            return repos.Select(r => new RepositoryDto
            {
                Id = r.Id,
                Name = r.Name,
                FullName = r.FullName,
                HtmlUrl = r.HtmlUrl,
                Stars = r.Stars,
                Forks = r.Forks,
                Watchers = r.Watchers,
                IsFavorite = _favoriteService.IsFavorite(r.Id)
            });
        }

        [HttpPost("favorite/{id}")]
        public async Task<IActionResult> ToggleFavorite(string id, [FromQuery] string name)
        {
            var results = await _gitHubService.SearchRepositoriesAsync(name);
            var repo = results.FirstOrDefault(r => r.Id == id);

            if (repo == null) return NotFound();

            _favoriteService.ToggleFavorite(repo);
            return Ok();
        }

        [HttpGet("relevance")]
        public IActionResult ListByRelevance()
        {
            var repos = _favoriteService.GetFavorites()
                .OrderByDescending(RelevanceService.Calculate);

            return Ok(repos);
        }
    }
}
