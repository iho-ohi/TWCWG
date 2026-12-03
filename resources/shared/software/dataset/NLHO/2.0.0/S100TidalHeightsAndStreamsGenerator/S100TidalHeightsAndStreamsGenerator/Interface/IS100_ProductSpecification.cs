namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_ProductSpecification : IXmlAssist
    {
        string Name { get; set; }

        /// <summary>
        ///     The version number of the product specification
        /// </summary>
        string Version { get; set; }

        /// <summary>
        ///     Tghe version date of the product specification
        /// </summary>
        DateTime Date { get; set; }

        /// <summary>
        ///     The number (register index) used to lookup the product in the Product Specification Register of the IHO GI registry
        /// </summary>
        int Number { get; set; }

    }
}
