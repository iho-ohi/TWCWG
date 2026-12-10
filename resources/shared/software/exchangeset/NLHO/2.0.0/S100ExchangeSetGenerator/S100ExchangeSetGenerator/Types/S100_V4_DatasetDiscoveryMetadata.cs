using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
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
            DataCoverage = [];
            Comment = null;
            DefaultLocale = new PT_Locale();
            OtherLocale = [];
            MetadataFileIdentifier = string.Empty;
            MetadataPointOfContact = new CI_Responsibility();
            MetadataLanguage = new string[0];
            S100_19115DatasetMetadata = new S100_19115DatasetMetadata();

            NamespacePrefix = "S100XC";
            NamespaceUri = "http://www.iho.int/s100/xc/5.2";
        }

        public override XmlSchema? GetSchema() => null;

        /// <summary>
        ///     Method loads data into the exchangeset from an XML exchangset datacontainer
        /// </summary>
        /// <param name="node">Exchangeset loaded in a Xml Document</param>
        /// <param name="xmlNamespaceManager"></param>
        /// <returns>true if succesful</returns>

        public override bool LoadDataIntoTemplateNode(ref XmlNode node, XmlNamespaceManager xmlNamespaceManager)
        {
            ArgumentNullException.ThrowIfNull(node);

            var fileNameNode = node.SelectSingleNode("FileName", xmlNamespaceManager);
            if (fileNameNode != null && !String.IsNullOrEmpty(FileName))
            {
                fileNameNode.InnerText = FileName;
            }

            var filePathNode = node.SelectSingleNode("FilePath", xmlNamespaceManager);
            if (filePathNode != null && !String.IsNullOrEmpty(FilePath))
            {
                filePathNode.InnerText = FilePath;
            }

            var descriptionNode = node.SelectSingleNode("Description", xmlNamespaceManager);
            if (descriptionNode != null && !String.IsNullOrEmpty(Description))
            {
                descriptionNode.InnerText = Description;
            }

            var dataProtectionNode = node.SelectSingleNode("DataProtection", xmlNamespaceManager);
            if (dataProtectionNode != null && DataProtection != null)
            {
                dataProtectionNode.InnerText = (bool)DataProtection ? "true" : "false";
            }

            var protectionSchemeNode = node.SelectSingleNode("ProtectionScheme", xmlNamespaceManager);
            if (protectionSchemeNode != null && !String.IsNullOrEmpty(ProtectionScheme.ToString()))
            {
                protectionSchemeNode.InnerText = ProtectionScheme.ToString() ?? "";
            }

            var digitalSignatureReferenceNode = node.SelectSingleNode("DigitalSignatureReference", xmlNamespaceManager);
            if (digitalSignatureReferenceNode != null && DigitalSignatureReference != null)
            {
                DigitalSignatureReference.LoadDataIntoTemplateNode(ref digitalSignatureReferenceNode, xmlNamespaceManager);
            }

            var digitalSignatureValueNode = node.SelectSingleNode("DigitalSignatureValue", xmlNamespaceManager);
            if (digitalSignatureValueNode != null && DigitalSignatureValue != null)
            {
                DigitalSignatureValue.LoadDataIntoTemplateNode(ref digitalSignatureValueNode, xmlNamespaceManager);
            }

            var copyrightNode = node.SelectSingleNode("Copyright", xmlNamespaceManager);
            if (copyrightNode != null && Copyright != null)
            {
                copyrightNode.InnerText = Copyright;
            }

            var classificationNode = node.SelectSingleNode("Classification", xmlNamespaceManager);
            if (classificationNode != null && !String.IsNullOrEmpty(Classification.ToString()))
            {
                classificationNode.InnerText = Classification.ToString() ?? "";
            }

            var purposeNode = node.SelectSingleNode("Purpose", xmlNamespaceManager);
            if (purposeNode != null && !String.IsNullOrEmpty(Purpose.ToString()))
            {
                purposeNode.InnerText = Purpose.ToString() ?? "";
            }

            var notForNavigationNode = node.SelectSingleNode("NotForNavigation", xmlNamespaceManager);
            if (notForNavigationNode != null && NotForNavigation != null)
            {
                notForNavigationNode.InnerText = (bool)NotForNavigation ? "true" : "false";
            }

            var specificUsageNode = node.SelectSingleNode("SpecificUsage", xmlNamespaceManager);
            if (specificUsageNode != null && SpecificUsage != null)
            {
                SpecificUsage.LoadDataIntoTemplateNode(ref specificUsageNode, xmlNamespaceManager);
            }

            var editionNumberNode = node.SelectSingleNode("EditionNumber", xmlNamespaceManager);
            if (editionNumberNode != null && !String.IsNullOrEmpty(EditionNumber))
            {
                editionNumberNode.InnerText = EditionNumber;
            }

            var updateNumberNode = node.SelectSingleNode("UpdateNumber", xmlNamespaceManager);
            if (updateNumberNode != null && !String.IsNullOrEmpty(UpdateNumber))
            {
                updateNumberNode.InnerText = UpdateNumber;
            }

            var updateApplicationDateNode = node.SelectSingleNode("UpdateApplicationDate", xmlNamespaceManager);
            if (updateApplicationDateNode != null && UpdateApplicationDate != DateTime.MinValue)
            {
                updateApplicationDateNode.InnerText = UpdateApplicationDate.ToString("yyyy-MM-dd");
            }

            var issueDateNode = node.SelectSingleNode("IssueDate", xmlNamespaceManager);
            if (issueDateNode != null && IssueDate != DateTime.MinValue)
            {
                if (IssueDate.Hour == 0 && IssueDate.Minute == 0 && IssueDate.Second == 0)
                {
                    issueDateNode.InnerText = IssueDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    issueDateNode.InnerText = IssueDate.ToString("yyyy-MM-dd HH:mm:ss");
                }
            }

            var productSpecificationNode = node.SelectSingleNode("ProductSpecification", xmlNamespaceManager);
            if (productSpecificationNode != null && ProductSpecification != null)
            {
                ProductSpecification.LoadDataIntoTemplateNode(ref productSpecificationNode, xmlNamespaceManager);
            }

            var producingAgencyNode = node.SelectSingleNode("ProducingAgency", xmlNamespaceManager);
            if (producingAgencyNode != null && ProducingAgency != null)
            {
                ProducingAgency.LoadDataIntoTemplateNode(ref producingAgencyNode, xmlNamespaceManager);
            }

            var optimumDisplayScaleNode = node.SelectSingleNode("OptimumDisplayScale", xmlNamespaceManager);
            if (optimumDisplayScaleNode != null)
            {
                optimumDisplayScaleNode.InnerText = OptimumDisplayScale.ToString() ?? "";
            }

            var maximumDisplayScaleNode = node.SelectSingleNode("MaximumDisplayScale", xmlNamespaceManager);
            if (maximumDisplayScaleNode != null)
            {
                maximumDisplayScaleNode.InnerText = MaximumDisplayScale.ToString() ?? "";
            }

            var minimumDisplayScaleNode = node.SelectSingleNode("MinimumDisplayScale", xmlNamespaceManager);
            if (minimumDisplayScaleNode != null )
            {
                minimumDisplayScaleNode.InnerText = MinimumDisplayScale.ToString() ?? "";
            }

            var horizontalDatumReferenceNode = node.SelectSingleNode("HorizontalDatumReference", xmlNamespaceManager);
            if (horizontalDatumReferenceNode != null && !String.IsNullOrEmpty(HorizontalDatumReference))
            {
                horizontalDatumReferenceNode.InnerText = HorizontalDatumReference;
            }

            var horizontalDatumValueNode = node.SelectSingleNode("HorizontalDatumValue", xmlNamespaceManager);
            if (horizontalDatumValueNode != null)
            {
                horizontalDatumValueNode.InnerText = HorizontalDatumValue.ToString();
            }

            var epochNode = node.SelectSingleNode("Epoch", xmlNamespaceManager);
            if (epochNode != null && !String.IsNullOrEmpty(Epoch))
            {
                epochNode.InnerText = Epoch ?? "";
            }

            var verticalDatum = node.SelectSingleNode("VerticalDatum", xmlNamespaceManager);
            if (verticalDatum != null && VerticalDatum != null)
            {
                verticalDatum.InnerText = VerticalDatum.ToString() ?? "";
            }

            var soundingDatumNode = node.SelectSingleNode("SoundingDatum", xmlNamespaceManager);
            if (soundingDatumNode != null && SoundingDatum != null)
            {
                soundingDatumNode.InnerText = SoundingDatum.ToString() ?? "";
            }

            var dataTypeNode = node.SelectSingleNode("DataType", xmlNamespaceManager);
            if (dataTypeNode != null && !String.IsNullOrEmpty(DataType))
            {
                dataTypeNode.InnerText = DataType;
            }

            var dataTypeVersionNode = node.SelectSingleNode("DataTypeVersion", xmlNamespaceManager);
            if (dataTypeVersionNode != null && !String.IsNullOrEmpty(DataTypeVersion))
            {
                dataTypeVersionNode.InnerText = DataTypeVersion;
            }

            var dataCoverageNode = node.SelectSingleNode("DataCoverage", xmlNamespaceManager);
            if (dataCoverageNode != null && DataCoverage != null && DataCoverage.Length > 0 && dataCoverageNode.ParentNode != null)
            {
                bool first = true;
                foreach (var dataCoverage in DataCoverage)
                {
                    if (!first)
                    {
                        XmlNode tempNode = dataCoverageNode.CloneNode(true);
                        dataCoverage.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        dataCoverageNode.ParentNode?.InsertAfter(tempNode, dataCoverageNode);
                    }
                    else
                    {
                        dataCoverage.LoadDataIntoTemplateNode(ref dataCoverageNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var commentNode = node.SelectSingleNode("Comment", xmlNamespaceManager);
            if (commentNode != null && !String.IsNullOrEmpty(Comment))
            {
                commentNode.InnerText = Comment;
            }

            var layerIDNode = node.SelectSingleNode("LayerID", xmlNamespaceManager);
            if (layerIDNode != null && LayerID != null && LayerID.Length > 0 && layerIDNode.ParentNode != null) 
            {
                bool first = true;
                foreach (var layerIDItem in LayerID)
                {
                    if (!first)
                    {
                        var tempNode = layerIDNode.CloneNode(true);
                        tempNode.InnerText = layerIDItem;
                        layerIDNode.ParentNode?.InsertAfter(tempNode, layerIDNode);
                    }
                    else
                    {
                        layerIDNode.InnerText = layerIDItem;
                        first = false;
                    }
                }
            }

            var defaultLocaleNode = node.SelectSingleNode("DefaultLocale", xmlNamespaceManager);
            if (defaultLocaleNode != null && DefaultLocale != null)
            {
                DefaultLocale.LoadDataIntoTemplateNode(ref defaultLocaleNode, xmlNamespaceManager);
            }

            var otherLocaleNode = node.SelectSingleNode("OtherLocale", xmlNamespaceManager);
            if (otherLocaleNode != null && OtherLocale != null && OtherLocale.Length > 0 && otherLocaleNode.ParentNode != null)
            {
                bool first = true;
                foreach (var locale in OtherLocale)
                {
                    if (!first)
                    {
                        XmlNode tempNode = otherLocaleNode.CloneNode(true);
                        locale.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        otherLocaleNode.ParentNode?.InsertAfter(tempNode, otherLocaleNode);
                    }
                    else
                    {
                        locale.LoadDataIntoTemplateNode(ref otherLocaleNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var metadataFileIdentifierNode = node.SelectSingleNode("MetadataFileIdentifier", xmlNamespaceManager);
            if (metadataFileIdentifierNode != null && !String.IsNullOrEmpty(MetadataFileIdentifier))
            {
                metadataFileIdentifierNode.InnerText = MetadataFileIdentifier;
            }

            var metadataPointOfContactNode = node.SelectSingleNode("MetadataPointOfContact", xmlNamespaceManager);
            if (metadataPointOfContactNode != null && MetadataPointOfContact != null)
            {
                MetadataPointOfContact.LoadDataIntoTemplateNode(ref metadataPointOfContactNode, xmlNamespaceManager);
            }

            var metadataDateStampNode = node.SelectSingleNode("MetadataDateStamp", xmlNamespaceManager);
            if (metadataDateStampNode != null && MetadataDateStamp != DateTime.MinValue)
            {
                metadataDateStampNode.InnerText = MetadataDateStamp.ToString("yyyy-MM-dd");
            }

            var metadataLanguageNode = node.SelectSingleNode("MetadataLanguage", xmlNamespaceManager);
            if (metadataLanguageNode != null && MetadataLanguage != null && MetadataLanguage.Length > 0 && metadataLanguageNode.ParentNode != null)
            {
                bool first = true;
                foreach (var metadataLanguageItem in MetadataLanguage)
                {
                    if (!first)
                    {
                        var tempNode = metadataLanguageNode.CloneNode(true);
                        tempNode.InnerText = metadataLanguageItem;
                        metadataLanguageNode.ParentNode?.InsertAfter(tempNode, metadataLanguageNode);
                    }
                    else
                    {
                        metadataLanguageNode.InnerText = metadataLanguageItem;
                        first = false;
                    }
                }
            }

            var s100_19115DatasetMetadataNode = node.SelectSingleNode("S100_19115DatasetMetadata", xmlNamespaceManager);
            if (s100_19115DatasetMetadataNode != null && S100_19115DatasetMetadata != null)
            {
                S100_19115DatasetMetadata.LoadDataIntoTemplateNode(ref s100_19115DatasetMetadataNode, xmlNamespaceManager);
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void ReadXml(XmlReader reader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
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
            DataCoverage = [];
            Comment = null;
            DefaultLocale = new PT_Locale();
            OtherLocale = [];
            MetadataFileIdentifier = string.Empty;
            MetadataPointOfContact = new CI_Responsibility();
            MetadataLanguage = new string[0];
            S100_19115DatasetMetadata = new S100_19115DatasetMetadata();

            NamespacePrefix = "S100XC";
            NamespaceUri = "http://www.iho.int/s100/xc/5.2";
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            //public string FileName { get; set; }
            writer.WriteStartElement(NamespacePrefix, "fileName", NamespaceUri);
            if (!String.IsNullOrEmpty(FileName))
            {
                writer.WriteString(FileName);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string FilePath { get; set; }
            writer.WriteStartElement(NamespacePrefix, "filePath", NamespaceUri);
            if (!String.IsNullOrEmpty(FilePath))
            {
                writer.WriteString(FilePath);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string Description { get; set; }
            if (!String.IsNullOrEmpty(Description))
            {
                writer.WriteStartElement(NamespacePrefix, "description", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Description);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public bool? DataProtection { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dataProtection", NamespaceUri);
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
                writer.WriteStartElement(NamespacePrefix, "protectionScheme", NamespaceUri);
                writer.WriteString(ProtectionScheme.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }
            writer.WriteStartElement(NamespacePrefix, "digitalSignatureReference", NamespaceUri);
            if (DigitalSignatureReference != null)
            {
                DigitalSignatureReference.NamespacePrefix = NamespacePrefix;
                DigitalSignatureReference.NamespaceUri = NamespaceUri;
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
                DigitalSignatureValue.NamespaceUri = NamespaceUri;
                DigitalSignatureValue.WriteXml("digitalSignatureValue", writer);
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "digitalSignatureReference", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public string? Copyright { get; set; }
            writer.WriteStartElement(NamespacePrefix, "copyright", NamespaceUri);
            if (!String.IsNullOrEmpty(Copyright))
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
                writer.WriteStartElement(NamespacePrefix, "classification", NamespaceUri);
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
                writer.WriteStartElement(NamespacePrefix, "purpose", NamespaceUri);
                writer.WriteString(Purpose.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public bool? NotForNavigation { get; set; }
            writer.WriteStartElement(NamespacePrefix, "notForNavigation", NamespaceUri);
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
                writer.WriteStartElement(NamespacePrefix, "specificUsage", NamespaceUri);
                SpecificUsage.NamespacePrefix = "mri";
                SpecificUsage.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                SpecificUsage.WriteXml(writer);
                writer.WriteEndElement();
            }

            //public string EditionNumber { get; set; }
            if (!String.IsNullOrEmpty(EditionNumber))
            {
                writer.WriteStartElement(NamespacePrefix, "editionNumber", NamespaceUri);
                writer.WriteString(EditionNumber);
                writer.WriteEndElement();
            }

            //public string UpdateNumber { get; set; }
            if (!String.IsNullOrEmpty(UpdateNumber))
            {
                writer.WriteStartElement(NamespacePrefix, "updateNumber", NamespaceUri);
                writer.WriteString(UpdateNumber);
                writer.WriteEndElement();
            }

            //public DateTime UpdateApplicationDate { get; set; }
            if (UpdateApplicationDate != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "updateApplicationDate", NamespaceUri);
                writer.WriteString(UpdateApplicationDate.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();
            }

            //public DateTime IssueDate { get; set; }
            writer.WriteStartElement(NamespacePrefix, "issueDate", NamespaceUri);
            if (IssueDate != DateTime.MinValue)
            {
                writer.WriteString(IssueDate.ToString("yyyy-MM-dd"));
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            if (IssueDate.Hour != 0 && IssueDate.Minute != 0 && IssueDate.Second != 0)
            {
                writer.WriteStartElement(NamespacePrefix, "issueTime", NamespaceUri);
                writer.WriteString(IssueDate.ToString("HH:mm:ssZ"));
                writer.WriteEndElement();
            }

            //public S100_ProductSpecification ProductSpecification { get; set; }
            if (ProductSpecification != null)
            {
                ProductSpecification.NamespacePrefix = NamespacePrefix;
                ProductSpecification.NamespaceUri = NamespaceUri;
                ProductSpecification.WriteXml(writer);
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "productSpecification", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public CI_Responsibility ProducingAgency { get; set; }
            writer.WriteStartElement(NamespacePrefix, "producingAgency", NamespaceUri);
            if (ProducingAgency != null)
            {
                writer.WriteAttributeString("gco", "isoType", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "gmd:CI_ResponsibleParty");

                ProducingAgency.NamespacePrefix = "cit";
                ProducingAgency.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/cit/2.0";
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
                writer.WriteStartElement(NamespacePrefix, "optimumDisplayScale", NamespaceUri);
                writer.WriteString(OptimumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            //public int MaximumDisplayScale { get; set; }
            if (MaximumDisplayScale != -1)
            {
                writer.WriteStartElement(NamespacePrefix, "maximumDisplayScale", NamespaceUri);
                writer.WriteString(MaximumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            //public int MinimumDisplayScale { get; set; }
            if (MinimumDisplayScale != -1)
            {
                writer.WriteStartElement(NamespacePrefix, "minimumDisplayScale", NamespaceUri);
                writer.WriteString(MinimumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            //public string HorizontalDatumReference { get; set; }
            writer.WriteStartElement(NamespacePrefix, "horizontalDatumReference", NamespaceUri);
            if (!String.IsNullOrEmpty(HorizontalDatumReference))
            {
                writer.WriteString(HorizontalDatumReference);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public int HorizontalDatumValue { get; set; }
            writer.WriteStartElement(NamespacePrefix, "horizontalDatumValue", NamespaceUri);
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
                writer.WriteStartElement(NamespacePrefix, "Epoch", NamespaceUri);
                writer.WriteString(Epoch);
                writer.WriteEndElement();
            }

            //public S100_VerticalAndSoundingDatumEnum? VerticalDatum { get; set; }
            if (VerticalDatum != null)
            {
                writer.WriteStartElement(NamespacePrefix, "verticalDatum", NamespaceUri);
                writer.WriteString(VerticalDatum.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public S100_VerticalAndSoundingDatumEnum? SoundingDatum { get; set; }
            if (SoundingDatum != null)
            {
                writer.WriteStartElement(NamespacePrefix, "soundingDatum", NamespaceUri);
                writer.WriteString(SoundingDatum.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public string DataType { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dataType", NamespaceUri);
            if (!String.IsNullOrEmpty(DataType))
            {
                writer.WriteString(DataType);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string DataTypeVersion { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dataTypeVersion", NamespaceUri);
            if (!String.IsNullOrEmpty(DataTypeVersion))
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
                    dataCoverage.NamespaceUri = NamespaceUri;
                    dataCoverage.WriteXml("dataCoverage", writer);
                }
            }

            //public string? Comment { get; set; }
            if (String.IsNullOrEmpty(Comment) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "comment", NamespaceUri);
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
                    writer.WriteStartElement(NamespacePrefix, "layerID", NamespaceUri);
                    writer.WriteString(layer);
                    writer.WriteEndElement();
                }
            }

            //public PT_Locale DefaultLocale { get; set; }
            writer.WriteStartElement(NamespacePrefix, "defaultLocale", NamespaceUri);
            if (DefaultLocale != null)
            {
                DefaultLocale.NamespacePrefix = "lan";
                DefaultLocale.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/lan/1.0";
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
                    writer.WriteStartElement(NamespacePrefix, "otherLocale", NamespaceUri);
                    otherLocale.NamespacePrefix = "lan";
                    otherLocale.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/lan/1.0";

                    otherLocale.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public string MetadataFileIdentifier { get; set; }
            writer.WriteStartElement(NamespacePrefix, "metadataFileIdentifier", NamespaceUri);
            if (!String.IsNullOrEmpty(MetadataFileIdentifier))
            {
                writer.WriteString(MetadataFileIdentifier);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public CI_Responsibility MetadataPointOfContact { get; set; }
            writer.WriteStartElement(NamespacePrefix, "metadataPointOfContact", NamespaceUri);
            if (MetadataPointOfContact != null)
            {
                MetadataPointOfContact.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/cit/2.0";
                MetadataPointOfContact.NamespacePrefix = "cit";
                MetadataPointOfContact.WriteXml(writer);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public DateTime MetadataDateStamp { get; set; }
            writer.WriteStartElement(NamespacePrefix, "metadataDateStamp", NamespaceUri);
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
                    writer.WriteStartElement(NamespacePrefix, "metadataLanguage", NamespaceUri);
                    writer.WriteString(metadataLanguage);
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "metadataLanguage", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }
            if (S100_19115DatasetMetadata != null)
            {
                S100_19115DatasetMetadata.NamespacePrefix = NamespacePrefix;
                S100_19115DatasetMetadata.NamespaceUri = NamespaceUri;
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
                    DataProtection = (attributes[$"{basePath}/DataProtection"] ?? "0") == "1";
                }
            }

            //public S100_ProtectionScheme? ProtectionScheme { get; set; }
            if (attributes.ContainsKey($"{basePath}/ProtectionScheme") && !String.IsNullOrEmpty(attributes[$"{basePath}/ProtectionScheme"]))
            {
                ProtectionScheme = Enum.Parse<S100_ProtectionSchemeEnum>(attributes[$"{basePath}/ProtectionScheme"], true);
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
            
            //public S100_DigitalSignatureValue? DigitalSignatureValue { get; set; }
            if (DigitalSignatureValue == null || !DigitalSignatureValue.IsInitialized)
            {
                Dictionary<string, string>
                    digitalSignatureValueAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureValue/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (digitalSignatureValueAttributes.Count > 0)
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
            if (attributes.ContainsKey($"{basePath}/Classification") && !String.IsNullOrEmpty(attributes[$"{basePath}/Classification"]))
            {
                Classification = Enum.Parse<MD_ClassificationCodeEnum>(attributes[$"{basePath}/Classification"], true);
            }

            //public S100_PurposeEnum? Purpose { get; set; }
            if (attributes.ContainsKey($"{basePath}/Purpose") && !String.IsNullOrEmpty(attributes[$"{basePath}/Purpose"]))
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

                if (productSpecificationAttributes.Count > 0)
                {
                    ProductSpecification.Parse($"{basePath}/ProductSpecification", productSpecificationAttributes);
                }
            }

            //public CI_Responsibility ProducingAgency { get; set; }
            if (ProducingAgency.IsInitialized == false)
            {
                Dictionary<string, string>
                   producingAgencyAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProducingAgency/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (producingAgencyAttributes.Count > 0)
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
            if (attributes.ContainsKey($"{basePath}/VerticalDatum") && !String.IsNullOrEmpty(attributes[$"{basePath}/VerticalDatum"]))
            {
                VerticalDatum = Enum.Parse<S100_VerticalAndSoundingDatumEnum>(attributes[$"{basePath}/VerticalDatum"], true);
            }

            //public S100_VerticalAndSoundingDatum? SoundingDatum { get; set; }
            if (attributes.ContainsKey($"{basePath}/SoundingDatum") && !String.IsNullOrEmpty(attributes[$"{basePath}/SoundingDatum"]))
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

            if (dataCoverageAttributes != null && dataCoverageAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    dataCoverageAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/DataCoverage[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (dataCoverageAttributes != null && dataCoverageAttributes.Count > 0)
                    {
                        if (DataCoverage.Length > i)
                        {
                            DataCoverage[i].Parse($"{basePath}/DataCoverage[{i}]", dataCoverageAttributes);
                        }
                        else
                        {
                            var dataCoverage = new S100_DataCoverage();
                            dataCoverage.Parse($"{basePath}/DataCoverage[{i}]", dataCoverageAttributes);

                            var localDataCoverages = DataCoverage.ToList();
                            localDataCoverages.Add(dataCoverage);
                            DataCoverage = localDataCoverages.ToArray();
                        }
                    }

                    i++;
                }
                while (dataCoverageAttributes != null && dataCoverageAttributes.Count > 0);
            }

            //public string? Comment { get; set; }
            if (attributes.ContainsKey($"{basePath}/Comment"))
            {
                Comment = attributes[$"{basePath}/Comment"];
            }

            //public string[] LayerID { get; set; }
            Dictionary<string, string>
                layerAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/LayerID[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (layerAttributes != null && layerAttributes.Count > 0)
            {
                short i = 0;
                string layerIdValue = string.Empty;
                do
                {
                    if (layerAttributes.ContainsKey($"{basePath}/LayerID[{i}]"))
                    {
                        layerIdValue =
                            layerAttributes.Where(itm => itm.Key.Contains($"{basePath}/LayerID[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(layerIdValue))
                        {
                            if (LayerID.Length > i)
                            {
                                LayerID[i] = layerIdValue;
                            }
                            else
                            {
                                var localLayerId = LayerID.ToList();
                                localLayerId.Add(layerIdValue);
                                LayerID = localLayerId.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (layerAttributes.ContainsKey($"{basePath}/LayerID[{i}]"));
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
                do
                {
                    otherLocaleAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherLocale[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (otherLocaleAttributes != null && otherLocaleAttributes.Count > 0)
                    {
                        if (OtherLocale.Length > i)
                        {
                            OtherLocale[i].Parse($"{basePath}/OtherLocale[{i}]", otherLocaleAttributes);
                        }
                        else
                        {
                            var otherLocale = new PT_Locale();
                            otherLocale.Parse($"{basePath}/OtherLocale[{i}]", otherLocaleAttributes);

                            var localOtherLocale = OtherLocale.ToList();
                            localOtherLocale.Add(otherLocale);
                            OtherLocale = localOtherLocale.ToArray();
                        }
                    }

                    i++;
                }
                while (otherLocaleAttributes != null && otherLocaleAttributes.Count > 0);
            }

            //public string MetadataFileIdentifier { get; set; }
            if (attributes.ContainsKey($"{basePath}/MetadataFileIdentifier"))
            {
                MetadataFileIdentifier = attributes[$"{basePath}/MetadataFileIdentifier"];
            }

            //public CI_Responsibility MetadataPointOfContact { get; set; }
            if (!MetadataPointOfContact.IsInitialized)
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

            if (metadataLanguageAttributes != null && metadataLanguageAttributes.Count > 0)
            {
                string metadataLanguageValue = string.Empty;
                short i = 0;
                do
                {
                    if (metadataLanguageAttributes.ContainsKey($"{basePath}/MetadataLanguage[{i}]"))
                    {
                        metadataLanguageValue =
                            metadataLanguageAttributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataLanguage[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(metadataLanguageValue))
                        {
                            if (MetadataLanguage.Length > i)
                            {
                                MetadataLanguage[i] = metadataLanguageValue;
                            }
                            else
                            {
                                var localMetadataLanguage = MetadataLanguage.ToList();
                                localMetadataLanguage.Add(metadataLanguageValue);
                                MetadataLanguage = localMetadataLanguage.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (metadataLanguageAttributes.ContainsKey($"{basePath}/MetadataLanguage[{i}]"));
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
