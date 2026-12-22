using S100TidalHeightsAndStreamsGenerator.Interface;

namespace S100TidalHeightsAndStreamsGenerator.MetaData
{
    public abstract class StandardSupportBase : IStandardSupport
    {
        public string StandardName { get; set; } = string.Empty;
        public string BasePath { get; set; } = string.Empty;
        public string Standard { get; set; } = string.Empty;
        public string ProducerCode { get; set; } = string.Empty;    

        /// <summary>
        ///     Processes attributes to initialize feature catalogue(s)
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="removeOnly"></param>
        public abstract Dictionary<string, string> Process(Dictionary<string, string> attributes, bool removeOnly = false);
    }
}
