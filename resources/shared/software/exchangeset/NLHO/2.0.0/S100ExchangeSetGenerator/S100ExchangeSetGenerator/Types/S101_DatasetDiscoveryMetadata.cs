using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Exceptions;
using S100ExchangeSetGenerator.Interface;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class S101_DatasetDiscoveryMetadata : S100_V5_DatasetDiscoveryMetadata, IS101_DatasetDiscoveryMetadata
    {
        /// <summary>
        ///     Dataset file name
        /// </summary>
        public new string FileName { get; set; }

        /// <summary>
        ///     Short description giving the area or location covered by the dataset
        /// </summary>
        public new string Description { get; set; }

        /// <summary>
        ///     Dataset ID expressed as a Marine Resource Name
        /// </summary>
        public new string DatasetID { get; set; }

        /// <summary>
        ///     Indicates if the resource is compressed
        /// </summary>
        public new bool? CompressionFlag { get; set; }

        /// <summary>
        ///     Indicates if the data is encrypted
        /// </summary>
        public new bool? DataProtection { get; set; }

        /// <summary>
        ///     Specification of the method used for data protection
        /// </summary>
        public new S100_ProtectionSchemeEnum? ProtectionScheme { get; set; }

        /// <summary>
        ///     Digital signature of the file
        /// </summary>
        public new S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }

        /// <summary>
        ///     Value derived from the digital signature
        /// </summary>
        public new S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }

        /// <summary>
        ///     Indicates if the dataset is copyrighted
        /// </summary>
        public new bool? Copyright { get; set; }

        /// <summary>
        ///     Indicates the security classification of the dataset
        /// </summary>
        public new MD_ClassificationCodeEnum? Classification { get; set; }

        /// <summary>
        ///     The purpose for which the dataset has been issued
        /// </summary>
        public new S100_PurposeEnum? Purpose { get; set; }

        /// <summary>
        ///     True if not to be used for navigation
        /// </summary>
        public new bool? NotForNavigation { get; set; }

        /// <summary>
        ///     The use for which this dataset is intented
        /// </summary>
        public new MD_Usage? SpecificUsage { get; set; }

        /// <summary>
        ///     The edition number of the dataset
        /// </summary>
        public new string EditionNumber { get; set; }

        /// <summary>
        ///     Update number assigned to the dataset and increased by one for each subsequent update
        /// </summary>
        public new string UpdateNumber { get; set; }

        /// <summary>
        ///     The date is only used for the base cell files (that is new data set, re-issue and new edition), 
        ///     not update cells All updates dated on or before this date must have been applied by the producer
        /// </summary>
        public new DateTime UpdateApplicationDate { get; set; }

        /// <summary>
        ///     Reference back to the datasetID
        /// </summary>
        public new string ReferenceID { get; set; }

        /// <summary>
        ///     Date on which the data was made available by the data producer
        /// </summary>
        public new DateTime IssueDate { get; set; }

        /// <summary>
        ///     The extent of the dataset limits
        /// </summary>
        public new EX_GeographicBoundingBox? BoundingBox { get; set; }

        /// <summary>
        ///     Specification of the temporal extent of the dataset
        /// </summary>
        public new S100_TemporalExtent? TemporalExtent { get; set; }

        /// <summary>
        ///     The product specification used to create this dataset
        /// </summary>
        public new S100_ProductSpecification ProductSpecification { get; set; }

        /// <summary>
        ///     Agency responsible for producing the data
        /// </summary>
        public new CI_Responsibility ProducingAgency { get; set; }

        /// <summary>
        ///     The official IHO Producer Code from S-62
        /// </summary>
        public new string ProducerCode { get; set; }

        /// <summary>
        ///     The encoding format of the dataset
        /// </summary>
        public new string EncodingFormat { get; set; }

        /// <summary>
        ///     Provides information about data coverages within the dataset
        /// </summary>
        public new S101_DataCoverage[] DataCoverage { get; set; }

        /// <summary>
        ///     Any additional information
        /// </summary>
        public new string? Comment { get; set; }

        /// <summary>
        ///     Default language and character set used in the exchange catalogue
        /// </summary>
        public new PT_Locale DefaultLocale { get; set; }

        /// <summary>
        ///     Other languages and character sets used in the exchange catalogue
        /// </summary>
        public new PT_Locale[] OtherLocale { get; set; }

        /// <summary>
        ///     Point of contact for metadata
        /// </summary>
        public new CI_Responsibility MetadataPointOfContact { get; set; }

        /// <summary>
        ///     Date stamp for metadata
        /// </summary>
        public new DateTime MetadataDateStamp { get; set; }

        /// <summary>
        ///     If a data file is cancelled is it replaced by another data file
        /// </summary>
        public new bool? ReplacedData { get; set; }

        /// <summary>
        ///     Cell name
        /// </summary>
        public new string[] DataReplacement { get; set; }

        /// <summary>
        ///     Classification of intended navigation purpose (for Catalogue indexing purposes)
        /// </summary>
        public new S100_NavigationPurposeEnum[] NavigationPurpose { get; set; }

        /// <summary>
        ///     Information about the frequency of resource updates, and the scope of those updates
        /// </summary>
        public new MD_MaintenanceInformation? ResourceMaintenance { get; set; }

        /// <summary>
        ///     S100_19115DatasetMetadata
        /// </summary>
        public new S100_19115DatasetMetadata S100_19115DatasetMetadata { get; set; }

        /// <summary>
        ///     Constructor
        /// </summary>
        public S101_DatasetDiscoveryMetadata()
        {
            DatasetID = string.Empty;
            CompressionFlag = null;
            BoundingBox = null;
            TemporalExtent = null;
            ProducerCode = string.Empty;
            EncodingFormat = "HDF5"; // is static in S-104!
            ReplacedData = null;
            DataReplacement = [];
            NavigationPurpose = [];
            ResourceMaintenance = null;

            FileName = string.Empty;
            Description = string.Empty;
            DataProtection = null;
            ProtectionScheme = null;
            DigitalSignatureReference = new S100_DigitalSignatureReference();
            DigitalSignatureValue = [];
            Copyright = null;
            Classification = null;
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
            MetadataPointOfContact = new CI_Responsibility();
            S100_19115DatasetMetadata = new S100_19115DatasetMetadata();
            UpdateNumber = string.Empty;
            ReferenceID = string.Empty;
            NamespacePrefix = "S100XC";
            NamespaceUri = "http://www.iho.int/s100/xc/5.2";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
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

            var descriptionNode = node.SelectSingleNode("Description", xmlNamespaceManager);
            if (descriptionNode != null && !String.IsNullOrEmpty(Description))
            {
                descriptionNode.InnerText = Description;
            }

            var datasetIDNode = node.SelectSingleNode("DatasetID", xmlNamespaceManager);
            if (datasetIDNode != null && !string.IsNullOrEmpty(DatasetID))
            {
                datasetIDNode.InnerText = DatasetID;
            }

            var compressionFlagNode = node.SelectSingleNode("CompressionFlag", xmlNamespaceManager);
            if (compressionFlagNode != null && CompressionFlag != null)
            {
                compressionFlagNode.InnerText = (bool)CompressionFlag ? "true" : "false";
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
            if (digitalSignatureValueNode != null && DigitalSignatureValue != null && DigitalSignatureValue.Length > 0 && digitalSignatureValueNode.ParentNode != null)
            {
                bool first = true;
                foreach (var digitalSignature in DigitalSignatureValue)
                {
                    if (!first)
                    {
                        XmlNode tempNode = digitalSignatureValueNode.CloneNode(true);
                        digitalSignature.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        digitalSignatureValueNode.ParentNode?.InsertAfter(tempNode, digitalSignatureValueNode);
                    }
                    else
                    {
                        digitalSignature.LoadDataIntoTemplateNode(ref digitalSignatureValueNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var copyrightNode = node.SelectSingleNode("Copyright", xmlNamespaceManager);
            if (copyrightNode != null && Copyright != null)
            {
                copyrightNode.InnerText = (bool)Copyright ? "true" : "false";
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

            var referenceIDNode = node.SelectSingleNode("ReferenceID", xmlNamespaceManager);
            if (referenceIDNode != null && !String.IsNullOrEmpty(ReferenceID))
            {
                referenceIDNode.InnerText = ReferenceID;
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

            var boundingBoxNode = node.SelectSingleNode("BoundingBox", xmlNamespaceManager);
            if (boundingBoxNode != null && BoundingBox != null)
            {
                BoundingBox.LoadDataIntoTemplateNode(ref boundingBoxNode, xmlNamespaceManager);
            }

            var temporalExtentNode = node.SelectSingleNode("TemporalExtent", xmlNamespaceManager);
            if (temporalExtentNode != null && TemporalExtent != null)
            {
                TemporalExtent.LoadDataIntoTemplateNode(ref temporalExtentNode, xmlNamespaceManager);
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

            var producerCodeNode = node.SelectSingleNode("ProducerCode", xmlNamespaceManager);
            if (producerCodeNode != null && !String.IsNullOrEmpty(ProducerCode))
            {
                producerCodeNode.InnerText = ProducerCode;
            }

            var encodingFormatNode = node.SelectSingleNode("EncodingFormat", xmlNamespaceManager);
            if (encodingFormatNode != null && !String.IsNullOrEmpty(EncodingFormat))
            {
                encodingFormatNode.InnerText = EncodingFormat;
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

            var metadataPointOfContactNode = node.SelectSingleNode("MetadataPointOfContact", xmlNamespaceManager);
            if (metadataPointOfContactNode != null && MetadataPointOfContact != null)
            {
                MetadataPointOfContact.LoadDataIntoTemplateNode(ref metadataPointOfContactNode, xmlNamespaceManager);
            }

            var metadataDateStampNode = node.SelectSingleNode("MetadataDateStamp", xmlNamespaceManager);
            if (metadataDateStampNode != null  && MetadataDateStamp != DateTime.MinValue)
            {
                metadataDateStampNode.InnerText = MetadataDateStamp.ToString("yyyy-MM-dd");
            }

            var replacedDateNode = node.SelectSingleNode("ReplacedDate", xmlNamespaceManager);
            if (replacedDateNode != null && ReplacedData != null)
            {
                replacedDateNode.InnerText = (bool)ReplacedData ? "true" : "false";
            }

            var dataReplacementNode = node.SelectSingleNode("DataReplacement", xmlNamespaceManager);
            if (dataReplacementNode != null && DataReplacement.Length > 0 && dataReplacementNode.ParentNode != null) 
            {
                bool first = true;
                foreach (var dataReplacementItem in DataReplacement)
                {
                    if (!first)
                    {
                        var tempNode = dataReplacementNode.CloneNode(true);
                        tempNode.InnerText = dataReplacementItem;
                        dataReplacementNode.ParentNode?.InsertAfter(tempNode, dataReplacementNode);
                    }
                    else
                    {
                        dataReplacementNode.InnerText = dataReplacementItem;
                        first = false;
                    }
                }
            }

            var navigationPurposeNode = node.SelectSingleNode("NavigationPurpose", xmlNamespaceManager);
            if (navigationPurposeNode != null && NavigationPurpose.Length > 0 && navigationPurposeNode.ParentNode != null)
            {
                bool first = true;
                foreach (var navigationPurposeItem in NavigationPurpose)
                {
                    if (!first)
                    {
                        var tempNode = navigationPurposeNode.CloneNode(true);
                        tempNode.InnerText = navigationPurposeItem.ToString();
                        navigationPurposeNode.ParentNode?.InsertAfter(tempNode, navigationPurposeNode);
                    }
                    else
                    {
                        navigationPurposeNode.InnerText = navigationPurposeItem.ToString();
                        first = false;
                    }
                }
            }

            var resourceMaintenanceNode = node.SelectSingleNode("ResourceMaintenance", xmlNamespaceManager);
            if (resourceMaintenanceNode != null && ResourceMaintenance != null)
            {
                ResourceMaintenance.LoadDataIntoTemplateNode(ref resourceMaintenanceNode, xmlNamespaceManager);
            }

            return true;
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
            if (attributes.ContainsKey($"{basePath}/ProtectionScheme") && !String.IsNullOrEmpty(attributes[$"{basePath}/ProtectionScheme"]))
            {
                ProtectionScheme = Enum.Parse<S100_ProtectionSchemeEnum>(attributes[$"{basePath}/ProtectionScheme"].Capitalize(), true);
            }

            //public S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }
            if (DigitalSignatureReference == null || !DigitalSignatureReference.IsInitialized)
            {
                Dictionary<string, string>
                    digitalSignatureReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureReference")).ToDictionary(kv => kv.Key, kv => kv.Value);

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
                do
                {
                    digitalSignatureValueAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureValue[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (digitalSignatureValueAttributes != null && digitalSignatureValueAttributes.Count > 0)
                    {
                        if (DigitalSignatureValue.Length > i)
                        {
                            DigitalSignatureValue[i].Parse($"{basePath}/DigitalSignatureValue[{i}]", digitalSignatureValueAttributes);
                        }
                        else
                        {
                            var digitalSignatureValue = new S100_DigitalSignatureValue();
                            digitalSignatureValue.Parse($"{basePath}/DigitalSignatureValue[{i}]", digitalSignatureValueAttributes);

                            var localDigitalSignatureValues = DigitalSignatureValue.ToList();
                            localDigitalSignatureValues.Add(digitalSignatureValue);
                            DigitalSignatureValue = localDigitalSignatureValues.ToArray();
                        }
                    }
                    i++;
                }
                while (digitalSignatureValueAttributes != null && digitalSignatureValueAttributes.Count > 0);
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

            //public S101_DataCoverage[] DataCoverage { get; set; }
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
                            var dataCoverage = new S101_DataCoverage();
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
            else
            {
                dataCoverageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DataCoverage/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (dataCoverageAttributes.Count > 0)
                {
                    var dataCoverage = new S101_DataCoverage();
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
                do
                {
                    if (dataReplacementAttributes.ContainsKey($"{basePath}/DataReplacement[{i}]"))
                    {
                        dataReplacementValue =
                            dataReplacementAttributes.Where(itm => itm.Key.Contains($"{basePath}/DataReplacement[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(dataReplacementValue))
                        {
                            if (DataReplacement.Length > i)
                            {
                                DataReplacement[i] = dataReplacementValue;
                            }
                            else
                            {
                                var localDataReplacement = DataReplacement.ToList();
                                localDataReplacement.Add(dataReplacementValue);
                                DataReplacement = localDataReplacement.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (dataReplacementAttributes.ContainsKey($"{basePath}/DataReplacement[{i}]"));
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

                do
                {
                    if (navigationPurposeAttributes.ContainsKey($"{basePath}/NavigationPurpose[{i}]"))
                    {
                        navigationPurposeValue =
                            navigationPurposeAttributes.Where(itm => itm.Key.Contains($"{basePath}/NavigationPurpose[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(navigationPurposeValue))
                        {
                            var navigationPurposeValueEnum = Enum.Parse<S100_NavigationPurposeEnum>(navigationPurposeValue, true);
                            if (NavigationPurpose.Length > i)
                            {
                                NavigationPurpose[i] = navigationPurposeValueEnum;
                            }
                            else
                            {
                                var localNavigationPurpose = NavigationPurpose.ToList();
                                localNavigationPurpose.Add(navigationPurposeValueEnum);
                                NavigationPurpose = localNavigationPurpose.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (navigationPurposeAttributes.ContainsKey($"{basePath}/NavigationPurpose[{i}]"));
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public override void ReadXml(XmlReader reader)
        {
            if (reader.IsEmptyElement)
            {
                reader.Read();
                throw new EmptyXmlElementException("No S101_DatasetDiscoveryMetadata!");
            }
            reader.ReadStartElement(); //datasetDiscoveryMetadata
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
                throw new EmptyXmlElementException("No S101_DatasetDiscoveryMetadata!");
            }
            reader.ReadStartElement(); //S100_DatasetDiscoveryMetadata
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();

                reader.Read();
                reader.ReadEndElement();
                throw new EmptyXmlElementException("No S101_DatasetDiscoveryMetadata!");
            }

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    reader.Read();
                    continue;
                }

                switch (reader.LocalName)
                {
                    case "fileName":
                        FileName = reader.ReadElementContentAsString(); 
                        break;

                    case "description":
                        Description = GcoReader.ReadCharacterStringWrapper(reader) ?? String.Empty;
                        break;

                    case "datasetID":
                        DatasetID = reader.ReadElementContentAsString();
                        break;

                    case "compressionFlag":
                        CompressionFlag = reader.ReadElementContentAsBoolean();
                        break;

                    case "dataProtection":
                        DataProtection = reader.ReadElementContentAsBoolean();
                        break;

                    case "protectionScheme":
                        var protectionSchemeString = reader.ReadElementContentAsString() ?? String.Empty;
                        if (!String.IsNullOrEmpty(protectionSchemeString))
                        {
                            ProtectionScheme = Enum.Parse<S100_ProtectionSchemeEnum>(protectionSchemeString.Capitalize());   
                        }
                        break;

                    case "digitalSignatureReference":
                        DigitalSignatureReference = new S100_DigitalSignatureReference
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        DigitalSignatureReference.ReadXml(reader);
                        break;

                    case "digitalSignatureValue":
                        var digitalSignatureValues = new List<S100_DigitalSignatureValue>();
                        var digitalSignature = new S100_DigitalSignatureValue();
                        digitalSignature.ReadXml(reader);
                        digitalSignatureValues.Add(digitalSignature);
                        DigitalSignatureValue = [.. digitalSignatureValues];
                        break;

                    case "copyright":
                        Copyright = reader.ReadElementContentAsBoolean();
                        break;

                    case "classification":
                        ReadClassification(reader);
                        break;

                    case "purpose":
                        var purposeString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(purposeString))
                        {
                            Purpose = Enum.Parse<S100_PurposeEnum>(purposeString);  
                        }
                        break;

                    case "notForNavigation":
                        NotForNavigation = reader.ReadElementContentAsBoolean();
                        break;

                    case "specificUsage":
                        SpecificUsage = new MD_Usage
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        SpecificUsage.ReadXml(reader);
                        break;

                    case "editionNumber":
                        EditionNumber = reader.ReadElementContentAsString();
                        break;

                    case "updateNumber":
                        UpdateNumber = reader.ReadElementContentAsString();
                        break;

                    case "updateApplicationDate":
                        var updateApplicationDateString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(updateApplicationDateString))
                        {
                            UpdateApplicationDate = DateTime.ParseExact(updateApplicationDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);   
                        }
                        break;

                    case "referenceID":
                        var referenceIdString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(referenceIdString))
                        {
                            ReferenceID = referenceIdString;
                        }
                        break;

                    case "issueDate":
                        var issueDateString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(issueDateString))
                        {
                            IssueDate = DateTime.ParseExact(issueDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        }
                        break;

                    case "issueTime":
                        var issueTimeString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(issueTimeString) && issueTimeString != "00:00:00Z")
                        {
                            var dateTimeString = IssueDate.ToString("yyyy-MM-dd") + " " + issueTimeString;
                            IssueDate = DateTime.ParseExact(dateTimeString, "yyyy-MM-dd HH:mm:ssZ", CultureInfo.InvariantCulture);
                        }
                        break;

                    case "boundingBox":
                        BoundingBox = new EX_GeographicBoundingBox
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        BoundingBox.ReadXml(reader);
                        break;

                    case "temporalExtent":
                        TemporalExtent = new S100_TemporalExtent
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        TemporalExtent.ReadXml(reader);
                        break;

                    case "productSpecification":
                        ProductSpecification = new S100_ProductSpecification
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        ProductSpecification.ReadXml(reader);
                        break;

                    case "producingAgency":
                        ProducingAgency = new CI_Responsibility
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        ProducingAgency.ReadXml(reader);
                        break;

                    case "producerCode":
                        ProducerCode = reader.ReadElementContentAsString();
                        break;

                    case "encodingFormat":
                        EncodingFormat = reader.ReadElementContentAsString();
                        break;

                    case "dataCoverage":
                        var dataCoverages = DataCoverage.ToList();
                        var dataCoverage = new S101_DataCoverage
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        dataCoverage.ReadXml(reader);
                        dataCoverages.Add(dataCoverage);
                        DataCoverage = [.. dataCoverages];
                        break;

                    case "comment":
                        Comment = GcoReader.ReadCharacterStringWrapper(reader);
                        break;

                    case "defaultLocale":
                        DefaultLocale = new PT_Locale
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        DefaultLocale.ReadXml(reader);
                        break;

                    case "otherLocale":
                        var otherLocales = OtherLocale.ToList();
                        var otherLocale = new PT_Locale
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        otherLocale.ReadXml(reader);
                        otherLocales.Add(otherLocale);
                        OtherLocale = [.. otherLocales];
                        break;

                    case "metadataPointOfContact":
                        MetadataPointOfContact = new CI_Responsibility
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        MetadataPointOfContact.ReadXml(reader); 
                        break;

                    case "metadataDateStamp":
                        var metadataDateStampString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(metadataDateStampString))
                        {
                            MetadataDateStamp = DateTime.ParseExact(metadataDateStampString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        }
                        break;

                    case "replacedData":
                        ReplacedData = reader.ReadElementContentAsBoolean();
                        break;

                    case "dataReplacement":
                        var dataReplacements = DataReplacement.ToList();
                        dataReplacements.Add(reader.ReadElementContentAsString());
                        DataReplacement = [.. dataReplacements];   
                        break;

                    case "navigationPurpose":
                        var navigationPurposes = NavigationPurpose.ToList();
                        var navigationPurposeString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(navigationPurposeString))
                        {
                            navigationPurposes.Add(Enum.Parse<S100_NavigationPurposeEnum>(navigationPurposeString)); 
                        }
                        NavigationPurpose = [.. navigationPurposes];
                        break;

                    case "resourceMaintenance":
                        ResourceMaintenance = new MD_MaintenanceInformation
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        ResourceMaintenance.ReadXml(reader);
                        break;

                    default:
                        reader.Skip();
                        break;
                }
            }

            reader.ReadEndElement(); //S100_DatasetDiscoveryMetadata
            reader.ReadEndElement(); //datasetDiscoveryMetadata
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        private void ReadClassification(XmlReader reader)
        {
            reader.ReadStartElement("classification", NamespaceUri);

            if (reader.NodeType == XmlNodeType.Element
                && reader.LocalName == "MD_ClassificationCode"
                && reader.NamespaceURI == "http://standards.iso.org/iso/19115/-3/mco/1.0")
            {
                var classification = reader.ReadElementContentAsString();
                if (!String.IsNullOrEmpty(classification))
                {
                    Classification = Enum.Parse<MD_ClassificationCodeEnum>(classification);
                }
            }
            else
            {
                reader.Skip();
            }

            reader.ReadEndElement();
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

            //public string Description { get; set; }
            if (!String.IsNullOrEmpty(Description))
            {
                writer.WriteStartElement(NamespacePrefix, "description", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Description);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public string DatasetID { get; set; }
            writer.WriteStartElement(NamespacePrefix, "datasetID", NamespaceUri);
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
            writer.WriteStartElement(NamespacePrefix, "compressionFlag", NamespaceUri);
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

            //public S100_ProtectionScheme? ProtectionScheme { get; set; }
            if (ProtectionScheme != null && DataProtection != null && (bool)DataProtection)
            {
                writer.WriteStartElement(NamespacePrefix, "protectionScheme", NamespaceUri);
                writer.WriteString(ProtectionScheme.ToString()?.LastPart("."));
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

            //public S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }
            if (DigitalSignatureValue == null || DigitalSignatureValue.Length == 0) // if no signature container exist, create a dummy container!
            {
                DigitalSignatureValue = [new S100_DigitalSignatureValue() { SignatureOnData = new S100_SE_SignatureOnData() { Id = "0", CertificateRef = "cref", Certificate = "certificate" } }];
            }

            if (DigitalSignatureValue != null && DigitalSignatureValue.Length > 0)
            {
                foreach (var digitalSignatureValue in DigitalSignatureValue)
                {
                    digitalSignatureValue.NamespacePrefix = NamespacePrefix;
                    digitalSignatureValue.NamespaceUri = NamespaceUri;
                    digitalSignatureValue.WriteXml("digitalSignatureValue", writer);
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "digitalSignatureValue", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public bool? Copyright { get; set; }
            writer.WriteStartElement(NamespacePrefix, "copyright", NamespaceUri);
            if (Copyright != null)
            {
                writer.WriteString(Copyright == true ? "true" : "false");
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public MD_ClassificationCode? Classification { get; set; }
            if (Classification != null)
            {
                writer.WriteStartElement(NamespacePrefix, "classification", NamespaceUri);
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
            writer.WriteStartElement(NamespacePrefix, "editionNumber", NamespaceUri);
            if (!String.IsNullOrEmpty(EditionNumber))
            {
                writer.WriteString(EditionNumber);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            // public new string UpdateNumber { get; set; }
            writer.WriteStartElement(NamespacePrefix, "updateNumber", NamespaceUri);
            if (!String.IsNullOrEmpty(UpdateNumber))
            {
                writer.WriteString(UpdateNumber);
            }
            writer.WriteEndElement();

            //public new DateTime UpdateApplicationDate { get; set; }
            writer.WriteStartElement(NamespacePrefix, "updateApplicationDate", NamespaceUri);
            if (UpdateApplicationDate != DateTime.MinValue)
            {
                writer.WriteString(UpdateApplicationDate.ToString("yyyy-MM-dd"));
            }
            writer.WriteEndElement();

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
                writer.WriteString(IssueDate.ToUniversalTime().ToString("HH:mm:ssZ"));
                writer.WriteEndElement();
            }

            //public EX_GeographicBoundingBox? BoundingBox { get; set; }
            if (BoundingBox != null)
            {
                BoundingBox.NamespacePrefix = NamespacePrefix;
                BoundingBox.NamespaceUri = NamespaceUri;
                BoundingBox.WriteXml("boundingBox", writer);
            }

            //public S100_TemporalExtent? TemporalExtent { get; set; }
            if (TemporalExtent != null)
            {
                TemporalExtent.NamespacePrefix = NamespacePrefix;
                TemporalExtent.NamespaceUri = NamespaceUri;
                TemporalExtent.WriteXml("temporalExtent", writer);
            }

            //public S100_ProductSpecification ProductSpecification { get; set; }
            if (ProductSpecification != null)
            {
                ProductSpecification.NamespacePrefix = NamespacePrefix;
                ProductSpecification.NamespaceUri = NamespaceUri;
                ProductSpecification.WriteXml("productSpecification", writer);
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
                ProducingAgency.NamespacePrefix = "cit";
                ProducingAgency.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/cit/2.0";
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
                writer.WriteStartElement(NamespacePrefix, "producerCode", NamespaceUri);
                writer.WriteString(ProducerCode);
                writer.WriteEndElement();
            }

            //public string EncodingFormat { get; set; }
            writer.WriteStartElement(NamespacePrefix, "encodingFormat", NamespaceUri);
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
                foreach (S101_DataCoverage dataCoverage in DataCoverage)
                {
                    dataCoverage.NamespacePrefix = NamespacePrefix;
                    dataCoverage.NamespaceUri = NamespaceUri;
                    dataCoverage.WriteXml("dataCoverage", writer);
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "dataCoverage", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public string? Comment { get; set; }
            if (!String.IsNullOrEmpty(Comment))
            {
                writer.WriteStartElement(NamespacePrefix, "comment", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Comment);
                writer.WriteEndElement();
                writer.WriteEndElement();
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

            //public CI_Responsibility MetadataPointOfContact { get; set; }
            if (MetadataPointOfContact != null)
            {
                writer.WriteStartElement(NamespacePrefix, "metadataPointOfContact", NamespaceUri);

                MetadataPointOfContact.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/cit/2.0";
                MetadataPointOfContact.NamespacePrefix = "cit";
                MetadataPointOfContact.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public DateTime MetadataDateStamp { get; set; }
            if (MetadataDateStamp != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "metadataDateStamp", NamespaceUri);
                writer.WriteString(MetadataDateStamp.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();
            }

            //public bool? ReplacedData { get; set; }
            if (ReplacedData != null)
            {
                writer.WriteStartElement(NamespacePrefix, "replacedData", NamespaceUri);
                writer.WriteString(ReplacedData == true ? "true" : "false");
                writer.WriteEndElement();
            }
            else if (Purpose != null && Purpose == S100_PurposeEnum.cancellation)
            {
                writer.WriteStartElement(NamespacePrefix, "replacedData", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public string[] DataReplacement { get; set; }
            if (DataReplacement != null && DataReplacement.Length > 0)
            {
                foreach (var dataReplacement in DataReplacement)
                {
                    writer.WriteStartElement(NamespacePrefix, "dataReplacement", NamespaceUri);
                    writer.WriteString(dataReplacement);
                    writer.WriteEndElement();
                }
            }
            else if (ReplacedData != null && ReplacedData == true)
            {
                writer.WriteStartElement(NamespacePrefix, "dataReplacement", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public S100_NavigationPurposeEnum[] NavigationPurpose { get; set; }
            if (NavigationPurpose != null && NavigationPurpose.Length > 0)
            {
                short i = 0;
                foreach (S100_NavigationPurposeEnum navigationPurpose in NavigationPurpose)
                {
                    writer.WriteStartElement(NamespacePrefix, "navigationPurpose", NamespaceUri);
                    writer.WriteString(navigationPurpose.ToString().LastPart(".").ToCamelCase());
                    writer.WriteEndElement();

                    if (++i > 2) // max 3 times allowed!
                    {
                        break;
                    }
                }
            }
            else if (NotForNavigation != null && NotForNavigation == false)
            {
                writer.WriteStartElement(NamespacePrefix, "navigationPurpose", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public MD_MaintenanceInformation? ResourceMaintenance { get; set; }
            if (ResourceMaintenance != null)
            {
                ResourceMaintenance.NamespacePrefix = NamespacePrefix;
                ResourceMaintenance.NamespaceUri = NamespaceUri;
                ResourceMaintenance.WriteXml(writer);
            }

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }
    }
}
