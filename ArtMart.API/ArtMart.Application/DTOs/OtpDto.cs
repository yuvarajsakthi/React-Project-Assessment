namespace ArtMart.Application.DTOs
{
    public enum OtpPurpose
    {
        Registration,
        Login,
        PasswordReset,
        PaymentVerification
    }

    public class SendOtpDto
    {
        public required string Email { get; set; }
        public required OtpPurpose Purpose { get; set; }
    }

    public class VerifyOtpDto
    {
        public required string Email { get; set; }
        public required string Code { get; set; }
        public required OtpPurpose Purpose { get; set; }
    }



    public class LoginWithOtpDto
    {
        public required string Email { get; set; }
        public required string OtpCode { get; set; }
    }

    public class ResetPasswordDto
    {
        public required string Email { get; set; }
        public required string OtpCode { get; set; }
        public required string NewPassword { get; set; }
    }

    public class RegisterWithOtpDto
    {
        public required string OtpCode { get; set; }
        public required ArtistRegistrationDto RegistrationData { get; set; }
    }

    public class BidderRegisterWithOtpDto
    {
        public required string OtpCode { get; set; }
        public required BidderRegistrationDto RegistrationData { get; set; }
    }

    public class SendPaymentOtpDto
    {
        public required string Email { get; set; }
    }
}