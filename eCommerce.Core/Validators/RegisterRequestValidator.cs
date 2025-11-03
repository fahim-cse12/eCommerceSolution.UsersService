using eCommerce.Core.Dto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Validators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
       public RegisterRequestValidator()
        {
            RuleFor(i => i.Email).NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email address format")
                .MaximumLength(50).WithMessage("Email length not more than 50 charecter");
            RuleFor(i => i.UserName).NotEmpty().WithMessage("User Name is required")
                .MaximumLength(50).WithMessage("User Name length not more than 50 charecter");
            RuleFor(i => i.Password).NotEmpty().WithMessage("Password is required")
                 .MinimumLength(4).WithMessage("Password length should be at least 4 charecter")
                 .MaximumLength(12).WithMessage("Password length not more than 12 charecter");
            RuleFor(x => x.Gender)
                .NotNull().WithMessage("Gender is required.")
                .IsInEnum()
                .WithMessage("Gender must be one of: Male, Female, or Others.");
        }
    }
}
