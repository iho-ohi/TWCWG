using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_V5_DatasetDiscoveryMetadata : IXmlAssist
    {
        /// <summary>
        ///     Dataset file name
        /// </summary>
         string FileName { get; set; }

        /// <summary>
        ///     Short description giving the area or location covered by the dataset
        /// </summary>
         string Description { get; set; }

        /// <summary>
        ///     Dataset ID expressed as a Marine Resource Name
        /// </summary>
         string DatasetID { get; set; }

        /// <summary>
        ///     Indicates if the resource is compressed
        /// </summary>
         bool? CompressionFlag { get; set; }

        /// <summary>
        ///     Indicates if the data is encrypted
        /// </summary>
         bool? DataProtection { get; set; }

        /// <summary>
        ///     Specification of the method used for data protection
        /// </summary>
         S100_ProtectionSchemeEnum? ProtectionScheme { get; set; }

        /// <summary>
        ///     Digital signature of the file
        /// </summary>
         S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }

        /// <summary>
        ///     Value derived from the digital signature
        /// </summary>
         S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }

        /// <summary>
        ///     Indicates if the dataset is copyrighted
        /// </summary>
         bool? Copyright { get; set; }

        /// <summary>
        ///     Indicates the security classification of the dataset
        /// </summary>
         MD_ClassificationCodeEnum? Classification { get; set; }

        /// <summary>
        ///     The purpose for which the dataset has been issued
        /// </summary>
         S100_PurposeEnum? Purpose { get; set; }

        /// <summary>
        ///     True if not to be used for navigation
        /// </summary>
         bool? NotForNavigation { get; set; }

        /// <summary>
        ///     The use for which this dataset is intented
        /// </summary>
         MD_Usage? SpecificUsage { get; set; }

        /// <summary>
        ///     The edition number of the dataset
        /// </summary>
         string EditionNumber { get; set; }

        /// <summary>
        ///     Update number assigned to the dataset and increased by one for each subsequent update
        /// </summary>
         string UpdateNumber { get; set; }

        /// <summary>
        ///     The date is only used for the base cell files (that is new data set, re-issue and new edition), 
        ///     not update cells All updates dated on or before this date must have been applied by the producer
        /// </summary>
         DateTime UpdateApplicationDate { get; set; }

        /// <summary>
        ///     Reference back to the datasetID
        /// </summary>
         string ReferenceID { get; set; }

        /// <summary>
        ///     Date on which the data was made available by the data producer
        /// </summary>
         DateTime IssueDate { get; set; }

        /// <summary>
        ///     The extent of the dataset limits
        /// </summary>
         EX_GeographicBoundingBox? BoundingBox { get; set; }

        /// <summary>
        ///     Specification of the temporal extent of the dataset
        /// </summary>
         S100_TemporalExtent? TemporalExtent { get; set; }

        /// <summary>
        ///     The product specification used to create this dataset
        /// </summary>
         S100_ProductSpecification ProductSpecification { get; set; }

        /// <summary>
        ///     Agency responsible for producing the data
        /// </summary>
         CI_Responsibility ProducingAgency { get; set; }

        /// <summary>
        ///     The official IHO Producer Code from S-62
        /// </summary>
         string ProducerCode { get; set; }

        /// <summary>
        ///     The encoding format of the dataset
        /// </summary>
         string EncodingFormat { get; set; }

        /// <summary>
        ///     Provides information about data coverages within the dataset
        /// </summary>
         S100_DataCoverage[] DataCoverage { get; set; }

        /// <summary>
        ///     Any additional information
        /// </summary>
         string? Comment { get; set; }

        /// <summary>
        ///     Default language and character set used in the exchange catalogue
        /// </summary>
         PT_Locale DefaultLocale { get; set; }

        /// <summary>
        ///     Other languages and character sets used in the exchange catalogue
        /// </summary>
         PT_Locale[] OtherLocale { get; set; }

        /// <summary>
        ///     Point of contact for metadata
        /// </summary>
         CI_Responsibility MetadataPointOfContact { get; set; }

        /// <summary>
        ///     Date stamp for metadata
        /// </summary>
         DateTime MetadataDateStamp { get; set; }

        /// <summary>
        ///     If a data file is cancelled is it replaced by another data file
        /// </summary>
         bool? ReplacedData { get; set; }

        /// <summary>
        ///     Cell name
        /// </summary>
         string[] DataReplacement { get; set; }

        /// <summary>
        ///     Classification of intended navigation purpose (for Catalogue indexing purposes)
        /// </summary>
         S100_NavigationPurposeEnum[] NavigationPurpose { get; set; }

        /// <summary>
        ///     Information about the frequency of resource updates, and the scope of those updates
        /// </summary>
         MD_MaintenanceInformation? ResourceMaintenance { get; set; }

        /// <summary>
        ///     S100_19115DatasetMetadata
        /// </summary>
         S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }
    }
}