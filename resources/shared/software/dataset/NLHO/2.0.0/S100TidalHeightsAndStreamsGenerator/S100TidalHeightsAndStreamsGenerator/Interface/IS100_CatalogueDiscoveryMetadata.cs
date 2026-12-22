using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_CatalogueDiscoveryMetadata : IXmlAssist
    {
        /// <summary>
        ///     The name of the catalogue
        /// </summary>
        string FileName { get; set; }

        /// <summary>
        ///     The purpose for which the Catalogue has been issued
        /// </summary>
        S100_PurposeEnum? Purpose { get; set; }

        /// <summary>
        ///     The Edition number of the Catalogue
        /// </summary>
        int? EditionNumber { get; set; }

        /// <summary>
        ///     Subject domain of the catalogue
        /// </summary>
        S100_CatalogueScopeEnum? Scope { get; set; }

        /// <summary>
        ///     The version number of the product specification
        /// </summary>
        string VersionNumber { get; set; }

        /// <summary>
        ///     The version date of the product specification
        /// </summary>
        DateTime IssueDate { get; set; }

        /// <summary>
        ///     The product specification used to create this file
        /// </summary>
        S100_ProductSpecification ProductSpecification { get; set; }

        /// <summary>
        ///     Digital signature of the file
        /// </summary>
        S100_DigitalSignatureReference DigitalSignatureReference { get; set; }

        /// <summary>
        ///     Value derived from the digital signature
        /// </summary>
        S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }

        /// <summary>
        ///     Indicates if the resource is compressed
        /// </summary>
        bool? CompressionFlag { get; set; }

        /// <summary>
        ///     Default language and character set used in the exchange catalogue
        /// </summary>
        PT_Locale DefaultLocale { get; set; }

        /// <summary>
        ///     Other language(s) and character set(s) used in the exchange catalogue
        /// </summary>
        PT_Locale[] OtherLocale { get; set; }
    }
}