namespace S100ExchangeSetGenerator.Exceptions
{
    public class PropertyNullException : ArgumentNullException
    {
        public PropertyNullException() : base() { }
        public PropertyNullException(string? paramName) : base(paramName) { }
        public PropertyNullException(string? message, Exception innerException) : base(message, innerException) { }
        public PropertyNullException(string? paramName, string? message) : base(paramName, message) { }
    }
}
