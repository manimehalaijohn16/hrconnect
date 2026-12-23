using Eng360Web.Models.Domain;
using Eng360Web.Models.Utility;
using System;
using System.Linq;

namespace Eng360Web.Models.Security
{
    public static class SecurityRoles
    {
        public const int SuperAdmin = 1;
        public const int ReportingManager = 2;
        public const int OperationsManager = 3;
        public const int Admin = 5;
        public const int Employee = 10;
        public const int Director = 1023;
        public const int HR = 1030;
    }

    public sealed class UserAuthContext
    {
        public int UserId { get; set; }
        public int GroupId { get; set; }
        public int EmpId { get; set; }
        public bool IsAuthenticated { get; set; }
        public bool IsActive { get; set; }
    }

    public static class AuthorizationService
    {
        public static UserAuthContext GetCurrentContext()
        {
            var userId = AppSession.GetCurrentUserId();
            var groupId = AppSession.GetCurrentUserGroup();
            var httpCtx = System.Web.HttpContext.Current;
            bool isAuthenticated = httpCtx != null && httpCtx.User != null && httpCtx.User.Identity != null && httpCtx.User.Identity.IsAuthenticated;

            if (!isAuthenticated || userId <= 0 || groupId <= 0)
            {
                return new UserAuthContext
                {
                    UserId = userId,
                    GroupId = groupId,
                    EmpId = 0,
                    IsAuthenticated = isAuthenticated,
                    IsActive = false
                };
            }

            using (var db = new Eng360DemoEntities())
            {
                var user = db.eng_users.FirstOrDefault(u => u.UserID == userId);
                if (user == null || (user.IsActive.HasValue && user.IsActive.Value != 1))
                {
                    return new UserAuthContext
                    {
                        UserId = userId,
                        GroupId = groupId,
                        EmpId = 0,
                        IsAuthenticated = true,
                        IsActive = false
                    };
                }

                // Always trust server-side DB GroupID and EmpID over any client input
                int dbGroupId = user.GroupID ?? groupId;
                int dbEmpId = user.EmpID ?? 0;

                return new UserAuthContext
                {
                    UserId = user.UserID,
                    GroupId = dbGroupId,
                    EmpId = dbEmpId,
                    IsAuthenticated = true,
                    IsActive = true
                };
            }
        }

        public static bool IsSessionValid(UserAuthContext ctx)
        {
            return ctx != null && ctx.IsAuthenticated && ctx.IsActive && ctx.UserId > 0 && ctx.GroupId > 0;
        }

        public static bool HasRoleAccess(int groupId, int[] allowedGroups)
        {
            if (allowedGroups == null || allowedGroups.Length == 0)
            {
                return true;
            }
            return allowedGroups.Contains(groupId);
        }

        public static bool HasModulePermission(int groupId, string moduleName, string screenClass)
        {
            if (groupId <= 0)
            {
                return false;
            }

            using (var db = new Eng360DemoEntities())
            {
                return HasModulePermissionInDb(db, groupId, moduleName, screenClass);
            }
        }

