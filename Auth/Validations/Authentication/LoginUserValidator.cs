using ExpenseBudgetTracker.Models.Identity;
using FluentValidation;

namespace ExpenseBudgetTracker.Auth.Validations.Authentication;

public class LoginUserValidator : AbstractValidator<ApplicationUser>
{
    public LoginUserValidator ()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}
