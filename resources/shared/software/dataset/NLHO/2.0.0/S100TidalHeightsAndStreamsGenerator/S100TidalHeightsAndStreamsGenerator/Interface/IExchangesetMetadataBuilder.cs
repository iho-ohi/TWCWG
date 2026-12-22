using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IExchangesetMetadataBuilder
    {
        string BasePath { get; set; }
        string RootFolderName { get; set; } 
        string SubFolderName { get; set; }
        string DataFolderName { get; set; } 
        string SupportFolderName { get; set; }
        string CataloguesFolderName { get; set; }
        string CatalogueFileName { get; set; } 
        string ProducerCode { get; set; } 
        string Standard { get; set; }
        bool WriteMetaDataFiles { get; set; }
        bool ExportFeatureCatalog { get; set; }

        IS100_ExchangeCatalogue? ExchangeCatalogue { get; set; }
        IMD_Metadata[] MD_Metadata { get; set; }

        /// <summary>
        ///     First step in exchange set build up. 
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns></returns>
        Dictionary<string, string> AddFeatureCatalogueAttributes(Dictionary<string, string> attributes);

        /// <summary>
        ///     Adds attributes for support files
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns></returns>
        Dictionary<string, string> AddSupportFileAttributes(Dictionary<string, string> attributes);

        /// <summary>
        ///     Does an incremental build of the exchange set using specified attributes
        /// </summary>
        /// <param name="attributes"></param>
        void ParseAttributes(Dictionary<string, string> attributes);

        /// <summary>
        ///     Serializes each metadata object to XML and saves this to disk
        /// </summary>
        /// <param name="namespaces"></param>
        /// <param name="s1xxSchemaLocation"></param>
        /// <param name="isoSchemaLocation"></param>
        /// <exception cref="ArgumentNullException"></exception>
        void SaveMetadata(Dictionary<string, string> namespaces, string s1xxSchemaLocation, string isoSchemaLocation);
    }
}