        public static bool HasModulePermissionInDb(Eng360DemoEntities db, int groupId, string moduleName, string screenClass)
        {
            if (db == null || groupId <= 0)
            {
                return false;
            }

            var activeModules = db.eng_permission
                .Where(p => p.GroupID == groupId && p.Access.HasValue && p.Access.Value > 0 && p.eng_module != null)
                .Select(p => p.eng_module);

            if (!string.IsNullOrWhiteSpace(screenClass))
            {
                string targetScreen = screenClass.Trim();
                return activeModules.Any(m => m.eng_screens.Any(s =>
                    s.SCREEN_CLASS_NAME != null &&
                    s.SCREEN_CLASS_NAME.Equals(targetScreen, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrWhiteSpace(moduleName))
            {
                string targetModule = moduleName.Trim();
                return activeModules.Any(m =>
                    m.ModuleName != null &&
                    m.ModuleName.Equals(targetModule, StringComparison.OrdinalIgnoreCase));
            }

            return true;
        }

        public static bool AuthorizeRequest(
            UserAuthContext ctx,
            int[] allowedGroups,
            string moduleName = null,
            string screenClass = null,
            bool requireDbPermission = false,
            Func<int, string, string, bool> dbPermissionChecker = null)
        {
            if (!IsSessionValid(ctx))
            {
                return false;
            }

            if (!HasRoleAccess(ctx.GroupId, allowedGroups))
            {
                return false;
            }

            if (requireDbPermission && (!string.IsNullOrWhiteSpace(moduleName) || !string.IsNullOrWhiteSpace(screenClass)))
            {
                var checker = dbPermissionChecker ?? HasModulePermission;
                if (!checker(ctx.GroupId, moduleName, screenClass))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsPrivilegedHrOrAdmin(int groupId)
        {
            return groupId == SecurityRoles.SuperAdmin
                || groupId == SecurityRoles.Admin
                || groupId == SecurityRoles.HR
                || groupId == SecurityRoles.Director;
        }

        public static bool CanAccessEmployee(UserAuthContext ctx, int targetEmpId, int? targetReportManagerId)
        {
            if (!IsSessionValid(ctx)) return false;
            if (IsPrivilegedHrOrAdmin(ctx.GroupId)) return true;
            if (ctx.EmpId > 0 && targetEmpId == ctx.EmpId) return true;
            if (ctx.GroupId == SecurityRoles.ReportingManager && ctx.EmpId > 0 && targetReportManagerId == ctx.EmpId) return true;
            return false;
        }

        public static bool CanApproveForEmployee(UserAuthContext ctx, int targetEmpId, int? targetReportManagerId)
        {
            if (!IsSessionValid(ctx)) return false;
            if (IsPrivilegedHrOrAdmin(ctx.GroupId)) return true;
            if (ctx.GroupId == SecurityRoles.ReportingManager && ctx.EmpId > 0 && targetReportManagerId == ctx.EmpId) return true;
            return false;
        }

        public static bool CanAccessSalaryOrPayslip(UserAuthContext ctx, int? payrollEmpId)
        {
            if (!IsSessionValid(ctx)) return false;
            if (IsPrivilegedHrOrAdmin(ctx.GroupId)) return true;
            return ctx.EmpId > 0 && payrollEmpId.HasValue && payrollEmpId.Value == ctx.EmpId;
        }

        public static bool CanAccessExpense(UserAuthContext ctx, int? expenseCreatedByEmpId)
        {
            if (!IsSessionValid(ctx)) return false;
            if (IsPrivilegedHrOrAdmin(ctx.GroupId)) return true;
            return ctx.EmpId > 0 && expenseCreatedByEmpId.HasValue && expenseCreatedByEmpId.Value == ctx.EmpId;
        }

        public static bool CanAccessLeave(UserAuthContext ctx, int? leaveEmpId, int? targetReportManagerId)
        {
            if (!IsSessionValid(ctx)) return false;
            if (IsPrivilegedHrOrAdmin(ctx.GroupId)) return true;
            if (ctx.EmpId > 0 && leaveEmpId.HasValue && leaveEmpId.Value == ctx.EmpId) return true;
            if (ctx.GroupId == SecurityRoles.ReportingManager && ctx.EmpId > 0 && targetReportManagerId == ctx.EmpId) return true;
            return false;
        }

        public static bool CanAccessTimeEntry(UserAuthContext ctx, int? teEmpId, int? teManagerId, int? targetReportManagerId)
        {
            if (!IsSessionValid(ctx)) return false;
            if (IsPrivilegedHrOrAdmin(ctx.GroupId)) return true;
            if (ctx.EmpId > 0 && teEmpId.HasValue && teEmpId.Value == ctx.EmpId) return true;
            if (ctx.GroupId == SecurityRoles.ReportingManager && ctx.EmpId > 0
                && (teManagerId == ctx.EmpId || targetReportManagerId == ctx.EmpId))
            {
                return true;
            }
            return false;
        }
    }
}
