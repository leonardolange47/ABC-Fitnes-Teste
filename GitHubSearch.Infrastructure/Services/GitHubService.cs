using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using GitHubSearch.Domain.Entities;
using GitHubSearch.Domain.Interfaces;

namespace GitHubSearch.Infrastructure.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly HttpClient _http;

        public GitHubService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://api.github.com/");
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("GitHubSearchApp");
        }

        public async Task<IEnumerable<GitHubRepository>> SearchRepositoriesAsync(string query)
        {
            var result = await _http.GetFromJsonAsync<ResponseRoot>($"search/repositories?q={query}");
            return result?.Items.Select(i => new GitHubRepository
            {
                Id = i.Id.ToString(),
                Name = i.Name,
                FullName = i.FullName,
                HtmlUrl = i.HtmlUrl,
                Stars = i.Stars,
                Forks = i.Forks,
                Watchers = i.Watchers
            }) ?? Enumerable.Empty<GitHubRepository>();
        }

        private class ResponseRoot
        {
            public List<ResponseItem> Items { get; set; } = new();
        }

        private class ResponseItem
        {
            public long Id { get; set; }
            public string Name { get; set; } = "";
            public string FullName { get; set; } = "";
            public string HtmlUrl { get; set; } = "";
            public int Stars { get; set; }
            public int Forks { get; set; }
            public int Watchers { get; set; }
        }
    }
}
