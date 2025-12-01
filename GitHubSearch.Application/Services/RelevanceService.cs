using GitHubSearch.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitHubSearch.Application.Services
{
    public static class RelevanceService
    {
        public static double Calculate(GitHubRepository repo)
        {
            return (repo.Stars * 2) + (repo.Forks * 1.5) + repo.Watchers;
        }
    }
}
