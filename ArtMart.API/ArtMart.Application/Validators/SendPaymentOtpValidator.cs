using ArtMart.Application.DTOs;
using FluentValidation;

namespace ArtMart.Application.Validators
{
    public class SendPaymentOtpValidator : AbstractValidator<SendPaymentOtpDto>
    {
        public SendPaymentOtpValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");
        }
    }
}