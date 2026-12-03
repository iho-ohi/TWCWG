namespace S100ExchangeSetGenerator.Exceptions
{
    public class EmptyXmlElementException : Exception
    {
        public EmptyXmlElementException(string message)
            : base(message)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public EmptyXmlElementException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
