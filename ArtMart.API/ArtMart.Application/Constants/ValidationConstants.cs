namespace ArtMart.Application.Constants
{
    public static class ValidationConstants
    {
        public static class ErrorMessages
        {
            // Common validation messages
            public const string Required = "{0} is required";
            public const string InvalidFormat = "Invalid {0} format";
            public const string LengthBetween = "{0} must be between {1} and {2} characters";
            public const string MaxLength = "{0} cannot exceed {1} characters";
            public const string MinLength = "{0} must be at least {1} characters";

            // Specific field messages
            public const string FirstNameRequired = "First name is required";
            public const string LastNameRequired = "Last name is required";
            public const string EmailRequired = "Email is required";
            public const string PasswordRequired = "Password is required";
            public const string InvalidEmail = "Email must be a valid Gmail address ending with @gmail.com";
            public const string InvalidPhoneNumber = "Invalid Indian phone number format. Use format: +91XXXXXXXXXX or 10-digit number";
            public const string InvalidAmount = "Amount must be between ₹0 and ₹8,30,00,000";
            public const string PaymentDeadlineExceeded = "Payment deadline has passed. Please contact support for assistance";
            public const string AuctionTimingInvalid = "Auction timing must follow Indian Standard Time (IST)";
            public const string WeakPassword = "Password must be minimum 8 characters and include 1 uppercase, 1 lowercase, 1 number and 1 symbol";
            
            // Length constraints
            public const string FirstNameLength = "First name must be between 2 and 50 characters";
            public const string LastNameLength = "Last name must be between 1 and 50 characters";
            public const string EmailMaxLength = "Email cannot exceed 100 characters";
            public const string GalleryNameMaxLength = "Gallery name cannot exceed 100 characters";
            public const string GalleryNameNotUnique = "This gallery name is already taken. Please choose a different name (note: 's Gallery' will be automatically added)";
            public const string PasswordMinLength = "Password must be at least 6 characters";
        }

        public static class FieldNames
        {
            public const string FirstName = "First name";
            public const string LastName = "Last name";
            public const string Email = "Email";
            public const string Password = "Password";
            public const string PhoneNumber = "Phone number";
            public const string GalleryName = "Gallery name";
        }

        public static class Limits
        {
            public const int MinNameLength = 2;
            public const int MinLastNameLength = 1;
            public const int MaxNameLength = 50;
            public const int MaxEmailLength = 100;
            public const int MaxGalleryNameLength = 100;
            public const int MinPasswordLength = 6;
            public const int StrongPasswordMinLength = 8;
            public const decimal MaxAmount = 83000000; // ₹8.3 Crores in Indian format
            public const int MinAuctionHours = 1;
            public const int MaxAuctionDays = 30;
        }

        public static class Patterns
        {
            public const string EmailRegex = @"^[^@\s]+@gmail\.com$";
            public const string PhoneRegex = @"^(\+91|91)?[6-9]\d{9}$";
        }
    }
}