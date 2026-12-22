namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_SupportFileSpecification : IXmlAssist
    {
        /// <summary>
        ///     The name of the specification used to create the support file
        /// </summary>
        string Name { get; set; }

        /// <summary>
        ///     The version number of the specification
        /// </summary>
        string Version { get; set; }

        /// <summary>
        ///     The version date of the specification
        /// </summary>
        DateTime Date { get; set; }
    }
}
