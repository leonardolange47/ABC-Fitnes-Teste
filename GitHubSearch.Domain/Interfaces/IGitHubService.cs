using GitHubSearch.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitHubSearch.Domain.Interfaces
{
    public interface IGitHubService
    {
        Task<IEnumerable<GitHubRepository>> SearchRepositoriesAsync(string query);
    }
}
