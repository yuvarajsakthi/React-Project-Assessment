using ArtMart.Application.DTOs;
using FluentValidation;

namespace ArtMart.Application.Validators
{
    public class PaymentConfirmationValidator : AbstractValidator<PaymentConfirmationDto>
    {
        public PaymentConfirmationValidator()
        {
            RuleFor(x => x.TransactionId)
                .NotEmpty().WithMessage("Transaction ID is required");

            RuleFor(x => x.UpiId)
                .NotEmpty().WithMessage("UPI ID is required")
                .MaximumLength(50).WithMessage("UPI ID cannot exceed 50 characters");

            RuleFor(x => x.OtpCode)
                .NotEmpty().WithMessage("OTP code is required")
                .Length(6).WithMessage("OTP code must be 6 digits");
        }
    }
}