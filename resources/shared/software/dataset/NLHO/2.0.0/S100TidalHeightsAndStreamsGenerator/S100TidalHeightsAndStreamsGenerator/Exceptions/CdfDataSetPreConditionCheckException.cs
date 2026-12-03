using System.Runtime.Serialization;

namespace S100TidalHeightsAndStreamsGenerator.Exceptions
{
    public class CdfDataSetPreConditionCheckException : Exception
    {
        public Dictionary<string, string> Errors { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public CdfDataSetPreConditionCheckException(string message) : base(message) { }

        #region Overridables

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Message", Message);
            base.GetObjectData(info, context);
        }

        #endregion
    }
}
