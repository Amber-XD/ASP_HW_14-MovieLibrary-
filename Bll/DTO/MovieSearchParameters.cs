using System;
using System.Collections.Generic;
using System.Text;

namespace Bll.DTO
{
    public class MovieSearchParameters
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Genre { get; set; }
        public int? ReleaseYear { get; set; }
        public string? Country { get; set; }
        public string? Keyword { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

}
