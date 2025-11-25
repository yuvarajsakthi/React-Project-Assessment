using ArtMart.API.Constants;
using ArtMart.API.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace ArtMart.API.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var key = Encoding.UTF8.GetBytes(configuration[AppConstants.JwtSettings.SecretKey]!);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = true,
                        ValidIssuer = configuration[AppConstants.JwtSettings.Issuer]!,
                        ValidateAudience = true,
                        ValidAudience = configuration[AppConstants.JwtSettings.Audience]!,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                    
                    // SignalR JWT authentication
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];
                            var path = context.HttpContext.Request.Path;
                            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/auctionHub"))
                            {
                                context.Token = accessToken;
                            }
                            return Task.CompletedTask;
                        }
                    };
                });

            return services;
        }

        public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc(AppConstants.Swagger.Version, new OpenApiInfo { Title = AppConstants.Swagger.Title, Version = AppConstants.Swagger.Version });

                c.AddSecurityDefinition(AppConstants.Swagger.Bearer, new OpenApiSecurityScheme
                {
                    Name = AppConstants.Swagger.Authorization,
                    Type = SecuritySchemeType.Http,
                    Scheme = AppConstants.Swagger.Bearer,
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = AppConstants.Swagger.JwtDescription
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = AppConstants.Swagger.Bearer
                            }
                        },
                        Array.Empty<string>()
                    }
                });

                c.SchemaFilter<EnumSchemaFilter>();
            });

            return services;
        }

        public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy(AppConstants.Policies.AllowReact, policy =>
                {
                    policy.WithOrigins(AppConstants.Origins.ReactApp)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials()
                          .SetIsOriginAllowed(_ => true); // Allow SignalR connections
                });
            });

            return services;
        }
    }
}