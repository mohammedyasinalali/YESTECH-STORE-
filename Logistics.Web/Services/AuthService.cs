using Logistics.Web.Data;
using Logistics.Web.Enums;
using Logistics.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Logistics.Web.Services
{
    /// <summary>
    /// Session-based authentication helper. Stores UserId and Role in Session.
    /// This is a simplified auth approach for demo/university project purposes.
    /// In production, use ASP.NET Identity with proper password hashing.
    /// </summary>
    public static class AuthService
    {
        public static void SignIn(ISession session, AppUser user)
        {
            session.SetInt32("UserId", user.Id);
            session.SetString("UserRole", user.Role.ToString());
            session.SetString("UserName", user.FullName);
            session.SetString("UserEmail", user.Email);
        }

        public static void SignOut(ISession session)
        {
            session.Clear();
        }

        public static bool IsAuthenticated(ISession session)
            => session.GetInt32("UserId").HasValue;

        public static UserRole? GetRole(ISession session)
        {
            var roleStr = session.GetString("UserRole");
            if (roleStr == null) return null;
            return Enum.Parse<UserRole>(roleStr);
        }

        public static int? GetUserId(ISession session)
            => session.GetInt32("UserId");

        public static string GetUserName(ISession session)
            => session.GetString("UserName") ?? "Misafir";

        public static bool HasRole(ISession session, params UserRole[] roles)
        {
            var role = GetRole(session);
            return role.HasValue && roles.Contains(role.Value);
        }
    }
}
