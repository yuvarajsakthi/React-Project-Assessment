using ArtMart.Application.Constants;
using ArtMart.Application.Exceptions;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace ArtMart.API.Middleware
{
    /// <summary>
    /// Global exception handling middleware for consistent error responses
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public ExceptionMiddleware(
            RequestDelegate next, 
            ILogger<ExceptionMiddleware> logger,
            IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var correlationId = context.TraceIdentifier;
            
            // Log the exception with correlation ID
            _logger.LogError(exception, 
                "Unhandled exception occurred. CorrelationId: {CorrelationId}, Path: {Path}", 
                correlationId, context.Request.Path);

            context.Response.ContentType = "application/json";
            
            var (statusCode, response) = CreateErrorResponse(exception, correlationId);
            context.Response.StatusCode = (int)statusCode;

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = _environment.IsDevelopment()
            });

            await context.Response.WriteAsync(jsonResponse);
        }

        private (HttpStatusCode statusCode, object response) CreateErrorResponse(Exception exception, string correlationId)
        {
            return exception switch
            {
                FluentValidation.ValidationException validationEx => (
                    HttpStatusCode.BadRequest,
                    new ErrorResponse
                    {
                        Message = "Validation failed",
                        CorrelationId = correlationId,
                        Errors = validationEx.Errors.Select(e => new ValidationError
                        {
                            Field = e.PropertyName,
                            Message = e.ErrorMessage
                        }).ToList()
                    }
                ),

                ArtMart.Application.Exceptions.ValidationException appValidationEx => (
                    HttpStatusCode.BadRequest,
                    new ErrorResponse
                    {
                        Message = appValidationEx.Message,
                        CorrelationId = correlationId,
                        Details = GetExceptionDetails(appValidationEx)
                    }
                ),

                UnauthorizedAccessException => (
                    HttpStatusCode.Unauthorized,
                    new ErrorResponse
                    {
                        Message = exception.Message,
                        CorrelationId = correlationId
                    }
                ),

                ArtworkNotFoundException artworkNotFoundEx => (
                    HttpStatusCode.NotFound,
                    new ErrorResponse
                    {
                        Message = artworkNotFoundEx.Message,
                        CorrelationId = correlationId,
                        Details = GetExceptionDetails(artworkNotFoundEx)
                    }
                ),

                BidValidationException bidValidationEx => (
                    HttpStatusCode.BadRequest,
                    new ErrorResponse
                    {
                        Message = bidValidationEx.Message,
                        CorrelationId = correlationId,
                        Details = GetExceptionDetails(bidValidationEx)
                    }
                ),

                PaymentException paymentEx => (
                    HttpStatusCode.BadRequest,
                    new ErrorResponse
                    {
                        Message = paymentEx.Message,
                        CorrelationId = correlationId,
                        Details = GetExceptionDetails(paymentEx)
                    }
                ),

                ArtMartException artMartEx => (
                    HttpStatusCode.BadRequest,
                    new ErrorResponse
                    {
                        Message = artMartEx.Message,
                        CorrelationId = correlationId,
                        Details = GetExceptionDetails(artMartEx)
                    }
                ),

                ArgumentException => (
                    HttpStatusCode.BadRequest,
                    new ErrorResponse
                    {
                        Message = AppConstants.ErrorMessages.InvalidInput,
                        CorrelationId = correlationId,
                        Details = GetExceptionDetails(exception)
                    }
                ),

                KeyNotFoundException => (
                    HttpStatusCode.NotFound,
                    new ErrorResponse
                    {
                        Message = AppConstants.ErrorMessages.UserNotFound,
                        CorrelationId = correlationId
                    }
                ),

                TimeoutException => (
                    HttpStatusCode.RequestTimeout,
                    new ErrorResponse
                    {
                        Message = "Request timeout occurred",
                        CorrelationId = correlationId
                    }
                ),

                _ => (
                    HttpStatusCode.InternalServerError,
                    new ErrorResponse
                    {
                        Message = AppConstants.ErrorMessages.InternalServerError,
                        CorrelationId = correlationId,
                        Details = GetExceptionDetails(exception)
                    }
                )
            };
        }

        private string? GetExceptionDetails(Exception exception)
        {
            // Only include detailed error information in development
            return _environment.IsDevelopment() 
                ? exception.ToString() 
                : exception.Message;
        }
    }

    /// <summary>
    /// Standardized error response model
    /// </summary>
    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public string CorrelationId { get; set; } = string.Empty;
        public string? Details { get; set; }
        public List<ValidationError>? Errors { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Validation error details
    /// </summary>
    public class ValidationError
    {
        public string Field { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}