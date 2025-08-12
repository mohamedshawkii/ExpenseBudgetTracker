using ExpenseBudgetTracker.Auth.Interface;
using ExpenseBudgetTracker.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace ExpenseBudgetTracker.Auth.Implementation;

public class RoleManagement(UserManager<ApplicationUser> userManager) : IRoleManagement
{
    public async Task<bool> AddUserToRole(ApplicationUser user, string roleName) =>
        (await userManager.AddToRoleAsync(user, roleName)).Succeeded;

    public async Task<string?> GetUserRole(string userEmail)
    {
        var user =  await userManager.FindByEmailAsync(userEmail);
        return (await userManager.GetRolesAsync(user!)).FirstOrDefault();
    }
}
