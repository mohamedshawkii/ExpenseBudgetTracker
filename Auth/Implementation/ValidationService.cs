using ExpenseBudgetTracker.Auth.Interface.Validations;
using FluentValidation;

namespace ExpenseBudgetTracker.Auth.Implementation;
public class ValidationService : IValidationService
{
    public async Task<ServiceResponse> ValidateAsync<T>(T model, IValidator<T> validator)
    {
        var validationResult = await validator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            string errorsToString = string.Join(";", errors);
            return new ServiceResponse { Message = errorsToString };
        }
        return new ServiceResponse { Success = true };
    }
}
