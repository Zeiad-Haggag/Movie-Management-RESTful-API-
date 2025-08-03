using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.Connections;

namespace Movies.api.Auth
{
    public static class IdentityExtensions
    {
        public static Guid? GetUserId(this HttpContext context)
        {
            var userId = context.User.Claims.SingleOrDefault(x => x.Type == "userid");
            if (Guid.TryParse(userId?.Value, out var parsedId))
            {
                return parsedId;
            }
            
                return null;
            
        }
    }
}