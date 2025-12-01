using System;
using System.Collections.Generic;
using System.Text;

namespace GitHubSearch.Application.DTOs
{
    public class RepositoryDto
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public string HtmlUrl { get; set; } = default!;
        public int Stars { get; set; }
        public int Forks { get; set; }
        public int Watchers { get; set; }
        public bool IsFavorite { get; set; }
    }
}
