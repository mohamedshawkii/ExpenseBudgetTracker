using ExpenseBudgetTracker.Models.Identity;
using System.Security.Claims;

namespace ExpenseBudgetTracker.Auth.Interface;

public interface IUserManagement
{
    Task<bool> CreateUser(CreateUser user);
    Task<bool> LoginUser(ApplicationUser user);
    Task<ApplicationUser?> GetUserByEmail(string email);
    Task<ApplicationUser?> GetUserById(string id);
    Task<IEnumerable<ApplicationUser>?> GetAllUsers();
    Task<int> RemovUserByEmail(string email);
    Task<List<Claim>> GetUserClaims(string email);
}
