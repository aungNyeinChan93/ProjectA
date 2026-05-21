using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace ProjectA.api.Filters
{
    public class PermissionAttribute : TypeFilterAttribute
    {
        public PermissionAttribute(string permission):base(typeof(PermissionFilter))
        {
            Arguments = new object[] {permission};
        }
    }

    public class PermissionFilter : IAuthorizationFilter
    {

        private readonly string _permission;

        public PermissionFilter(string permission)
        {
            _permission = permission;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var isPermission = context.HttpContext.User.HasClaim("permission", _permission);

            if (!isPermission)
            {
                context.Result = new ForbidResult();
            }
        }
    }
}
