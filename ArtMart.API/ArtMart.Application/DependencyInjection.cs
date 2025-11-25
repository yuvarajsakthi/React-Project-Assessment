using ArtMart.Application.DTOs;
using ArtMart.Application.Mappings;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Application.Services.Implementations;
using ArtMart.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ArtMart.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // AutoMapper
            services.AddAutoMapper(typeof(UserMappingProfile), typeof(PrimitiveMappingProfile));

            // FluentValidation
            services.AddScoped<IValidator<CreateArtworkDto>, CreateArtworkValidator>();
            services.AddScoped<IValidator<UpdateArtworkDto>, UpdateArtworkValidator>();
            services.AddScoped<IValidator<CreateBidDto>, CreateBidValidator>();
            services.AddScoped<IValidator<ArtistRegistrationDto>, ArtistRegistrationValidator>();
            services.AddScoped<IValidator<BidderRegistrationDto>, BidderRegistrationValidator>();
            services.AddScoped<IValidator<LoginDto>, LoginValidator>();
            services.AddScoped<IValidator<LoginWithOtpDto>, LoginWithOtpValidator>();
            services.AddScoped<IValidator<SendOtpDto>, SendOtpValidator>();
            services.AddScoped<IValidator<VerifyOtpDto>, VerifyOtpValidator>();
            services.AddScoped<IValidator<ResetPasswordDto>, ResetPasswordValidator>();
            services.AddScoped<IValidator<RegisterWithOtpDto>, RegisterWithOtpValidator>();
            services.AddScoped<IValidator<BidderRegisterWithOtpDto>, BidderRegisterWithOtpValidator>();
            services.AddScoped<IValidator<UpdateUserDto>, UpdateUserValidator>();
            services.AddScoped<IValidator<UpdateArtistProfileDto>, UpdateArtistProfileValidator>();
            services.AddScoped<IValidator<UpdateBidderProfileDto>, UpdateBidderProfileValidator>();
            services.AddScoped<IValidator<PaymentConfirmationDto>, PaymentConfirmationValidator>();
            services.AddScoped<IValidator<SendPaymentOtpDto>, SendPaymentOtpValidator>();

            
            // Memory Cache
            services.AddMemoryCache();

            // Services
            services.AddScoped<IArtworkService, ArtworkService>();
            services.AddScoped<IBidService, BidService>();

            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IOtpService, OtpService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IPdfService, PdfService>();
            services.AddScoped<IArtMartPaymentGateway, ArtMartPaymentGateway>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddScoped<IUtilityService, UtilityService>();


            // SignalR
            services.AddSignalR();

            // Background Services
            services.AddHostedService<AuctionAutomationService>();
            // services.AddHostedService<PaymentProcessingService>(); // Disabled - manual payment confirmation only



            return services;
        }
    }
}