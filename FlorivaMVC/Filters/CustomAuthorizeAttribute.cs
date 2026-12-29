using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace FlorivaMVC.Filters
{
    public class CustomAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _role;

        public CustomAuthorizeAttribute(string role = "")
        {
            _role = role;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            var isAuthenticated = user.Identity?.IsAuthenticated ?? false;
            if (!isAuthenticated)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            if (_role != "")
            {
               
                var role = context.HttpContext.Session.GetString("Role") ?? string.Join(",", user.FindAll(ClaimTypes.Role).Select(x => x.Value));
                if (!role.Split(',').Contains(_role))
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                }
            }
        }
    }
}