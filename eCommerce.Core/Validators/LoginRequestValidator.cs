using eCommerce.Core.Dto;
using FluentValidation;

namespace eCommerce.Core.Validators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator() 
        {
            RuleFor(i => i.Email).NotEmpty().WithMessage("Email is required").EmailAddress().WithMessage("Invalid email address format");
            RuleFor(i => i.Password).NotEmpty().WithMessage("Password is required");
        }
    }
}
