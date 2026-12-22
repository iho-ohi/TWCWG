using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_V4_DatasetDiscoveryMetadata : IXmlAssist
    {
        /// <summary>
        ///     Dataset file name
        /// </summary>
         string FileName { get; set; }

        /// <summary>
        ///     Full path from the exchange set root directory
        /// </summary>
         string FilePath { get; set; }

        /// <summary>
        ///     Short description giving the area or location covered by the dataset
        /// </summary>
         string Description { get; set; }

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
         S100_DigitalSignatureValue? DigitalSignatureValue { get; set; }

        /// <summary>
        ///     Indicates if the dataset is copyrighted
        /// </summary>
         string? Copyright { get; set; }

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
        ///     Date on which the data was made available by the data producer
        /// </summary>
         DateTime IssueDate { get; set; }

        /// <summary>
        ///     The product specification used to create this dataset
        /// </summary>
         S100_ProductSpecification ProductSpecification { get; set; }

        /// <summary>
        ///     Agency responsible for producing the data
        /// </summary>
         CI_Responsibility ProducingAgency { get; set; }

        /// <summary>
        ///     The scale at which the data is optimally displayed
        /// </summary>
         int OptimumDisplayScale { get; set; }

        /// <summary>
        ///     The maximum scale with which the data is displayed
        /// </summary>
         int MaximumDisplayScale { get; set; }

        /// <summary>
        ///     The minimum scale with which the data is displayed
        /// </summary>
         int MinimumDisplayScale { get; set; }

        /// <summary>
        ///     Reference to the register from which the horizontal datum value is taken
        /// </summary>
         string HorizontalDatumReference { get; set; }

        /// <summary>
        ///     Horizontal Datum of the entire dataset
        /// </summary>
         int HorizontalDatumValue { get; set; }

        /// <summary>
        ///     Code denoting the epoch of the geodetic datum used by the CRS
        /// </summary>
         string? Epoch { get; set; }

        /// <summary>
        ///     Enumeration S100_VerticalAndSoundingDatum. Vertical Datum of the entire dataset
        /// </summary>
         S100_VerticalAndSoundingDatumEnum? VerticalDatum { get; set; }

        /// <summary>
        ///     Sounding Datum of the entire dataset
        /// </summary>
         S100_VerticalAndSoundingDatumEnum? SoundingDatum { get; set; }

        /// <summary>
        ///     The encoding format of the dataset
        /// </summary>
         string DataType { get; set; }

        /// <summary>
        ///     The version number of the dataType
        /// </summary>
         string DataTypeVersion { get; set; }

        /// <summary>
        ///     Provides information about data coverages within the dataset
        /// </summary>
         S100_DataCoverage[] DataCoverage { get; set; }

        /// <summary>
        ///     Any additional information
        /// </summary>
         string? Comment { get; set; }

        /// <summary>
        ///     Identifies other layers with which this dataset is intented to be used or portrayed
        /// </summary>
         string[] LayerID { get; set; }

        /// <summary>
        ///     Default language and character set used in the exchange catalogue
        /// </summary>
         PT_Locale DefaultLocale { get; set; }

        /// <summary>
        ///     Other languages and character sets used in the exchange catalogue
        /// </summary>
         PT_Locale[] OtherLocale { get; set; }

        /// <summary>
        ///     Identifier for metadata file
        /// </summary>
         string MetadataFileIdentifier { get; set; }

        /// <summary>
        ///     Point of contact for metadata
        /// </summary>
         CI_Responsibility MetadataPointOfContact { get; set; }

        /// <summary>
        ///     Date stamp for metadata
        /// </summary>
         DateTime MetadataDateStamp { get; set; }

        /// <summary>
        ///     Language(s) in which the metadata is provided
        /// </summary>
         string[] MetadataLanguage { get; set; }

        /// <summary>
        ///     S100_19115DatasetMetadata
        /// </summary>
         S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }

    }
}