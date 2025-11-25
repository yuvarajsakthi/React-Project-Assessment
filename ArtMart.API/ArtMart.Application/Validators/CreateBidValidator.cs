using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using FluentValidation;

namespace ArtMart.Application.Validators
{
    public class CreateBidValidator : AbstractValidator<CreateBidDto>
    {
        public CreateBidValidator()
        {
            RuleFor(x => x.ArtworkId)
                .NotEmpty().WithMessage("Artwork ID is required")
                .Must(BeValidGuid).WithMessage("Invalid Artwork ID format");

            RuleFor(x => x.BidAmount)
                .GreaterThan(0).WithMessage("Bid amount must be greater than $0")
                .Must(ValidationHelper.IsValidAmount).WithMessage("Bid amount must be between $0 and $10,000,000");
        }

        private static bool BeValidGuid(Guid guid)
        {
            return guid != Guid.Empty;
        }
    }
}