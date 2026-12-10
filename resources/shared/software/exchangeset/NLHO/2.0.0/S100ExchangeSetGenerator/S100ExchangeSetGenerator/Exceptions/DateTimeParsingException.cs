namespace S100ExchangeSetGenerator.Exceptions
{
    public class DateTimeParsingException : ArgumentNullException
    {
        public DateTimeParsingException() : base() { }
        public DateTimeParsingException(string? paramName) : base(paramName) { }
        public DateTimeParsingException(string? message, Exception innerException) : base(message, innerException) { }
        public DateTimeParsingException(string? paramName, string? message) : base(paramName, message) { }
    }
}
