using Meetups.Application.Services.Interfaces;
using System.Security.Claims;

namespace Meetups.Web.Services
{
    internal sealed class HttpCurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? UserId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                var value = user?.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? user?.FindFirstValue("sub");

                return Guid.TryParse(value, out var userId) ? userId : null;
            }
        }
    }
}
