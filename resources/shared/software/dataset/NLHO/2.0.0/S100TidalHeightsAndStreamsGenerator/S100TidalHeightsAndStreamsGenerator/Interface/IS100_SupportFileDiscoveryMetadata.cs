using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_SupportFileDiscoveryMetadata : IXmlAssist
    {
        /// <summary>
        ///     Name of the support file
        /// </summary>
        string FileName { get; set; }

        /// <summary>
        ///     The purpose for which the support file has been issued 
        /// </summary>
        S100_SupportFileRevisionStatusEnum? RevisionStatus { get; set; }

        /// <summary>
        ///     The Edition number of the support file
        /// </summary>
        int? EditionNumber { get; set; }

        /// <summary>
        ///     Date on which the data was made available by the Data Producer
        /// </summary>
        DateTime IssueDate { get; set; }

        /// <summary>
        ///     The specification used to create this file
        /// </summary>
        S100_SupportFileSpecification? SupportFileSpecification { get; set; }

        /// <summary>
        ///     The format of the support file
        /// </summary>
        S100_SupportFileFormatEnum? DataType { get; set; }

        /// <summary>
        ///     Support file format other than those listed
        /// </summary>
        string OtherDataTypeDescription { get; set; }

        /// <summary>
        ///     Optional comment
        /// </summary>
        string Comment { get; set; }

        /// <summary>
        ///     Indicates if the resource is compressed
        /// </summary>
        bool? CompressionFlag { get; set; }

        /// <summary>
        ///     Specifies the algorithm used to compute digitalSignatureValue
        /// </summary>
        S100_DigitalSignatureReference DigitalSignatureReference { get; set; }

        /// <summary>
        ///     Value derived from the digital signature  
        /// </summary>
        S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }

        /// <summary>
        ///     Default language and character set used in the support file
        /// </summary>
        PT_Locale DefaultLocale { get; set; }

        /// <summary>
        ///     Identifier of the resource supported by this support file
        /// </summary>
        string[] SupportedResource { get; set; }

        /// <summary>
        ///     The purpose of the supporting resource
        /// </summary>
        S100_ResourcePurposeEnum? ResourcePurpose { get; set; }

    }
}
