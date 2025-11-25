using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using FluentValidation;

namespace ArtMart.Application.Validators
{
    public class SendOtpValidator : AbstractValidator<SendOtpDto>
    {
        public SendOtpValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .Must(ValidationHelper.IsValidEmail).WithMessage("Invalid email format");

            RuleFor(x => x.Purpose)
                .IsInEnum().WithMessage("Invalid purpose");
        }
    }

    public class VerifyOtpValidator : AbstractValidator<VerifyOtpDto>
    {
        public VerifyOtpValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .Must(ValidationHelper.IsValidEmail).WithMessage("Invalid email format");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("OTP code is required")
                .Length(6).WithMessage("OTP code must be 6 digits")
                .Matches(@"^\d{6}$").WithMessage("OTP code must contain only digits");

            RuleFor(x => x.Purpose)
                .IsInEnum().WithMessage("Invalid purpose");
        }
    }

    public class ResetPasswordValidator : AbstractValidator<ResetPasswordDto>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .Must(ValidationHelper.IsValidEmail).WithMessage("Invalid email format");

            RuleFor(x => x.OtpCode)
                .NotEmpty().WithMessage("OTP code is required")
                .Length(6).WithMessage("OTP code must be 6 digits");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password is required")
                .Must(ValidationHelper.IsStrongPassword).WithMessage("Password must be at least 8 characters with uppercase, lowercase, number and special character");
        }
    }
}