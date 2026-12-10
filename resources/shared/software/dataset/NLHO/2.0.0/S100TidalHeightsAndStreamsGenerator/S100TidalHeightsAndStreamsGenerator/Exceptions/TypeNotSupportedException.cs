using System.Runtime.Serialization;

namespace S100TidalHeightsAndStreamsGenerator.Exceptions
{
    public class TypeNotSupportedException : Exception
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Type { get; set; }

        /// <summary>
        ///     Default constructor
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="type"></param>
        public TypeNotSupportedException(string name, string value, string type)
        {
            Name = name;
            Value = value;
            Type = type;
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
                    return $"Name '{Name}', Value: '{Value}' of Type '{Type}' doesn't exist!\n{base.Message}";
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
            info.AddValue("Name", Name);
            info.AddValue("Value", Value);
            info.AddValue("Type", Type);
            base.GetObjectData(info, context);
        }

        #endregion
    }
}
