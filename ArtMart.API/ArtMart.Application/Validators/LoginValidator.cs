using ArtMart.Application.Constants;
using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using FluentValidation;

namespace ArtMart.Application.Validators
{
    public class LoginValidator : AbstractValidator<LoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.EmailRequired)
                .Must(ValidationHelper.IsValidEmail).WithMessage(ValidationConstants.ErrorMessages.InvalidEmail)
                .MaximumLength(ValidationConstants.Limits.MaxEmailLength).WithMessage(ValidationConstants.ErrorMessages.EmailMaxLength);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.PasswordRequired)
                .MinimumLength(ValidationConstants.Limits.MinPasswordLength).WithMessage(ValidationConstants.ErrorMessages.PasswordMinLength);
        }
    }
}