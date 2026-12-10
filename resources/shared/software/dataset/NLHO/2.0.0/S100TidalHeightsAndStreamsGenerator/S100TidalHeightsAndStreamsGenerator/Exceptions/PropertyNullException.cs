namespace S100TidalHeightsAndStreamsGenerator.Exceptions
{
    public class PropertyNullException : Exception
    {
        public PropertyNullException() : base() { }
        public PropertyNullException(string? paramName) : base(paramName) { }
        public PropertyNullException(string? message, Exception innerException) : base(message, innerException) { }
    }
}
