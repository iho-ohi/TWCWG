using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class S100_V5_DatasetDiscoveryMetadata : XmlAssist, IS100_V5_DatasetDiscoveryMetadata
    {
        /// <summary>
        ///     Dataset file name
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        ///     Short description giving the area or location covered by the dataset
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        ///     Dataset ID expressed as a Marine Resource Name
        /// </summary>
        public string DatasetID { get; set; }

        /// <summary>
        ///     Indicates if the resource is compressed
        /// </summary>
        public bool? CompressionFlag { get; set; }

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
        public S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }

        /// <summary>
        ///     Indicates if the dataset is copyrighted
        /// </summary>
        public bool? Copyright { get; set; }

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
        ///     Reference back to the datasetID
        /// </summary>
        public string ReferenceID { get; set; }

        /// <summary>
        ///     Date on which the data was made available by the data producer
        /// </summary>
        public DateTime IssueDate { get; set; }

        /// <summary>
        ///     The extent of the dataset limits
        /// </summary>
        public EX_GeographicBoundingBox? BoundingBox { get; set; }

        /// <summary>
        ///     Specification of the temporal extent of the dataset
        /// </summary>
        public S100_TemporalExtent? TemporalExtent { get; set; }

        /// <summary>
        ///     The product specification used to create this dataset
        /// </summary>
        public S100_ProductSpecification ProductSpecification { get; set; }

        /// <summary>
        ///     Agency responsible for producing the data
        /// </summary>
        public CI_Responsibility ProducingAgency { get; set; }
        
        /// <summary>
        ///     The official IHO Producer Code from S-62
        /// </summary>
        public string ProducerCode { get; set; }

        /// <summary>
        ///     The encoding format of the dataset
        /// </summary>
        public string EncodingFormat { get; set; }

        /// <summary>
        ///     Provides information about data coverages within the dataset
        /// </summary>
        public S100_DataCoverage[] DataCoverage { get; set; }

        /// <summary>
        ///     Any additional information
        /// </summary>
        public string? Comment { get; set; }

        /// <summary>
        ///     Default language and character set used in the exchange catalogue
        /// </summary>
        public PT_Locale DefaultLocale { get; set; }

        /// <summary>
        ///     Other languages and character sets used in the exchange catalogue
        /// </summary>
        public PT_Locale[] OtherLocale { get; set; }

        /// <summary>
        ///     Point of contact for metadata
        /// </summary>
        public CI_Responsibility MetadataPointOfContact { get; set; }

        /// <summary>
        ///     Date stamp for metadata
        /// </summary>
        public DateTime MetadataDateStamp { get; set; }

        /// <summary>
        ///     If a data file is cancelled is it replaced by another data file
        /// </summary>
        public bool? ReplacedData { get; set; }

        /// <summary>
        ///     Cell name
        /// </summary>
        public string[] DataReplacement { get; set; }

        /// <summary>
        ///     Classification of intended navigation purpose (for Catalogue indexing purposes)
        /// </summary>
        public S100_NavigationPurposeEnum[] NavigationPurpose { get; set; }

        /// <summary>
        ///     Information about the frequency of resource updates, and the scope of those updates
        /// </summary>
        public MD_MaintenanceInformation? ResourceMaintenance { get; set; }

        /// <summary>
        ///     S100_19115DatasetMetadata
        /// </summary>
        public S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }

        /// <summary>
        ///     Constructor
        /// </summary>
        public S100_V5_DatasetDiscoveryMetadata()
        {
            DatasetID = string.Empty;
            CompressionFlag = null;
            BoundingBox = null;
            TemporalExtent = null;
            ProducerCode = string.Empty;
            EncodingFormat = string.Empty;
            ReplacedData = null;
            DataReplacement = Array.Empty<string>();
            NavigationPurpose = Array.Empty<S100_NavigationPurposeEnum>();
            ResourceMaintenance = null;
            UpdateNumber = string.Empty;
            UpdateApplicationDate = DateTime.MinValue;
            ReferenceID = string.Empty;

            FileName = string.Empty;
            Description = string.Empty;
            DataProtection = null;
            ProtectionScheme = null;
            DigitalSignatureReference = new S100_DigitalSignatureReference();
            DigitalSignatureValue = Array.Empty<S100_DigitalSignatureValue>();
            Copyright = null;
            Classification = null;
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
            MetadataPointOfContact = new CI_Responsibility();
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
            if (!String.IsNullOrEmpty(FileName))
            {
                writer.WriteString(FileName);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string Description { get; set; }
            if (!String.IsNullOrEmpty(Description))
            {
                writer.WriteStartElement(NamespacePrefix, "description", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Description);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public string DatasetID { get; set; }
            writer.WriteStartElement(NamespacePrefix, "datasetID", NamespaceUrl);
            if (!String.IsNullOrEmpty(DatasetID))
            {
                writer.WriteString(DatasetID);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public bool? CompressionFlag { get; set; }
            writer.WriteStartElement(NamespacePrefix, "compressionFlag", NamespaceUrl);
            if (CompressionFlag != null)
            {
                writer.WriteString(CompressionFlag == true ? "true" : "false");
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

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
            if (ProtectionScheme != null && DataProtection != null && (bool)DataProtection)
            {
                writer.WriteStartElement(NamespacePrefix, "protectionScheme", NamespaceUrl);
                writer.WriteString(ProtectionScheme.ToString()?.LastPart(".").Capitalize());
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

            //public S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }
            if (DigitalSignatureValue != null && DigitalSignatureValue.Length > 0)
            {
                short i = 1;
                foreach (S100_DigitalSignatureValue digitalSignatureValue in DigitalSignatureValue)
                {
                    digitalSignatureValue.NamespacePrefix = NamespacePrefix;
                    digitalSignatureValue.NamespaceUrl = NamespaceUrl;

                    if (digitalSignatureValue.SignatureOnData != null)
                    {
                        digitalSignatureValue.SignatureOnData.Id = $"sig_{i++}"; // create unique signatures in the scope of this instance
                    }

                    digitalSignatureValue.WriteXml("digitalSignatureValue", writer);
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "digitalSignatureReference", NamespaceUrl);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public bool? Copyright { get; set; }
            writer.WriteStartElement(NamespacePrefix, "copyright", NamespaceUrl);
            if (Copyright != null)
            {
                writer.WriteString(Copyright == true ? "true" : "false");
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
                writer.WriteAttributeString("codeList", @"http://standards.iso.org/iso/19115/resources/Codelists/cat/codelists.xml#MD_ClassificationCode");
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
            if (!String.IsNullOrEmpty(EditionNumber))
            {
                writer.WriteStartElement(NamespacePrefix, "editionNumber", NamespaceUrl);
                writer.WriteString(EditionNumber);
                writer.WriteEndElement();
            }

            //public string UpdateNumber { get; set; }
            //if (String.IsNullOrEmpty(UpdateNumber) == false)
            //{
            //    writer.WriteStartElement(NamespacePrefix, "updateNumber", NamespaceUrl);
            //    writer.WriteString(UpdateNumber);
            //    writer.WriteEndElement();
            //}

            //public DateTime UpdateApplicationDate { get; set; }
            //if (UpdateApplicationDate != DateTime.MinValue)
            //{
            //    writer.WriteStartElement(NamespacePrefix, "updateApplicationDate", NamespaceUrl);
            //    writer.WriteString(UpdateApplicationDate.ToString("yyyy-MM-dd"));
            //    writer.WriteEndElement();
            //}

            //public string ReferenceID { get; set; }
            //if (String.IsNullOrEmpty(ReferenceID) == false)
            //{
            //    writer.WriteStartElement(NamespacePrefix, "referenceID", NamespaceUrl);
            //    writer.WriteString(ReferenceID);
            //    writer.WriteEndElement();
            //}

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
                writer.WriteString(IssueDate.ToUniversalTime().ToString("HH:mm:ssZ"));
                writer.WriteEndElement();
            }

            //public EX_GeographicBoundingBox? BoundingBox { get; set; }
            if (BoundingBox != null)
            {
                BoundingBox.NamespacePrefix = "gex";
                BoundingBox.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/gex/1.0";
                BoundingBox.WriteXml("boundingBox", writer);
            }

            //public S100_TemporalExtent? TemporalExtent { get; set; }
            if (TemporalExtent != null)
            {
                TemporalExtent.NamespacePrefix = NamespacePrefix;
                TemporalExtent.NamespaceUrl = NamespaceUrl;
                TemporalExtent.WriteXml("temporalExtent", writer);
            }

            //public S100_ProductSpecification ProductSpecification { get; set; }
            if (ProductSpecification != null)
            {
                ProductSpecification.NamespacePrefix = NamespacePrefix;
                ProductSpecification.NamespaceUrl = NamespaceUrl;
                ProductSpecification.WriteXml("productSpecification", writer);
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
                ProducingAgency.NamespacePrefix = "cit";
                ProducingAgency.NamespaceUrl = @"http://standards.iso.org/iso/19115/-3/cit/2.0";
                ProducingAgency.WriteXml(writer);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string ProducerCode { get; set; }
            if (!String.IsNullOrEmpty(ProducerCode))
            {
                writer.WriteStartElement(NamespacePrefix, "producerCode", NamespaceUrl);
                writer.WriteString(ProducerCode);
                writer.WriteEndElement();
            }

            //public string EncodingFormat { get; set; }
            writer.WriteStartElement(NamespacePrefix, "encodingFormat", NamespaceUrl);
            if (!String.IsNullOrEmpty(EncodingFormat))
            {
                writer.WriteString(EncodingFormat);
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
            if (!String.IsNullOrEmpty(Comment))
            {
                writer.WriteStartElement(NamespacePrefix, "comment", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Comment);
                writer.WriteEndElement();
                writer.WriteEndElement();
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

            //public CI_Responsibility MetadataPointOfContact { get; set; }
            // in V4 the field was mandatory. It does exist in V5 but it isn't mandatory. To be compliant the field has been made mandatory!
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
            // in V4 the field was mandatory. It does exist in V5 but it isn't mandatory. To be compliant the field has been made mandatory!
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

            //public bool? ReplacedData { get; set; }
            if (ReplacedData != null)
            {
                writer.WriteStartElement(NamespacePrefix, "replacedData", NamespaceUrl);
                writer.WriteString(ReplacedData == true ? "true" : "false");
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }

            //public string[] DataReplacement { get; set; }
            if (DataReplacement != null && DataReplacement.Length > 0)
            {
                foreach (var dataReplacement in DataReplacement)
                {
                    writer.WriteStartElement(NamespacePrefix, "dataReplacement", NamespaceUrl);
                    writer.WriteString(dataReplacement);
                    writer.WriteEndElement();
                }
            }

            //public S100_NavigationPurposeEnum[] NavigationPurpose { get; set; }
            if (NavigationPurpose != null && NavigationPurpose.Length > 0)
            {
                foreach (S100_NavigationPurposeEnum navigationPurpose in NavigationPurpose)
                {
                    writer.WriteStartElement(NamespacePrefix, "navigationPurpose", NamespaceUrl);
                    writer.WriteString(navigationPurpose.ToString().LastPart(".").ToCamelCase());
                    writer.WriteEndElement();
                }
            }

            //public MD_MaintenanceInformation? ResourceMaintenance { get; set; }
            //if (ResourceMaintenance != null)
            //{
            //    ResourceMaintenance.NamespacePrefix = NamespacePrefix;
            //    ResourceMaintenance.NamespaceUrl = NamespaceUrl;
            //    ResourceMaintenance.WriteXml(writer);
            //}

            //public S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }
            //if (S100_19115DatasetMetadata != null)
            //{
            //    S100_19115DatasetMetadata.NamespacePrefix = NamespacePrefix;
            //    S100_19115DatasetMetadata.NamespaceUrl = NamespaceUrl;
            //    S100_19115DatasetMetadata.WriteXml(writer);
            //}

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

            //public string Description { get; set; }
            if (attributes.ContainsKey($"{basePath}/Description"))
            {
                Description = attributes[$"{basePath}/Description"];
            }

            //public string DatasetID { get; set; }
            if (attributes.ContainsKey($"{basePath}/DatasetID"))
            {
                DatasetID = attributes[$"{basePath}/DatasetID"];
            }

            //public bool? CompressionFlag { get; set; }
            if (attributes.ContainsKey($"{basePath}/CompressionFlag"))
            {
                if (bool.TryParse(attributes[$"{basePath}/CompressionFlag"], out bool compressionFlag))
                {
                    CompressionFlag = compressionFlag;
                }
                else
                {
                    CompressionFlag = (attributes[$"{basePath}/CompressionFlag"] ?? "0") == "1";
                }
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
                    DataProtection = (attributes[$"{basePath}/DataProtection"] ?? "0") == "1";
                }
            }

            //public S100_ProtectionScheme? ProtectionScheme { get; set; }
            if (attributes.ContainsKey($"{basePath}/ProtectionScheme"))
            {
                ProtectionScheme = Enum.Parse<S100_ProtectionSchemeEnum>(attributes[$"{basePath}/ProtectionScheme"].Capitalize(), true);
            }

            //public S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }
            if (DigitalSignatureReference == null || !DigitalSignatureReference.IsInitialized)
            {
                Dictionary<string, string>
                    digitalSignatureReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureReference/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                DigitalSignatureReference = new S100_DigitalSignatureReference();
                if (digitalSignatureReferenceAttributes.Count > 0)
                {
                    DigitalSignatureReference.Parse($"{basePath}/DigitalSignatureReference", digitalSignatureReferenceAttributes);
                }
            }

            //public S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }
            Dictionary<string, string>
               digitalSignatureValueAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureValue[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (digitalSignatureValueAttributes != null && digitalSignatureValueAttributes.Count > 0)
            {
                short i = 0;
                var localDigitalSignatureValues = DigitalSignatureValue.ToList();

                do
                {
                    digitalSignatureValueAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureValue[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (digitalSignatureValueAttributes != null && digitalSignatureValueAttributes.Count > 0)
                    {
                        var digitalSignatureValue = new S100_DigitalSignatureValue();
                        digitalSignatureValue.Parse($"{basePath}/DigitalSignatureValue[{i}]", digitalSignatureValueAttributes);

                        localDigitalSignatureValues.Add(digitalSignatureValue);
                    }

                    i++;
                }
                while (digitalSignatureValueAttributes != null && digitalSignatureValueAttributes.Count > 0);

                DigitalSignatureValue = localDigitalSignatureValues.ToArray();
            }
            else
            {
                digitalSignatureValueAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureValue/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (digitalSignatureValueAttributes.Count > 0)
                {
                    var digitalSignatureValue = new S100_DigitalSignatureValue();
                    digitalSignatureValue.Parse($"{basePath}/DigitalSignatureValue", digitalSignatureValueAttributes);

                    var localDigitalSignatureValues = DigitalSignatureValue.ToList();
                    localDigitalSignatureValues.Add(digitalSignatureValue);
                    DigitalSignatureValue = localDigitalSignatureValues.ToArray();
                }
            }

            //public bool? Copyright { get; set; }
            if (attributes.ContainsKey($"{basePath}/Copyright"))
            {
                if (bool.TryParse(attributes[$"{basePath}/Copyright"], out bool copyright))
                {
                    Copyright = copyright;
                }
                else
                {
                    Copyright = (attributes[$"{basePath}/Copyright"] ?? "0") == "1";
                }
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
                    NotForNavigation = notForNavigationValue == "1";
                }
            }

            //public MD_Usage? SpecificUsage { get; set; }
            if (SpecificUsage == null || !SpecificUsage.IsInitialized)
            {
                Dictionary<string, string>
                    specificUsageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SpecificUsage/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (specificUsageAttributes.Count > 0)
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
                UpdateApplicationDate = attributes[$"{basePath}/UpdateApplicationDate"].ToDateTime();
            }

            //public string ReferenceID { get; set; }
            if (attributes.ContainsKey($"{basePath}/ReferenceID"))
            {
                ReferenceID = attributes[$"{basePath}/ReferenceID"];
            }

            //public DateTime IssueDate { get; set; }
            if (attributes.ContainsKey($"{basePath}/IssueDate"))
            {
                IssueDate = attributes[$"{basePath}/IssueDate"].ToDateTime();
            }

            //public EX_GeographicBoundingBox? BoundingBox { get; set; }
            if (BoundingBox == null || !BoundingBox.IsInitialized)
            {
                Dictionary<string, string>
                   boundingBoxAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/BoundingBox/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (boundingBoxAttributes.Count > 0)
                {
                    BoundingBox = new EX_GeographicBoundingBox();
                    BoundingBox.Parse($"{basePath}/BoundingBox", boundingBoxAttributes);
                }
            }

            //public S100_TemporalExtent? TemporalExtent { get; set; }
            if (TemporalExtent == null || !TemporalExtent.IsInitialized)
            {
                Dictionary<string, string>
                   temporalExtentAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/TemporalExtent/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (temporalExtentAttributes.Count > 0)
                {
                    TemporalExtent = new S100_TemporalExtent();
                    TemporalExtent.Parse($"{basePath}/TemporalExtent", temporalExtentAttributes);
                }
            }

            //public S100_ProductSpecification ProductSpecification { get; set; }
            if (!ProductSpecification.IsInitialized)
            {
                Dictionary<string, string>
                   productSpecificationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProductSpecification/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (productSpecificationAttributes.Count > 0)
                {
                    ProductSpecification.Parse($"{basePath}/ProductSpecification", productSpecificationAttributes);
                }
            }

            //public CI_Responsibility ProducingAgency { get; set; }
            if (!ProducingAgency.IsInitialized)
            {
                Dictionary<string, string>
                   producingAgencyAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProducingAgency/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (producingAgencyAttributes.Count > 0)
                {
                    ProducingAgency.Parse($"{basePath}/ProducingAgency", producingAgencyAttributes);
                }
            }

            //public string ProducerCode { get; set; }
            if (attributes.ContainsKey($"{basePath}/ProducerCode"))
            {
                ProducerCode = attributes[$"{basePath}/ProducerCode"];
            }

            //public string EncodingFormat { get; set; }
            if (attributes.ContainsKey($"{basePath}/EncodingFormat"))
            {
                EncodingFormat = attributes[$"{basePath}/EncodingFormat"];
            }

            //public S100_DataCoverage[] DataCoverage { get; set; }
            Dictionary<string, string>
                dataCoverageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DataCoverage[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (dataCoverageAttributes != null && dataCoverageAttributes.Count > 0)
            {
                short i = 0;
                var localDataCoverages = DataCoverage.ToList();
                do
                {
                    dataCoverageAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/DataCoverage[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (dataCoverageAttributes != null && dataCoverageAttributes.Count > 0)
                    {
                        var dataCoverage = new S100_DataCoverage();
                        dataCoverage.Parse($"{basePath}/DataCoverage[{i}]", dataCoverageAttributes);

                        localDataCoverages.Add(dataCoverage);
                    }

                    i++;
                }
                while (dataCoverageAttributes != null && dataCoverageAttributes.Count > 0);
                DataCoverage = localDataCoverages.ToArray();
            }
            else
            {
                dataCoverageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DataCoverage/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (dataCoverageAttributes.Count > 0)
                {
                    var dataCoverage = new S100_DataCoverage();
                    dataCoverage.Parse($"{basePath}/DataCoverage", dataCoverageAttributes);

                    var localDataCoverages = DataCoverage.ToList();
                    localDataCoverages.Add(dataCoverage);
                    DataCoverage = localDataCoverages.ToArray();
                }
            }

            //public string? Comment { get; set; }
            if (attributes.ContainsKey($"{basePath}/Comment"))
            {
                Comment = attributes[$"{basePath}/Comment"];
            }

            //public PT_Locale DefaultLocale { get; set; }
            if (!DefaultLocale.IsInitialized)
            {
                Dictionary<string, string>
                  defaultLocaleAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DefaultLocale/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (defaultLocaleAttributes.Count > 0)
                {
                    DefaultLocale.Parse($"{basePath}/DefaultLocale", defaultLocaleAttributes);
                }
            }

            //public PT_Locale[] OtherLocale { get; set; }
            Dictionary<string, string>
               otherLocaleAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherLocale[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (otherLocaleAttributes != null && otherLocaleAttributes.Count > 0)
            {
                short i = 0;
                var localOtherLocale = OtherLocale.ToList();
                do
                {
                    otherLocaleAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherLocale[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (otherLocaleAttributes != null && otherLocaleAttributes.Count > 0)
                    {
                        var otherLocale = new PT_Locale();
                        otherLocale.Parse($"{basePath}/OtherLocale[{i}]", otherLocaleAttributes);

                        localOtherLocale.Add(otherLocale);
                    }

                    i++;
                }
                while (otherLocaleAttributes != null && otherLocaleAttributes.Count > 0);
                OtherLocale = localOtherLocale.ToArray();
            }
            else
            {
                otherLocaleAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherLocale/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (otherLocaleAttributes.Count > 0)
                {
                    var otherLocale = new PT_Locale();
                    otherLocale.Parse($"{basePath}/OtherLocale", otherLocaleAttributes);

                    var localOtherLocale = OtherLocale.ToList();
                    localOtherLocale.Add(otherLocale);
                    OtherLocale = localOtherLocale.ToArray();

                }
            }

            //public CI_Responsibility MetadataPointOfContact { get; set; }
            if (!MetadataPointOfContact.IsInitialized)
            {
                Dictionary<string, string>
                  metadataPointOfContactAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataPointOfContact/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (metadataPointOfContactAttributes.Count > 0)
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

            //public bool? ReplacedData { get; set; }
            if (attributes.ContainsKey($"{basePath}/ReplacedData"))
            {
                if (bool.TryParse(attributes[$"{basePath}/ReplacedData"], out bool replacedData))
                {
                    ReplacedData = replacedData;
                }
                else
                {
                    ReplacedData = (attributes[$"{basePath}/ReplacedData"] ?? "0") == "1";
                }
            }

            //public string[] DataReplacement { get; set; }
            Dictionary<string, string>
                dataReplacementAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DataReplacement[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (dataReplacementAttributes != null && dataReplacementAttributes.Count > 0)
            {
                short i = 0;
                string dataReplacementValue = string.Empty;
                var localDataReplacement = DataReplacement.ToList();
                do
                {
                    if (dataReplacementAttributes.ContainsKey($"{basePath}/DataReplacement[{i}]"))
                    {
                        dataReplacementValue =
                            dataReplacementAttributes.Where(itm => itm.Key.Contains($"{basePath}/DataReplacement[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(dataReplacementValue))
                        {
                            localDataReplacement.Add(dataReplacementValue);
                        }

                        i++;
                    }
                }
                while (dataReplacementAttributes.ContainsKey($"{basePath}/DataReplacement[{i}]"));
                DataReplacement = localDataReplacement.ToArray();
            }
            else
            {
                dataReplacementAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DataReplacement/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (dataReplacementAttributes.Count > 0)
                {
                    var dataReplacementValue =
                           dataReplacementAttributes.Where(itm => itm.Key.Contains($"{basePath}/DataReplacement"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(dataReplacementValue))
                    {
                        var localDataReplacement = DataReplacement.ToList();
                        localDataReplacement.Add(dataReplacementValue);
                        DataReplacement = localDataReplacement.ToArray();
                    }
                }
            }

            //public S100_NavigationPurposeEnum[] NavigationPurpose { get; set; }
            Dictionary<string, string>
                navigationPurposeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/NavigationPurpose[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (navigationPurposeAttributes != null && navigationPurposeAttributes.Count > 0)
            {
                short i = 0;
                string navigationPurposeValue = string.Empty;
                var localNavigationPurpose = NavigationPurpose.ToList();

                do
                {
                    if (navigationPurposeAttributes.ContainsKey($"{basePath}/NavigationPurpose[{i}]"))
                    {
                        navigationPurposeValue =
                            navigationPurposeAttributes.Where(itm => itm.Key.Contains($"{basePath}/NavigationPurpose[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(navigationPurposeValue))
                        {
                            var navigationPurposeValueEnum = Enum.Parse<S100_NavigationPurposeEnum>(navigationPurposeValue, true);
                            localNavigationPurpose.Add(navigationPurposeValueEnum);
                        }

                        i++;
                    }
                }
                while (navigationPurposeAttributes.ContainsKey($"{basePath}/NavigationPurpose[{i}]"));

                NavigationPurpose = localNavigationPurpose.ToArray();
            }
            else
            {
                navigationPurposeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/NavigationPurpose/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (navigationPurposeAttributes.Count > 0)
                {
                    var navigationPurposeValue =
                            navigationPurposeAttributes.Where(itm => itm.Key.Contains($"{basePath}/NavigationPurpose"))?.First().Value ?? "";
                    if (!String.IsNullOrEmpty(navigationPurposeValue))
                    {
                        var navigationPurposeValueEnum = Enum.Parse<S100_NavigationPurposeEnum>(navigationPurposeValue, true);
                        var localNavigationPurpose = NavigationPurpose.ToList();
                        localNavigationPurpose.Add(navigationPurposeValueEnum);
                        NavigationPurpose = localNavigationPurpose.ToArray();
                    }
                }
            }

            //public MD_MaintenanceInformation? ResourceMaintenance { get; set; }
            if (ResourceMaintenance == null || !ResourceMaintenance.IsInitialized)
            {
                Dictionary<string, string>
                  resourceMaintenanceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ResourceMaintenance/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (resourceMaintenanceAttributes.Count > 0)
                {
                    ResourceMaintenance = new MD_MaintenanceInformation();
                    ResourceMaintenance.Parse($"{basePath}/ResourceMaintenance", resourceMaintenanceAttributes);
                }
            }

            //public S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }
            if (!S100_19115DatasetMetadata.IsInitialized)
            {
                Dictionary<string, string>
                  s100_19115DatasetMetadataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/S100_19115DatasetMetadata/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (s100_19115DatasetMetadataAttributes.Count > 0)
                {
                    S100_19115DatasetMetadata.Parse($"{basePath}/S100_19115DatasetMetadata", s100_19115DatasetMetadataAttributes);
                }
            }

            IsInitialized = true; 
        }
    }
}
