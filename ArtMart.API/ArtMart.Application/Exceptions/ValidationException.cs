namespace ArtMart.Application.Exceptions
{
    public class ValidationException : ArtMartException
    {
        public Dictionary<string, string[]> Errors { get; }

        public ValidationException() : base("One or more validation errors occurred")
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationException(string message) : base(message)
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationException(string message, Exception innerException) : base(message, innerException)
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationException(Dictionary<string, string[]> errors) : base("One or more validation errors occurred")
        {
            Errors = errors;
        }

        public ValidationException(string field, string error) : base($"Validation failed for {field}")
        {
            Errors = new Dictionary<string, string[]>
            {
                { field, new[] { error } }
            };
        }
    }

    public class UnauthorizedException : ArtMartException
    {
        public UnauthorizedException() : base("Unauthorized access") { }
        public UnauthorizedException(string message) : base(message) { }
        public UnauthorizedException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class ForbiddenException : ArtMartException
    {
        public ForbiddenException() : base("Access forbidden") { }
        public ForbiddenException(string message) : base(message) { }
        public ForbiddenException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class NotFoundException : ArtMartException
    {
        public NotFoundException() : base("Resource not found") { }
        public NotFoundException(string message) : base(message) { }
        public NotFoundException(string message, Exception innerException) : base(message, innerException) { }
        public NotFoundException(string resource, object key) : base($"{resource} with key '{key}' not found") { }
    }

    public class ConflictException : ArtMartException
    {
        public ConflictException() : base("Resource conflict") { }
        public ConflictException(string message) : base(message) { }
        public ConflictException(string message, Exception innerException) : base(message, innerException) { }
    }
}