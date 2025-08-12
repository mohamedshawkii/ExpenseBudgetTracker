
using ExpenseBudgetTracker.Models.Identity;

namespace ExpenseBudgetTracker.Auth.Interface;

public interface IRoleManagement
{
    Task<string?> GetUserRole(string userEmail);
    Task<bool> AddUserToRole(ApplicationUser user, string roleName);
}
