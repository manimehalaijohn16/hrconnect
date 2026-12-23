using Eng360Web.Models.Utility;
using System;
using System.Net;
using System.Web.Mvc;

namespace Eng360Web.Models.Security
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class AccessDeniedAuthorizeAttribute : AuthorizeAttribute
    {
        public int[] AllowedGroups { get; set; }
        public string ModuleName { get; set; }
        public string ScreenClass { get; set; }
        public bool RequireDbPermission { get; set; }

        public AccessDeniedAuthorizeAttribute()
        {
        }

        public AccessDeniedAuthorizeAttribute(params int[] allowedGroups)
        {
            AllowedGroups = allowedGroups;
        }

        // Exposed for unit testing with synthetic auth contexts
        public Func<UserAuthContext> ContextProvider { get; set; }
        public Func<int, string, string, bool> DbPermissionChecker { get; set; }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException("filterContext");
            }

            if (filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true)
                || filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true))
            {
                return;
            }

            var ctx = ContextProvider != null
                ? ContextProvider()
                : BuildContextFromHttp(filterContext);

            if (ctx == null || !ctx.IsAuthenticated || !ctx.IsActive || ctx.UserId <= 0 || ctx.GroupId <= 0)
            {
                HandleUnauthenticated(filterContext);
                return;
            }

            bool authorized = AuthorizationService.AuthorizeRequest(
                ctx,
                AllowedGroups,
                ModuleName,
                ScreenClass,
                RequireDbPermission,
                DbPermissionChecker);

            if (!authorized)
            {
                HandleForbidden(filterContext);
            }
        }

        private static UserAuthContext BuildContextFromHttp(AuthorizationContext filterContext)
        {
            var httpUser = filterContext.HttpContext != null ? filterContext.HttpContext.User : null;
            bool isAuthenticated = httpUser != null && httpUser.Identity != null && httpUser.Identity.IsAuthenticated;
            if (!isAuthenticated)
            {
                return new UserAuthContext { IsAuthenticated = false, IsActive = false };
            }

            return AuthorizationService.GetCurrentContext();
        }

        private static void HandleUnauthenticated(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext != null && filterContext.HttpContext.Request != null
                && filterContext.HttpContext.Request.IsAjaxRequest())
            {
                filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
                filterContext.Result = new JsonResult
                {
                    Data = new { value = "Unauthorized", message = "Session expired or unauthenticated." },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                return;
            }

            filterContext.Result = new RedirectResult("~/Login/Index");
        }

        private static void HandleForbidden(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext != null && filterContext.HttpContext.Request != null
                && filterContext.HttpContext.Request.IsAjaxRequest())
            {
                filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
                filterContext.Result = new JsonResult
                {
                    Data = new { value = "Forbidden", message = "You do not have permission to perform this action." },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                return;
            }

            filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
        }
    }
}
