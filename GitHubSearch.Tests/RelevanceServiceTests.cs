using GitHubSearch.Application.Services;
using GitHubSearch.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitHubSearch.Tests
{
    public class RelevanceServiceTests
    {
        [Fact]
        public void Should_Calculate_Relevance_Correctly()
        {
            var repo = new GitHubRepository
            {
                Stars = 10,
                Forks = 4,
                Watchers = 3
            };

            double result = RelevanceService.Calculate(repo);

            Assert.Equal(10 * 2 + 4 * 1.5 + 3, result);
        }
    }
}
