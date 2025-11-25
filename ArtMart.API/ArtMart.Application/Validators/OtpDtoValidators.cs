using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using FluentValidation;

namespace ArtMart.Application.Validators
{
    public class RegisterWithOtpValidator : AbstractValidator<RegisterWithOtpDto>
    {
        public RegisterWithOtpValidator()
        {
            RuleFor(x => x.OtpCode)
                .NotEmpty().WithMessage("OTP code is required")
                .Length(6).WithMessage("OTP code must be 6 digits")
                .Matches(@"^\d{6}$").WithMessage("OTP code must contain only digits");

            RuleFor(x => x.RegistrationData)
                .NotNull().WithMessage("Registration data is required");
        }
    }

    public class BidderRegisterWithOtpValidator : AbstractValidator<BidderRegisterWithOtpDto>
    {
        public BidderRegisterWithOtpValidator()
        {
            RuleFor(x => x.OtpCode)
                .NotEmpty().WithMessage("OTP code is required")
                .Length(6).WithMessage("OTP code must be 6 digits")
                .Matches(@"^\d{6}$").WithMessage("OTP code must contain only digits");

            RuleFor(x => x.RegistrationData)
                .NotNull().WithMessage("Registration data is required");
        }
    }

    public class LoginWithOtpValidator : AbstractValidator<LoginWithOtpDto>
    {
        public LoginWithOtpValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .Must(ValidationHelper.IsValidEmail).WithMessage("Invalid email format");

            RuleFor(x => x.OtpCode)
                .NotEmpty().WithMessage("OTP code is required")
                .Length(6).WithMessage("OTP code must be 6 digits")
                .Matches(@"^\d{6}$").WithMessage("OTP code must contain only digits");
        }
    }
}