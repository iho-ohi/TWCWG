namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IStandardSupport
    {
        /// <summary>
        /// 
        /// </summary>
        string BasePath { get; set; }

        /// <summary>
        /// 
        /// </summary>
        string Standard { get; set; }

        /// <summary>
        ///     Processes attributes to initialize feature catalogue(s)
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="removeOnly"></param>
        abstract Dictionary<string, string> Process(Dictionary<string, string> attributes, bool removeOnly);
    }
}
