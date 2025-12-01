using GitHubSearch.Domain.Entities;
using GitHubSearch.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitHubSearch.Infrastructure.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly Dictionary<string, GitHubRepository> _favorites = new();

        public void ToggleFavorite(GitHubRepository repo)
        {
            if (_favorites.ContainsKey(repo.Id))
                _favorites.Remove(repo.Id);
            else
                _favorites[repo.Id] = repo;
        }

        public IEnumerable<GitHubRepository> GetFavorites()
            => _favorites.Values;

        public bool IsFavorite(string id)
            => _favorites.ContainsKey(id);
    }
}
