using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Movies.Contacts.Requests
{
    public class RateMovieRequest
    {
        public required int Rating { get; init; }
    }
}