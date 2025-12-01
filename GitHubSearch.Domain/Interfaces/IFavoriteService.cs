using GitHubSearch.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitHubSearch.Domain.Interfaces
{
    public interface IFavoriteService
    {
        void ToggleFavorite(GitHubRepository repo);
        IEnumerable<GitHubRepository> GetFavorites();
        bool IsFavorite(string id);
    }
}
