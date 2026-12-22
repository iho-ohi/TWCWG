namespace S100ExchangeSetGenerator.Exceptions
{
    public class NoCoordinatesException : Exception
    {
        public NoCoordinatesException(string message)
            : base(message)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public NoCoordinatesException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
