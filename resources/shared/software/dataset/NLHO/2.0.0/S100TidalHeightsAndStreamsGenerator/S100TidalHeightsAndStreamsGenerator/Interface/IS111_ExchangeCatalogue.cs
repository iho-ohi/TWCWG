using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS111_ExchangeCatalogue : IXmlAssist
    {
        /// <summary>
        ///     Uniquely identifies this exchange catalogue
        /// </summary>
        S100_ExchangeCatalogueIdentifier Identifier { get; set; }

        /// <summary>
        ///     Details about the issuer of this exchange catalogue
        /// </summary>
        S100_CataloguePointOfContact Contact { get; set; }

        /// <summary>
        ///     Details about the product specifications used for the datasets contained in the exchange catalogue
        /// </summary>
        S100_ProductSpecification? ProductSpecification { get; set; }

        /// <summary>
        ///     Default language and character set used for all metadata records in this Exchange Catalogue
        /// </summary>
        PT_Locale? DefaultLocale { get; set; }

        /// <summary>
        ///     Other languages and character sets used for the localized metadata records in this Exchange Catalogue 
        /// </summary>
        PT_Locale[] OtherLocale { get; set; }

        /// <summary>
        ///     Description of what the exchange catalogue contains
        /// </summary>
        string ExchangeCatalogueDescription { get; set; }

        /// <summary>
        ///     Any additional information
        /// </summary>
        string? ExchangeCatalogueComment { get; set; }

        /// <summary>
        ///    Signed public key certificates referred to by digital signatures in the Exchange Set 
        /// </summary>
        S100_SE_CertificateContainer[] CertificateContainer { get; set; }

        /// <summary>
        ///     Identifies the data server for the permit
        /// </summary>
        string DataServerIdentifier { get; set; }

        /// <summary>
        ///     Exchange catalogues may include or reference discovery metadata for the datasets in the exchange sets
        /// </summary>
        S111_DatasetDiscoveryMetadata[] DatasetDiscoveryMetadata { get; set; }

        /// <summary>
        ///     Metadata for the catalogue
        /// </summary>
        S100_CatalogueDiscoveryMetadata[] CatalogueDiscoveryMetadata { get; set; }

        /// <summary>
        ///     Exchange Catalogues may include or reference discovery metadata for the support files in the Exchange Set
        /// </summary>
        S100_SupportFileDiscoveryMetadata[] SupportFileDiscoveryMetadata { get; set; }
    }
}
