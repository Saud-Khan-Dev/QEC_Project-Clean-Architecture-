using System.Security.Claims;
using Qec.Application.Common.Interface.ICurrentUser;

namespace Qec.WebApi.Services.CurrentUser;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public int CurrentUserId
    {
        get
        {
            var context = accessor.HttpContext;

            if (context == null || !context.User.Identity!.IsAuthenticated)
            {
                throw new UnauthorizedAccessException();
            }

            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                throw new UnauthorizedAccessException();
            }

            return int.Parse(userId);
        }
    }

    public string CurrentUserRole
    {
        get
        {
            var context = accessor.HttpContext;

            if (context == null || !context.User.Identity!.IsAuthenticated)
            {
                throw new UnauthorizedAccessException();
            }

            var role = context.User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(role))
            {
                throw new UnauthorizedAccessException();
            }


            return role;
        }
    }

    public int OrganizationId
    {
        get
        {
            var context = accessor.HttpContext;

            if (context == null || !context.User.Identity!.IsAuthenticated)
            {
                throw new UnauthorizedAccessException();
            }

            var organizationId = context.User.FindFirstValue("OrganizationId");

            if (string.IsNullOrEmpty(organizationId))
            {
                throw new UnauthorizedAccessException();
            }

            return int.Parse(organizationId);
        }
    }
}