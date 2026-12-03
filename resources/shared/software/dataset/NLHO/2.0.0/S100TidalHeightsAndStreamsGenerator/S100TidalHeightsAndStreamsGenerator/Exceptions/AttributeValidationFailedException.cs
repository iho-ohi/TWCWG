using System.Runtime.Serialization;

namespace S100TidalHeightsAndStreamsGenerator.Exceptions
{
    public class AttributeValidationFailedException : Exception
    {
        public Dictionary<string, string> Errors { get; set; } = new Dictionary<string, string>(); 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="errors"></param>
        public AttributeValidationFailedException(Dictionary<string, string> errors) : base()
        {
            Errors = errors;
        }

        #region Overridables

        /// <summary>
        /// 
        /// </summary>
        public override string Message
        {
            get
            {
                {
                    return $"{Errors.Count} validation error{(Errors.Count == 1 ? "" : "s")} occurred!\n{base.Message}";
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Errors", Errors);
            base.GetObjectData(info, context);
        }

        #endregion
    }
}
