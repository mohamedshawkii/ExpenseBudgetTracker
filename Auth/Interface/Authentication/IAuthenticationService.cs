using ExpenseBudgetTracker.Models.Identity;

namespace ExpenseBudgetTracker.Auth.Interface.Authentication;

public interface IAuthenticationService
{
    Task<ServiceResponse> CreateUser(CreateUser user);
    Task<LoginResponse> LoginUser(ApplicationUser user);
    Task<LoginResponse> ReviveToken(string refreshToken);

}
