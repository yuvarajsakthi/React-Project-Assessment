using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using FluentValidation;

namespace ArtMart.Application.Validators
{
    public class CreateArtworkValidator : AbstractValidator<CreateArtworkDto>
    {
        public CreateArtworkValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .Length(3, 200).WithMessage("Title must be between 3 and 200 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .Length(10, 1000).WithMessage("Description must be between 10 and 1000 characters");

            RuleFor(x => x.StartingPrice)
                .Must(ValidationHelper.IsValidAmount).WithMessage("Starting price must be between ₹0 and ₹8,30,00,000");

            RuleFor(x => x.AuctionStartTime)
                .GreaterThan(DateTimeHelper.UtcNow).WithMessage("Auction start time must be in the future");

            RuleFor(x => x)
                .Must(x => ValidationHelper.IsValidAuctionDuration(x.AuctionStartTime, x.AuctionEndTime))
                .WithMessage("Auction duration must be between 1 hour and 30 days");


        }
    }
}