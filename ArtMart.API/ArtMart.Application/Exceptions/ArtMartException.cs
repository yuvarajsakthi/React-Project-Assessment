namespace ArtMart.Application.Exceptions
{
    public class ArtMartException : Exception
    {
        public ArtMartException() { }
        public ArtMartException(string message) : base(message) { }
        public ArtMartException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class ArtworkNotFoundException : ArtMartException
    {
        public ArtworkNotFoundException() : base("Artwork not found") { }
        public ArtworkNotFoundException(string message) : base(message) { }
        public ArtworkNotFoundException(string message, Exception innerException) : base(message, innerException) { }
        public ArtworkNotFoundException(Guid artworkId) : base($"Artwork with ID {artworkId} not found") { }
    }

    public class BidValidationException : ArtMartException
    {
        public BidValidationException() { }
        public BidValidationException(string message) : base(message) { }
        public BidValidationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class PaymentException : ArtMartException
    {
        public PaymentException() { }
        public PaymentException(string message) : base(message) { }
        public PaymentException(string message, Exception innerException) : base(message, innerException) { }
    }
}