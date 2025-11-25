using ArtMart.Application.Constants;
using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using ArtMart.Infrastructure.Repositories.Interfaces;
using FluentValidation;

namespace ArtMart.Application.Validators
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.FirstNameRequired)
                .Length(ValidationConstants.Limits.MinNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.FirstNameLength);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.LastNameRequired)
                .Length(ValidationConstants.Limits.MinLastNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.LastNameLength);

            RuleFor(x => x.GalleryName)
                .MaximumLength(ValidationConstants.Limits.MaxGalleryNameLength).WithMessage(ValidationConstants.ErrorMessages.GalleryNameMaxLength);

            RuleFor(x => x.PhoneNumber)
                .Must(ValidationHelper.IsValidPhoneNumber).WithMessage(ValidationConstants.ErrorMessages.InvalidPhoneNumber)
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));
        }
    }

    public class UpdateArtistProfileValidator : AbstractValidator<UpdateArtistProfileDto>
    {
        private readonly IUserRepository _userRepository;

        public UpdateArtistProfileValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.FirstNameRequired)
                .Length(ValidationConstants.Limits.MinNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.FirstNameLength);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.LastNameRequired)
                .Length(ValidationConstants.Limits.MinLastNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.LastNameLength);

            RuleFor(x => x.GalleryName)
                .MaximumLength(ValidationConstants.Limits.MaxGalleryNameLength).WithMessage(ValidationConstants.ErrorMessages.GalleryNameMaxLength);

            RuleFor(x => x.PhoneNumber)
                .Must(ValidationHelper.IsValidPhoneNumber).WithMessage(ValidationConstants.ErrorMessages.InvalidPhoneNumber)
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

            RuleFor(x => x.ProfileImage)
                .Must(BeValidImageFile).WithMessage("Profile image must be a valid image file (jpg, jpeg, png)")
                .When(x => x.ProfileImage != null);
        }

        private bool BeValidImageFile(Microsoft.AspNetCore.Http.IFormFile? file)
        {
            if (file == null) return true;
            var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png" };
            return allowedTypes.Contains(file.ContentType.ToLower()) && file.Length > 0;
        }
    }

    public class UpdateBidderProfileValidator : AbstractValidator<UpdateBidderProfileDto>
    {
        private readonly IUserRepository _userRepository;

        public UpdateBidderProfileValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.FirstNameRequired)
                .Length(ValidationConstants.Limits.MinNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.FirstNameLength);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(ValidationConstants.ErrorMessages.LastNameRequired)
                .Length(ValidationConstants.Limits.MinLastNameLength, ValidationConstants.Limits.MaxNameLength).WithMessage(ValidationConstants.ErrorMessages.LastNameLength);

            RuleFor(x => x.PhoneNumber)
                .Must(ValidationHelper.IsValidPhoneNumber).WithMessage(ValidationConstants.ErrorMessages.InvalidPhoneNumber)
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

            RuleFor(x => x.ProfileImage)
                .Must(BeValidImageFile).WithMessage("Profile image must be a valid image file (jpg, jpeg, png)")
                .When(x => x.ProfileImage != null);
        }

        private bool BeValidImageFile(Microsoft.AspNetCore.Http.IFormFile? file)
        {
            if (file == null) return true;
            var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png" };
            return allowedTypes.Contains(file.ContentType.ToLower()) && file.Length > 0;
        }
    }
}