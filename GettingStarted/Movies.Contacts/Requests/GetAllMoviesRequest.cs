using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Movies.Contacts.Requests
{
    public class GetAllMoviesRequest : PagedRequest
    {
        public required string? Title { get; init; }
        public required int? Year { get; init; }
        public string? SortBy { get; init; }
    }
}