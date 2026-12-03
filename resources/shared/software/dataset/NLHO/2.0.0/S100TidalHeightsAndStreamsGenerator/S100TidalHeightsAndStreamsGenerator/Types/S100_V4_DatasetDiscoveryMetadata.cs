using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class S100_V4_DatasetDiscoveryMetadata : XmlAssist, IS100_V4_DatasetDiscoveryMetadata
    {
        /// <summary>
        ///     Dataset file name
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        ///     Full path from the exchange set root directory
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        ///     Short description giving the area or location covered by the dataset
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        ///     Indicates if the data is encrypted
        /// </summary>
        public bool? DataProtection { get; set; }

        /// <summary>
        ///     Specification of the method used for data protection
        /// </summary>
        public S100_ProtectionSchemeEnum? ProtectionScheme { get; set; }

        /// <summary>
        ///     Digital signature of the file
        /// </summary>
        public S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }

        /// <summary>
        ///     Value derived from the digital signature
        /// </summary>
        public S100_DigitalSignatureValue? DigitalSignatureValue { get; set; }

        /// <summary>
        ///     Indicates if the dataset is copyrighted
        /// </summary>
        public string? Copyright { get; set; }

        /// <summary>
        ///     Indicates the security classification of the dataset
        /// </summary>
        public MD_ClassificationCodeEnum? Classification { get; set; }

        /// <summary>
        ///     The purpose for which the dataset has been issued
        /// </summary>
        public S100_PurposeEnum? Purpose { get; set; }

        /// <summary>
        ///     True if not to be used for navigation
        /// </summary>
        public bool? NotForNavigation { get; set; }

        /// <summary>
        ///     The use for which this dataset is intented
        /// </summary>
        public MD_Usage? SpecificUsage { get; set; }

        /// <summary>
        ///     The edition number of the dataset
        /// </summary>
        public string EditionNumber { get; set; }

        /// <summary>
        ///     Update number assigned to the dataset and increased by one for each subsequent update
        /// </summary>
        public string UpdateNumber { get; set; }

        /// <summary>
        ///     The date is only used for the base cell files (that is new data set, re-issue and new edition), 
        ///     not update cells All updates dated on or before this date must have been applied by the producer
        /// </summary>
        public DateTime UpdateApplicationDate { get; set; }

        /// <summary>
        ///     Date on which the data was made available by the data producer
        /// </summary>
        public DateTime IssueDate { get; set; }

        /// <summary>
        ///     The product specification used to create this dataset
        /// </summary>
        public S100_ProductSpecification ProductSpecification { get; set; }

        /// <summary>
        ///     Agency responsible for producing the data
        /// </summary>
        public CI_Responsibility ProducingAgency { get; set; }

        /// <summary>
        ///     The scale at which the data is optimally displayed
        /// </summary>
        public int OptimumDisplayScale { get; set; }

        /// <summary>
        ///     The maximum scale with which the data is displayed
        /// </summary>
        public int MaximumDisplayScale { get; set; }

        /// <summary>
        ///     The minimum scale with which the data is displayed
        /// </summary>
        public int MinimumDisplayScale { get; set; }

        /// <summary>
        ///     Reference to the register from which the horizontal datum value is taken
        /// </summary>
        public string HorizontalDatumReference { get; set; }

        /// <summary>
        ///     Horizontal Datum of the entire dataset
        /// </summary>
        public int HorizontalDatumValue { get; set; }

        /// <summary>
        ///     Code denoting the epoch of the geodetic datum used by the CRS
        /// </summary>
        public string? Epoch { get; set; }

        /// <summary>
        ///     Enumeration S100_VerticalAndSoundingDatum. Vertical Datum of the entire dataset
        /// </summary>
        public S100_VerticalAndSoundingDatumEnum? VerticalDatum { get; set; }

        /// <summary>
        ///     Sounding Datum of the entire dataset
        /// </summary>
        public S100_VerticalAndSoundingDatumEnum? SoundingDatum { get; set; }

        /// <summary>
        ///     The encoding format of the dataset
        /// </summary>
        public string DataType { get; set; }

        /// <summary>
        ///     The version number of the dataType
        /// </summary>
        public string DataTypeVersion { get; set; }

        /// <summary>
        ///     Provides information about data coverages within the dataset
        /// </summary>
        public S100_DataCoverage[] DataCoverage { get; set; }

        /// <summary>
        ///     Any additional information
        /// </summary>
        public string? Comment { get; set; }

        /// <summary>
        ///     Identifies other layers with which this dataset is intented to be used or portrayed
        /// </summary>
        public string[] LayerID { get; set; }

        /// <summary>
        ///     Default language and character set used in the exchange catalogue
        /// </summary>
        public PT_Locale DefaultLocale { get; set; }

        /// <summary>
        ///     Other languages and character sets used in the exchange catalogue
        /// </summary>
        public PT_Locale[] OtherLocale { get; set; }

        /// <summary>
        ///     Identifier for metadata file
        /// </summary>
        public string MetadataFileIdentifier { get; set; }

        /// <summary>
        ///     Point of contact for metadata
        /// </summary>
        public CI_Responsibility MetadataPointOfContact { get; set; }

        /// <summary>
        ///     Date stamp for metadata
        /// </summary>
        public DateTime MetadataDateStamp { get; set; }

        /// <summary>
        ///     Language(s) in which the metadata is provided
        /// </summary>
        public string[] MetadataLanguage { get; set; }

        /// <summary>
        ///     S100_19115DatasetMetadata
        /// </summary>
        public S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }

        /// <summary>
        ///     Constructor
        /// </summary>
        public S100_V4_DatasetDiscoveryMetadata()
        {
            UpdateNumber = string.Empty;
            UpdateApplicationDate = DateTime.MinValue;
            OptimumDisplayScale = -1;
            MinimumDisplayScale = -1;
            MaximumDisplayScale = -1;

            FileName = string.Empty;
            FilePath = string.Empty;
            Description = string.Empty;
            DataProtection = null;
            ProtectionScheme = null;
            DigitalSignatureReference = new S100_DigitalSignatureReference();
            DigitalSignatureValue = new S100_DigitalSignatureValue();
            Copyright = string.Empty;
            Classification = null;
            HorizontalDatumReference = string.Empty;
            DataType = string.Empty;
            DataTypeVersion = string.Empty;
            LayerID = Array.Empty<string>();
            Purpose = null;
            NotForNavigation = null;
            SpecificUsage = null;
            EditionNumber = string.Empty;
            ProductSpecification = new S100_ProductSpecification();
            ProducingAgency = new CI_Responsibility();
            DataCoverage = Array.Empty<S100_DataCoverage>();
            Comment = null;
            DefaultLocale = new PT_Locale();
            OtherLocale = Array.Empty<PT_Locale>();
            MetadataFileIdentifier = string.Empty;
            MetadataPointOfContact = new CI_Responsibility();
            MetadataLanguage = new string[0];
            S100_19115DatasetMetadata = new S100_19115DatasetMetadata();

            NamespacePrefix = "S100XC";
            NamespaceUrl = "http://www.iho.int/s100/xc/5.2";
        }

        public override XmlSchema? GetSchema()
        {
            throw new NotImplementedException();
        }

        public override void ReadXml(XmlReader reader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Writes XML
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_DatasetDiscoveryMetadata", writer);
        }

        /// <summary>
        ///     Writes XML
        /// </summary>
        /// <param name="elementName"></param>
        /// <param name="writer"></param>
        /// <param name="createRootElement"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true)
        {
            if (createRootElement)
            {
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            //public string FileName { get; set; }
            writer.WriteStartElement(NamespacePrefix, "fileName", NamespaceUrl);
            if (String.IsNullOrEmpty(FileName) == false)
            {
                writer.WriteString(FileName);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string FilePath { get; set; }
            writer.WriteStartElement(NamespacePrefix, "filePath", NamespaceUrl);
            if (String.IsNullOrEmpty(FilePath) == false)
            {
                writer.WriteString(FilePath);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string Description { get; set; }
            if (String.IsNullOrEmpty(Description) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "description", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Description);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public bool? DataProtection { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dataProtection", NamespaceUrl);
            if (DataProtection != null)
            {
                writer.WriteString(DataProtection == true ? "true" : "false");
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public S100_ProtectionSchemeEnum? ProtectionScheme { get; set; }
            if (ProtectionScheme != null)
            {
                writer.WriteStartElement(NamespacePrefix, "protectionScheme", NamespaceUrl);
                writer.WriteString(ProtectionScheme.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }
            writer.WriteStartElement(NamespacePrefix, "digitalSignatureReference", NamespaceUrl);
            if (DigitalSignatureReference != null)
            {
                DigitalSignatureReference.NamespacePrefix = NamespacePrefix;
                DigitalSignatureReference.NamespaceUrl = NamespaceUrl;
                DigitalSignatureReference.WriteXml("", writer, false);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public S100_DigitalSignatureValue DigitalSignatureValue { get; set; }
            if (DigitalSignatureValue != null)
            {
                DigitalSignatureValue.NamespacePrefix = NamespacePrefix;
                DigitalSignatureValue.NamespaceUrl = NamespaceUrl;
                DigitalSignatureValue.WriteXml("digitalSignatureValue", writer);
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "digitalSignatureReference", NamespaceUrl);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public string? Copyright { get; set; }
            writer.WriteStartElement(NamespacePrefix, "copyright", NamespaceUrl);
            if (String.IsNullOrEmpty(Copyright) == false)
            {
                writer.WriteString(Copyright);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public MD_ClassificationCodeEnum? Classification { get; set; }
            if (Classification != null)
            {
                writer.WriteStartElement(NamespacePrefix, "classification", NamespaceUrl);
                writer.WriteAttributeString("gco", "isoType", "http://standards.iso.org/iso/19115/-3/gco/1.0", "mco:MD_ClassificationCode");

                writer.WriteStartElement("mco", "MD_ClassificationCode", "http://standards.iso.org/iso/19115/-3/mco/1.0");
                writer.WriteAttributeString("codeList", @"http://standards.iso.org/iso/19115/resources/Codelists/cat/codelists.xml@MD_ClassificationCode");
                writer.WriteAttributeString("codeListValue", Classification.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteString(Classification.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public S100_PurposeEnum? Purpose { get; set; }
            if (Purpose != null)
            {
                writer.WriteStartElement(NamespacePrefix, "purpose", NamespaceUrl);
                writer.WriteString(Purpose.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public bool? NotForNavigation { get; set; }
            writer.WriteStartElement(NamespacePrefix, "notForNavigation", NamespaceUrl);
            if (NotForNavigation != null)
            {
                writer.WriteString(NotForNavigation == true ? "true" : "false");
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public MD_Usage? SpecificUsage { get; set; }
            if (SpecificUsage != null)
            {
                writer.WriteStartElement(NamespacePrefix, "specificUsage", NamespaceUrl);
                SpecificUsage.NamespacePrefix = "mri";
                SpecificUsage.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                SpecificUsage.WriteXml(writer);
                writer.WriteEndElement();
            }

            //public string EditionNumber { get; set; }
            if (String.IsNullOrEmpty(EditionNumber) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "editionNumber", NamespaceUrl);
                writer.WriteString(EditionNumber);
                writer.WriteEndElement();
            }

            //public string UpdateNumber { get; set; }
            if (String.IsNullOrEmpty(UpdateNumber) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "updateNumber", NamespaceUrl);
                writer.WriteString(UpdateNumber);
                writer.WriteEndElement();
            }

            //public DateTime UpdateApplicationDate { get; set; }
            if (UpdateApplicationDate != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "updateApplicationDate", NamespaceUrl);
                writer.WriteString(UpdateApplicationDate.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();
            }

            //public DateTime IssueDate { get; set; }
            writer.WriteStartElement(NamespacePrefix, "issueDate", NamespaceUrl);
            if (IssueDate != DateTime.MinValue)
            {
                writer.WriteString(IssueDate.ToString("yyyy-MM-dd"));
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            if (IssueDate != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "issueTime", NamespaceUrl);
                writer.WriteString(IssueDate.ToString("HH:mm:ss"));
                writer.WriteEndElement();
            }

            //public S100_ProductSpecification ProductSpecification { get; set; }
            if (ProductSpecification != null)
            {
                ProductSpecification.NamespacePrefix = NamespacePrefix;
                ProductSpecification.NamespaceUrl = NamespaceUrl;
                ProductSpecification.WriteXml(writer);
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "productSpecification", NamespaceUrl);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public CI_Responsibility ProducingAgency { get; set; }
            writer.WriteStartElement(NamespacePrefix, "producingAgency", NamespaceUrl);
            if (ProducingAgency != null)
            {
                writer.WriteAttributeString("gco", "isoType", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "gmd:CI_ResponsibleParty");

                ProducingAgency.NamespacePrefix = "cit";
                ProducingAgency.NamespaceUrl = @"http://standards.iso.org/iso/19115/-3/cit/2.0";
                ProducingAgency.WriteXml(writer);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public int OptimumDisplayScale { get; set; }
            if (OptimumDisplayScale != -1)
            {
                writer.WriteStartElement(NamespacePrefix, "optimumDisplayScale", NamespaceUrl);
                writer.WriteString(OptimumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            //public int MaximumDisplayScale { get; set; }
            if (MaximumDisplayScale != -1)
            {
                writer.WriteStartElement(NamespacePrefix, "maximumDisplayScale", NamespaceUrl);
                writer.WriteString(MaximumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            //public int MinimumDisplayScale { get; set; }
            if (MinimumDisplayScale != -1)
            {
                writer.WriteStartElement(NamespacePrefix, "minimumDisplayScale", NamespaceUrl);
                writer.WriteString(MinimumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            //public string HorizontalDatumReference { get; set; }
            writer.WriteStartElement(NamespacePrefix, "horizontalDatumReference", NamespaceUrl);
            if (String.IsNullOrEmpty(HorizontalDatumReference) == false)
            {
                writer.WriteString(HorizontalDatumReference);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public int HorizontalDatumValue { get; set; }
            writer.WriteStartElement(NamespacePrefix, "horizontalDatumValue", NamespaceUrl);
            if (HorizontalDatumValue != int.MinValue)
            {
                writer.WriteString(HorizontalDatumValue.ToString());
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string? Epoch { get; set; }
            if (String.IsNullOrEmpty(Epoch) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "Epoch", NamespaceUrl);
                writer.WriteString(Epoch);
                writer.WriteEndElement();
            }

            //public S100_VerticalAndSoundingDatumEnum? VerticalDatum { get; set; }
            if (VerticalDatum != null)
            {
                writer.WriteStartElement(NamespacePrefix, "verticalDatum", NamespaceUrl);
                writer.WriteString(VerticalDatum.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public S100_VerticalAndSoundingDatumEnum? SoundingDatum { get; set; }
            if (SoundingDatum != null)
            {
                writer.WriteStartElement(NamespacePrefix, "soundingDatum", NamespaceUrl);
                writer.WriteString(SoundingDatum.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public string DataType { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dataType", NamespaceUrl);
            if (String.IsNullOrEmpty(DataType) == false)
            {
                writer.WriteString(DataType);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string DataTypeVersion { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dataTypeVersion", NamespaceUrl);
            if (String.IsNullOrEmpty(DataTypeVersion) == false)
            {
                writer.WriteString(DataTypeVersion);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public S100_DataCoverage[] DataCoverage { get; set; }
            if (DataCoverage != null && DataCoverage.Length > 0)
            {
                foreach (S100_DataCoverage dataCoverage in DataCoverage)
                {
                    dataCoverage.NamespacePrefix = NamespacePrefix;
                    dataCoverage.NamespaceUrl = NamespaceUrl;
                    dataCoverage.WriteXml("dataCoverage", writer);
                }
            }

            //public string? Comment { get; set; }
            if (String.IsNullOrEmpty(Comment) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "comment", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Comment);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public string[] LayerID { get; set; }
            if (LayerID != null && LayerID.Length > 0)
            {
                foreach (string layer in LayerID)
                {
                    writer.WriteStartElement(NamespacePrefix, "layerID", NamespaceUrl);
                    writer.WriteString(layer);
                    writer.WriteEndElement();
                }
            }

            //public PT_Locale DefaultLocale { get; set; }
            writer.WriteStartElement(NamespacePrefix, "defaultLocale", NamespaceUrl);
            if (DefaultLocale != null)
            {
                DefaultLocale.NamespacePrefix = "lan";
                DefaultLocale.NamespaceUrl = @"http://standards.iso.org/iso/19115/-3/lan/1.0";
                DefaultLocale.WriteXml(writer);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public PT_Locale[] OtherLocale { get; set; }
            if (OtherLocale != null && OtherLocale.Length > 0)
            {
                foreach (PT_Locale otherLocale in OtherLocale)
                {
                    writer.WriteStartElement(NamespacePrefix, "otherLocale", NamespaceUrl);
                    otherLocale.NamespacePrefix = "lan";
                    otherLocale.NamespaceUrl = @"http://standards.iso.org/iso/19115/-3/lan/1.0";

                    otherLocale.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public string MetadataFileIdentifier { get; set; }
            writer.WriteStartElement(NamespacePrefix, "metadataFileIdentifier", NamespaceUrl);
            if (String.IsNullOrEmpty(MetadataFileIdentifier) == false)
            {
                writer.WriteString(MetadataFileIdentifier);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public CI_Responsibility MetadataPointOfContact { get; set; }
            writer.WriteStartElement(NamespacePrefix, "metadataPointOfContact", NamespaceUrl);
            if (MetadataPointOfContact != null)
            {
                MetadataPointOfContact.NamespaceUrl = @"http://standards.iso.org/iso/19115/-3/cit/2.0";
                MetadataPointOfContact.NamespacePrefix = "cit";
                MetadataPointOfContact.WriteXml(writer);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public DateTime MetadataDateStamp { get; set; }
            writer.WriteStartElement(NamespacePrefix, "metadataDateStamp", NamespaceUrl);
            if (MetadataDateStamp != DateTime.MinValue)
            {
                writer.WriteString(MetadataDateStamp.ToString("yyyy-MM-dd"));
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string[] MetadataLanguage { get; set; }
            if (MetadataLanguage != null && MetadataLanguage.Length > 0)
            {
                foreach (var metadataLanguage in MetadataLanguage)
                {
                    writer.WriteStartElement(NamespacePrefix, "metadataLanguage", NamespaceUrl);
                    writer.WriteString(metadataLanguage);
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "metadataLanguage", NamespaceUrl);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }
            if (S100_19115DatasetMetadata != null)
            {
                S100_19115DatasetMetadata.NamespacePrefix = NamespacePrefix;
                S100_19115DatasetMetadata.NamespaceUrl = NamespaceUrl;
                S100_19115DatasetMetadata.WriteXml(writer);
            }

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string FileName { get; set; }
            if (attributes.ContainsKey($"{basePath}/FileName"))
            {
                FileName = attributes[$"{basePath}/FileName"];
            }

            //public string FilePath { get; set; }
            if (attributes.ContainsKey($"{basePath}/FilePath"))
            {
                FilePath = attributes[$"{basePath}/FilePath"];
            }

            //public string Description { get; set; }
            if (attributes.ContainsKey($"{basePath}/Description"))
            {
                Description = attributes[$"{basePath}/Description"];
            }

            //public bool? DataProtection { get; set; }
            if (attributes.ContainsKey($"{basePath}/DataProtection"))
            {
                if (bool.TryParse(attributes[$"{basePath}/DataProtection"], out bool dataProtection))
                {
                    DataProtection = dataProtection;
                }
                else
                {
                    DataProtection = (attributes[$"{basePath}/DataProtection"] ?? "0") == "1" ? true : false;
                }
            }

            //public S100_ProtectionScheme? ProtectionScheme { get; set; }
            if (attributes.ContainsKey($"{basePath}/ProtectionScheme"))
            {
                ProtectionScheme = Enum.Parse<S100_ProtectionSchemeEnum>(attributes[$"{basePath}/ProtectionScheme"], true);
            }

            //public S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }
            if (DigitalSignatureReference == null || DigitalSignatureReference.IsInitialized == false)
            {
                Dictionary<string, string>
                    digitalSignatureReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureReference/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                DigitalSignatureReference = new S100_DigitalSignatureReference();
                if (digitalSignatureReferenceAttributes.Count() > 0)
                {
                    DigitalSignatureReference.Parse($"{basePath}/DigitalSignatureReference", digitalSignatureReferenceAttributes);
                }
            }
            
            //public S100_DigitalSignatureValue? DigitalSignatureValue { get; set; }
            if (DigitalSignatureValue == null || DigitalSignatureValue.IsInitialized == false)
            {
                Dictionary<string, string>
                    digitalSignatureValueAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureValue/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (digitalSignatureValueAttributes.Count() > 0)
                {
                    DigitalSignatureValue = new S100_DigitalSignatureValue();
                    DigitalSignatureValue.Parse($"{basePath}/DigitalSignatureValue", digitalSignatureValueAttributes);
                }
            }

            //public string? Copyright { get; set; }
            if (attributes.ContainsKey($"{basePath}/Copyright"))
            {
                Copyright = attributes[$"{basePath}/Copyright"];
            }

            //public MD_ClassificationCodeEnum? Classification { get; set; }
            if (attributes.ContainsKey($"{basePath}/Classification"))
            {
                Classification = Enum.Parse<MD_ClassificationCodeEnum>(attributes[$"{basePath}/Classification"], true);
            }

            //public S100_PurposeEnum? Purpose { get; set; }
            if (attributes.ContainsKey($"{basePath}/Purpose"))
            {
                Purpose = Enum.Parse<S100_PurposeEnum>(attributes[$"{basePath}/Purpose"], true);
            }

            //public bool? NotForNavigation { get; set; }
            if (attributes.ContainsKey($"{basePath}/NotForNavigation"))
            {
                var notForNavigationValue = attributes[$"{basePath}/NotForNavigation"];
                if (bool.TryParse(notForNavigationValue, out bool notForNavigation))
                {
                    NotForNavigation = notForNavigation;
                }
                else
                {
                    NotForNavigation = notForNavigationValue == "1" ? true : false;
                }
            }

            //public MD_Usage? SpecificUsage { get; set; }
            if (SpecificUsage == null || SpecificUsage.IsInitialized == false)
            {
                Dictionary<string, string>
                    specificUsageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SpecificUsage/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (specificUsageAttributes.Count() > 0)
                {
                    SpecificUsage = new MD_Usage();
                    SpecificUsage.Parse($"{basePath}/SpecificUsage", specificUsageAttributes);
                }
            }

            //public string EditionNumber { get; set; }
            if (attributes.ContainsKey($"{basePath}/EditionNumber"))
            {
                EditionNumber = attributes[$"{basePath}/EditionNumber"];
            }

            //public string UpdateNumber { get; set; }
            if (attributes.ContainsKey($"{basePath}/UpdateNumber"))
            {
                UpdateNumber = attributes[$"{basePath}/UpdateNumber"];
            }

            //public DateTime UpdateApplicationDate { get; set; }
            if (attributes.ContainsKey($"{basePath}/UpdateApplicationDate"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/UpdateApplicationDate"], out DateTime updateApplicationDate))
                {
                    UpdateApplicationDate = updateApplicationDate;
                }
            }

            //public DateTime IssueDate { get; set; }
            if (attributes.ContainsKey($"{basePath}/IssueDate"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/IssueDate"], out DateTime issueDate))
                {
                    IssueDate = issueDate;
                }
            }

            //public S100_ProductSpecification ProductSpecification { get; set; }
            if (ProductSpecification.IsInitialized == false)
            {
                Dictionary<string, string>
                   productSpecificationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProductSpecification/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (productSpecificationAttributes.Count() > 0)
                {
                    ProductSpecification.Parse($"{basePath}/ProductSpecification", productSpecificationAttributes);
                }
            }

            //public CI_Responsibility ProducingAgency { get; set; }
            if (ProducingAgency.IsInitialized == false)
            {
                Dictionary<string, string>
                   producingAgencyAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProducingAgency/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (producingAgencyAttributes.Count() > 0)
                {
                    ProducingAgency.Parse($"{basePath}/ProducingAgency", producingAgencyAttributes);
                }
            }

            //public int OptimumDisplayScale { get; set; }
            if (attributes.ContainsKey($"{basePath}/OptimumDisplayScale"))
            {
                if (int.TryParse(attributes[$"{basePath}/OptimumDisplayScale"], out int optimumDisplayScale))
                {
                    OptimumDisplayScale = optimumDisplayScale;
                }
            }

            //public int MaximumDisplayScale { get; set; }
            if (attributes.ContainsKey($"{basePath}/MaximumDisplayScale"))
            {
                if (int.TryParse(attributes[$"{basePath}/MaximumDisplayScale"], out int maximumDisplayScale))
                {
                    MaximumDisplayScale = maximumDisplayScale;
                }
            }

            //public int MinimumDisplayScale { get; set; }
            if (attributes.ContainsKey($"{basePath}/MinimumDisplayScale"))
            {
                if (int.TryParse(attributes[$"{basePath}/MinimumDisplayScale"], out int minimumDisplayScale))
                {
                    MinimumDisplayScale = minimumDisplayScale;
                }
            }

            //public string HorizontalDatumReference { get; set; }
            if (attributes.ContainsKey($"{basePath}/HorizontalDatumReference"))
            {
                HorizontalDatumReference = attributes[$"{basePath}/HorizontalDatumReference"];
            }

            //public int HorizontalDatumValue { get; set; }
            if (attributes.ContainsKey($"{basePath}/HorizontalDatumValue"))
            {
                if (int.TryParse(attributes[$"{basePath}/HorizontalDatumValue"], out int horizontalDatumValue))
                {
                    HorizontalDatumValue = horizontalDatumValue;
                }
            }

            //public string? Epoch { get; set; }
            if (attributes.ContainsKey($"{basePath}/Epoch"))
            {
                Epoch = attributes[$"{basePath}/Epoch"];
            }

            //public S100_VerticalAndSoundingDatum? VerticalDatum { get; set; }
            if (attributes.ContainsKey($"{basePath}/VerticalDatum"))
            {
                VerticalDatum = Enum.Parse<S100_VerticalAndSoundingDatumEnum>(attributes[$"{basePath}/VerticalDatum"], true);
            }

            //public S100_VerticalAndSoundingDatum? SoundingDatum { get; set; }
            if (attributes.ContainsKey($"{basePath}/SoundingDatum"))
            {
                SoundingDatum = Enum.Parse<S100_VerticalAndSoundingDatumEnum>(attributes[$"{basePath}/SoundingDatum"], true);
            }

            //public string DataType { get; set; }
            if (attributes.ContainsKey($"{basePath}/DataType"))
            {
                DataType = attributes[$"{basePath}/DataType"];
            }

            //public string DataTypeVersion { get; set; }
            if (attributes.ContainsKey($"{basePath}/DataTypeVersion"))
            {
                DataTypeVersion = attributes[$"{basePath}/DataTypeVersion"];
            }

            //public S100_DataCoverage[] DataCoverage { get; set; }
            Dictionary<string, string>
                dataCoverageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DataCoverage[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (dataCoverageAttributes != null && dataCoverageAttributes.Count() > 0)
            {
                short i = 0;
                var localDataCoverages = DataCoverage.ToList();
                do
                {
                    dataCoverageAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/DataCoverage[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (dataCoverageAttributes != null && dataCoverageAttributes.Count() > 0)
                    {
                        var dataCoverage = new S100_DataCoverage();
                        dataCoverage.Parse($"{basePath}/DataCoverage[{i}]", dataCoverageAttributes);

                        localDataCoverages.Add(dataCoverage);
                    }

                    i++;
                }
                while (dataCoverageAttributes != null && dataCoverageAttributes.Count() > 0);
                DataCoverage = localDataCoverages.ToArray();
            }

            //public string? Comment { get; set; }
            if (attributes.ContainsKey($"{basePath}/Comment"))
            {
                Comment = attributes[$"{basePath}/Comment"];
            }

            //public string[] LayerID { get; set; }
            Dictionary<string, string>
                layerAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/LayerID[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (layerAttributes != null && layerAttributes.Count() > 0)
            {
                short i = 0;
                string layerIdValue = string.Empty;
                var localLayerId = LayerID.ToList();
                do
                {
                    if (layerAttributes.ContainsKey($"{basePath}/LayerID[{i}]"))
                    {
                        layerIdValue =
                            layerAttributes.Where(itm => itm.Key.Contains($"{basePath}/LayerID[{i}]"))?.First().Value ?? "";

                        if (String.IsNullOrEmpty(layerIdValue) == false)
                        {
                            localLayerId.Add(layerIdValue);
                        }

                        i++;
                    }
                }
                while (layerAttributes.ContainsKey($"{basePath}/LayerID[{i}]"));
                LayerID = localLayerId.ToArray();
            }

            //public PT_Locale DefaultLocale { get; set; }
            if (DefaultLocale.IsInitialized == false)
            {
                Dictionary<string, string>
                  defaultLocaleAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DefaultLocale/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (defaultLocaleAttributes.Count() > 0)
                {
                    DefaultLocale.Parse($"{basePath}/DefaultLocale", defaultLocaleAttributes);
                }
            }

            //public PT_Locale[] OtherLocale { get; set; }
            Dictionary<string, string>
               otherLocaleAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherLocale[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (otherLocaleAttributes != null && otherLocaleAttributes.Count() > 0)
            {
                short i = 0;
                var localOtherLocale = OtherLocale.ToList();
                do
                {
                    otherLocaleAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherLocale[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (otherLocaleAttributes != null && otherLocaleAttributes.Count() > 0)
                    {
                        var otherLocale = new PT_Locale();
                        otherLocale.Parse($"{basePath}/OtherLocale[{i}]", otherLocaleAttributes);

                        localOtherLocale.Add(otherLocale);
                    }

                    i++;
                }
                while (otherLocaleAttributes != null && otherLocaleAttributes.Count() > 0);
                OtherLocale = localOtherLocale.ToArray();
            }

            //public string MetadataFileIdentifier { get; set; }
            if (attributes.ContainsKey($"{basePath}/MetadataFileIdentifier"))
            {
                MetadataFileIdentifier = attributes[$"{basePath}/MetadataFileIdentifier"];
            }

            //public CI_Responsibility MetadataPointOfContact { get; set; }
            if (MetadataPointOfContact.IsInitialized == false)
            {
                Dictionary<string, string>
                  metadataPointOfContactAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataPointOfContact/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (metadataPointOfContactAttributes.Count() > 0)
                {
                    MetadataPointOfContact.Parse($"{basePath}/MetadataPointOfContact", metadataPointOfContactAttributes);
                }
            }

            //public DateTime MetadataDateStamp { get; set; }
            if (attributes.ContainsKey($"{basePath}/MetadataDateStamp"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/MetadataDateStamp"], out DateTime metadataDateStamp))
                {
                    MetadataDateStamp = metadataDateStamp;
                }
            }

            //public string[] MetadataLanguage { get; set; }
            Dictionary<string, string>
               metadataLanguageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataLanguage[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (metadataLanguageAttributes != null && metadataLanguageAttributes.Count() > 0)
            {
                string metadataLanguageValue = string.Empty;
                short i = 0;
                var localMetadataLanguage = MetadataLanguage.ToList();
                do
                {
                    if (metadataLanguageAttributes.ContainsKey($"{basePath}/MetadataLanguage[{i}]"))
                    {
                        metadataLanguageValue =
                            metadataLanguageAttributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataLanguage[{i}]"))?.First().Value ?? "";

                        if (String.IsNullOrEmpty(metadataLanguageValue) == false)
                        {
                            localMetadataLanguage.Add(metadataLanguageValue);
                        }

                        i++;
                    }
                }
                while (metadataLanguageAttributes.ContainsKey($"{basePath}/MetadataLanguage[{i}]"));
                MetadataLanguage = localMetadataLanguage.ToArray();
            }

            //public S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }
            if (S100_19115DatasetMetadata.IsInitialized == false)
            {
                Dictionary<string, string>
                  s100_19115DatasetMetadataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/S100_19115DatasetMetadata/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (s100_19115DatasetMetadataAttributes.Count() > 0)
                {
                    S100_19115DatasetMetadata.Parse($"{basePath}/S100_19115DatasetMetadata", s100_19115DatasetMetadataAttributes);
                }
            }

            IsInitialized = true;
        }
    }
}
