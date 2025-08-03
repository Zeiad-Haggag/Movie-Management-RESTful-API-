using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Movies.Contacts.Responses
{
    public class PagedResponse<TResponse>
    {
        public required IEnumerable<TResponse> Items { get; init; } = Enumerable.Empty<TResponse>();
        public required int Page { get; init; }
        public required int PageSize { get; init; }
        public required int Total { get; init; }
        public  bool HasNextPage => Total > (Page * PageSize);
    }
}