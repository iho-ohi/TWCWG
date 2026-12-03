namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_ExchangeCatalogueIdentifier : IXmlAssist
    {
        /// <summary>
        ///     Uniquely identifies this exchange catalogue
        /// </summary>
        string Identifier { get; set; }

        /// <summary>
        ///     Creation date of the exchange catalogue
        /// </summary>
        DateTime Date { get; set; }
    }
}
