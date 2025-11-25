using ArtMart.Application.Constants;
using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using ArtMart.Infrastructure.Repositories.Interfaces;
using FluentValidation;

namespace ArtMart.Application.Validators
{
    public class ArtistRegistrationValidator : AbstractValidator<ArtistRegistrationDto>
    {
        private readonly IUserRepository _userRepository;

        public ArtistRegistrationValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.FirstNameRequired)
                .Length(ValidationConstants.Limits.MinNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.FirstNameLength);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.LastNameRequired)
                .Length(ValidationConstants.Limits.MinLastNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.LastNameLength);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.EmailRequired)
                .Must(ValidationHelper.IsValidEmail).WithMessage(ValidationConstants.ErrorMessages.InvalidEmail);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.PasswordRequired)
                .Must(ValidationHelper.IsStrongPassword).WithMessage(ValidationConstants.ErrorMessages.WeakPassword);

            RuleFor(x => x.GalleryName)
                .NotEmpty().WithMessage("Gallery name is required")
                .MaximumLength(ValidationConstants.Limits.MaxGalleryNameLength - 10).WithMessage("Gallery name cannot exceed 90 characters (10 characters reserved for 's Gallery suffix)")
                .MustAsync(async (galleryName, cancellation) => await _userRepository.IsGalleryNameUniqueAsync($"{galleryName}'s Gallery"))
                .WithMessage(ValidationConstants.ErrorMessages.GalleryNameNotUnique);

            RuleFor(x => x.PhoneNumber)
                .Must(ValidationHelper.IsValidPhoneNumber).WithMessage(ValidationConstants.ErrorMessages.InvalidPhoneNumber)
                .MustAsync(async (phoneNumber, cancellation) => phoneNumber != null && await _userRepository.IsPhoneNumberUniqueAsync(phoneNumber))
                .WithMessage("Phone number is already registered")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));
        }
    }

    public class BidderRegistrationValidator : AbstractValidator<BidderRegistrationDto>
    {
        private readonly IUserRepository _userRepository;

        public BidderRegistrationValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.FirstNameRequired)
                .Length(ValidationConstants.Limits.MinNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.FirstNameLength);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.LastNameRequired)
                .Length(ValidationConstants.Limits.MinLastNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.LastNameLength);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.EmailRequired)
                .Must(ValidationHelper.IsValidEmail).WithMessage(ValidationConstants.ErrorMessages.InvalidEmail);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.PasswordRequired)
                .Must(ValidationHelper.IsStrongPassword).WithMessage(ValidationConstants.ErrorMessages.WeakPassword);

            RuleFor(x => x.PhoneNumber)
                .Must(ValidationHelper.IsValidPhoneNumber).WithMessage(ValidationConstants.ErrorMessages.InvalidPhoneNumber)
                .MustAsync(async (phoneNumber, cancellation) => phoneNumber != null && await _userRepository.IsPhoneNumberUniqueAsync(phoneNumber))
                .WithMessage("Phone number is already registered")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));
        }
    }
}