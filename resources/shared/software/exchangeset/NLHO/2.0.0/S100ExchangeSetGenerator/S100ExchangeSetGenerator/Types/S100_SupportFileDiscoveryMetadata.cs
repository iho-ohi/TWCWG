using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Exceptions;
using S100ExchangeSetGenerator.Interface;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class S100_SupportFileDiscoveryMetadata : XmlAssist, IS100_SupportFileDiscoveryMetadata
    {
        /// <summary>
        ///     Name of the support file
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        ///     The purpose for which the support file has been issued 
        /// </summary>
        public S100_SupportFileRevisionStatusEnum? RevisionStatus { get; set; }

        /// <summary>
        ///     The Edition number of the support file
        /// </summary>
        public int? EditionNumber { get; set; }

        /// <summary>
        ///     Date on which the data was made available by the Data Producer
        /// </summary>
        public DateTime IssueDate { get; set; }

        /// <summary>
        ///     The specification used to create this file
        /// </summary>
        public S100_SupportFileSpecification? SupportFileSpecification { get; set; }

        /// <summary>
        ///     The format of the support file
        /// </summary>
        public S100_SupportFileFormatEnum? DataType { get; set; }

        /// <summary>
        ///     Support file format other than those listed
        /// </summary>
        public string OtherDataTypeDescription { get; set; }

        /// <summary>
        ///     Optional comment
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        ///     Indicates if the resource is compressed
        /// </summary>
        public bool? CompressionFlag { get; set; }

        /// <summary>
        ///     Specifies the algorithm used to compute digitalSignatureValue
        /// </summary>
        public S100_DigitalSignatureReference DigitalSignatureReference { get; set; }

        /// <summary>
        ///     Value derived from the digital signature  
        /// </summary>
        public S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }

        /// <summary>
        ///     Default language and character set used in the support file
        /// </summary>
        public PT_Locale DefaultLocale { get; set; }

        /// <summary>
        ///     Identifier of the resource supported by this support file
        /// </summary>
        public string[] SupportedResource { get; set; }

        /// <summary>
        ///     The purpose of the supporting resource
        /// </summary>
        public S100_ResourcePurposeEnum? ResourcePurpose { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public S100_SupportFileDiscoveryMetadata()
        {
            FileName = string.Empty;
            RevisionStatus = null;
            EditionNumber = 0;
            IssueDate = DateTime.MinValue;
            SupportFileSpecification = null;
            DataType = null;
            OtherDataTypeDescription = string.Empty;
            Comment = string.Empty;
            CompressionFlag = null;
            DigitalSignatureReference = new S100_DigitalSignatureReference();
            DigitalSignatureValue = [];
            DefaultLocale = new PT_Locale();
            SupportedResource = [];
            ResourcePurpose = null;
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

            var revisionStatusNode = node.SelectSingleNode("RevisionStatus", xmlNamespaceManager);
            if (revisionStatusNode != null && RevisionStatus != null)
            {
                revisionStatusNode.InnerText = RevisionStatus.ToString() ?? "";
            }

            var editionNumberNode = node.SelectSingleNode("EditionNumber", xmlNamespaceManager);
            if (editionNumberNode != null && EditionNumber != null)
            {
                editionNumberNode.InnerText = EditionNumber.ToString() ?? "";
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

            var supportFileSpecificationNode = node.SelectSingleNode("SupportFileSpecification", xmlNamespaceManager);
            if (supportFileSpecificationNode != null && SupportFileSpecification != null)
            {
                SupportFileSpecification.LoadDataIntoTemplateNode(ref supportFileSpecificationNode, xmlNamespaceManager);
            }

            var dataTypeNode = node.SelectSingleNode("DataType", xmlNamespaceManager);
            if (dataTypeNode != null && DataType != null)
            {
                dataTypeNode.InnerText = DataType.ToString() ?? "";
            }

            var otherDataTypeDescriptionNode = node.SelectSingleNode("OtherDataTypeDescription", xmlNamespaceManager);
            if (otherDataTypeDescriptionNode != null && !String.IsNullOrEmpty(OtherDataTypeDescription))
            {
                otherDataTypeDescriptionNode.InnerText = OtherDataTypeDescription;
            }

            var commentNode = node.SelectSingleNode("Comment", xmlNamespaceManager);
            if (commentNode != null && !String.IsNullOrEmpty(Comment))
            {
                commentNode.InnerText = Comment;
            }

            var compressionFlagNode = node.SelectSingleNode("CompressionFlag", xmlNamespaceManager);
            if (compressionFlagNode != null && CompressionFlag != null)
            {
                compressionFlagNode.InnerText = (bool)CompressionFlag ? "true" : "false";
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

            var defaultLocaleNode = node.SelectSingleNode("DefaultLocale", xmlNamespaceManager);
            if (defaultLocaleNode != null && DefaultLocale != null)
            {
                DefaultLocale.LoadDataIntoTemplateNode(ref defaultLocaleNode, xmlNamespaceManager);
            }

            var supportedResourceNode = node.SelectSingleNode("SupportedResource", xmlNamespaceManager);
            if (supportedResourceNode != null && SupportedResource != null && SupportedResource.Length > 0 && supportedResourceNode.ParentNode != null)
            {
                bool first = true;
                foreach (var supportedResourceItem in SupportedResource)
                {
                    if (!first)
                    {
                        var tempNode = supportedResourceNode.CloneNode(true);
                        tempNode.InnerText = supportedResourceItem;
                        supportedResourceNode.ParentNode?.InsertAfter(tempNode, supportedResourceNode);
                    }
                    else
                    {
                        supportedResourceNode.InnerText = supportedResourceItem;
                        first = false;
                    }
                }
            }

            var resourcePurposeNode = node.SelectSingleNode("ResourcePurpose", xmlNamespaceManager);
            if (resourcePurposeNode != null && ResourcePurpose != null)
            {
                resourcePurposeNode.InnerText = ResourcePurpose.ToString() ?? "";
            }

            return true;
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
                throw new EmptyXmlElementException("No S100_SupportFileDiscoveryMetadata!");
            }
            reader.ReadStartElement(); //supportFileDiscoveryMetadata
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
                throw new EmptyXmlElementException("No S100_SupportFileDiscoveryMetadata!");
            }
            reader.ReadStartElement(); //S100_SupportFileDiscoveryMetadata
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();

                reader.Read();
                reader.ReadEndElement();
                throw new EmptyXmlElementException("No S100_SupportFileDiscoveryMetadata!");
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

                    case "revisionStatus":
                        var revisionStatusString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(revisionStatusString))
                        {
                            RevisionStatus = Enum.Parse<S100_SupportFileRevisionStatusEnum>(revisionStatusString);
                        }
                        break;

                    case "editionNumber":
                        var editionNumberString = reader.ReadElementContentAsString();
                        if (int.TryParse(editionNumberString, out var editionNumber))
                        {
                            EditionNumber = editionNumber;
                        }
                        break;

                    case "issueDate":
                        var issueDateString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(issueDateString))
                        {
                            IssueDate = DateTime.ParseExact(issueDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        }
                        break;

                    case "dataType":
                        var dataTypeString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(dataTypeString))
                        {
                            DataType = Enum.Parse<S100_SupportFileFormatEnum>(dataTypeString);
                        }
                        break;

                    case "comment":
                        Comment = GcoReader.ReadCharacterStringWrapper(reader) ?? "";
                        break;

                    case "compressionFlag":
                        CompressionFlag = reader.ReadElementContentAsBoolean();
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

                    case "defaultLocale":
                        DefaultLocale = new PT_Locale
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        DefaultLocale.ReadXml(reader);
                        break;

                    case "supportedResource":
                        var supportedResources = SupportedResource.ToList();
                        var supportedResourceString = GcoReader.ReadCharacterStringWrapper(reader) ?? "";
                        supportedResources.Add(supportedResourceString);
                        SupportedResource = supportedResources.ToArray();
                        break;

                    case "resourcePurpose":
                        var resourcePurposeString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(resourcePurposeString))
                        {
                            ResourcePurpose = Enum.Parse<S100_ResourcePurposeEnum>(resourcePurposeString);
                        }
                        break;

                    default:
                        reader.Skip();
                        break;
                }
            }

            reader.ReadEndElement();
            reader.ReadEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            FileName = string.Empty;
            RevisionStatus = null;
            EditionNumber = 0;
            IssueDate = DateTime.MinValue;
            SupportFileSpecification = null;
            DataType = null;
            OtherDataTypeDescription = string.Empty;
            Comment = string.Empty;
            CompressionFlag = null;
            DigitalSignatureReference = new S100_DigitalSignatureReference();
            DigitalSignatureValue = [];
            DefaultLocale = new PT_Locale();
            SupportedResource = [];
            ResourcePurpose = null;
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_SupportFileDiscoveryMetadata", writer);
        }

        /// <summary>
        ///     Writes Xml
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

            //public S100_SupportFileRevisionStatus? RevisionStatus { get; set; }
            writer.WriteStartElement(NamespacePrefix, "revisionStatus", NamespaceUri);
            if (RevisionStatus != null)
            {
                writer.WriteString(RevisionStatus.ToString()?.LastPart(".").ToCamelCase());
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public int? EditionNumber { get; set; }
            writer.WriteStartElement(NamespacePrefix, "editionNumber", NamespaceUri);
            if (EditionNumber != null)
            {
                writer.WriteString(EditionNumber.ToString());
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public DateTime IssueDate { get; set; }
            if (IssueDate != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "issueDate", NamespaceUri);
                writer.WriteString(IssueDate.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();
            }

            //public S100_SupportFileSpecification? SupportFileSpecification { get; set; }
            if (SupportFileSpecification != null)
            {
                SupportFileSpecification.NamespacePrefix = NamespacePrefix;
                SupportFileSpecification.NamespaceUri = NamespaceUri;
                SupportFileSpecification.WriteXml("supportFileSpecification", writer);
            }

            //public S100_SupportFileFormatEnum? DataType { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dataType", NamespaceUri);
            if (DataType != null)
            {
                writer.WriteString(DataType.ToString()?.LastPart(".").ToUpper());
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string OtherDataTypeDescription { get; set; } 
            //if (String.IsNullOrEmpty(OtherDataTypeDescription) == false)
            //{
            //    writer.WriteStartElement(NamespacePrefix, "otherDataTypeDescription", NamespaceUrl);
            //    writer.WriteString(OtherDataTypeDescription);
            //    writer.WriteEndElement();
            //}

            //public string Comment { get; set; }
            if (!String.IsNullOrEmpty(Comment))
            {
                writer.WriteStartElement(NamespacePrefix, "comment", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Comment);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public bool? CompressionFlag { get; set; }
            writer.WriteStartElement(NamespacePrefix, "compressionFlag", NamespaceUri);
            if (CompressionFlag != null)
            {
                writer.WriteString(CompressionFlag ?? false ? "true" : "false");
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public S100_DigitalSignature? DigitalSignatureReference { get; set; }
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
                short i = 1;
                foreach (S100_DigitalSignatureValue digitalSignatureValue in DigitalSignatureValue)
                {
                    digitalSignatureValue.NamespacePrefix = NamespacePrefix;
                    digitalSignatureValue.NamespaceUri = NamespaceUri;

                    if (digitalSignatureValue.SignatureOnData != null)
                    {
                        digitalSignatureValue.SignatureOnData.Id = $"sig_{i++}"; // create unique signatures in the scope of this instance
                    }

                    digitalSignatureValue.WriteXml("digitalSignatureValue", writer);
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "digitalSignatureValue", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public PT_Locale? DefaultLocale { get; set; }
            if (DefaultLocale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "defaultLocale", NamespaceUri);
                DefaultLocale.NamespacePrefix = "lan";
                DefaultLocale.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/lan/1.0";

                DefaultLocale.WriteXml(writer);
                writer.WriteEndElement();
            }

            //public string SupportedResource { get; set; }
            foreach (string supportedResource in SupportedResource)
            {
                writer.WriteStartElement(NamespacePrefix, "supportedResource", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(supportedResource);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public S100_ResourcePurpose? ResourcePurpose { get; set; }
            if (ResourcePurpose != null)
            {
                writer.WriteStartElement(NamespacePrefix, "resourcePurpose", NamespaceUri);
                writer.WriteString(ResourcePurpose.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string FileName { get; set; }
            if (attributes.ContainsKey($"{basePath}/FileName"))
            {
                FileName = attributes[$"{basePath}/FileName"];
            }

            //public S100_SupportFileRevisionStatusEnum? RevisionStatus { get; set; }
            if (attributes.ContainsKey($"{basePath}/RevisionStatus") && !String.IsNullOrEmpty(attributes[$"{basePath}/RevisionStatus"]))
            {
                RevisionStatus = Enum.Parse<S100_SupportFileRevisionStatusEnum>(attributes[$"{basePath}/RevisionStatus"], true);
            }

            //public int? EditionNumber { get; set; }
            if (attributes.ContainsKey($"{basePath}/EditionNumber"))
            {
                if (int.TryParse(attributes[$"{basePath}/EditionNumber"], out int editionNumber))
                {
                    EditionNumber = editionNumber; 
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

            //public S100_SupportFileSpecification? SupportFileSpecification { get; set; }
            if (SupportFileSpecification == null || !SupportFileSpecification.IsInitialized)
            {
                Dictionary<string, string>
                   supportFileSpecificationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SupportFileSpecification/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (supportFileSpecificationAttributes.Count > 0)
                {
                    SupportFileSpecification = new S100_SupportFileSpecification();
                    SupportFileSpecification.Parse($"{basePath}/SupportFileSpecification", supportFileSpecificationAttributes);
                }
            }

            //public S100_SupportFileFormatEnum? DataType { get; set; }
            if (attributes.ContainsKey($"{basePath}/DataType") && !String.IsNullOrEmpty(attributes[$"{basePath}/DataType"]))
            {
                DataType = Enum.Parse<S100_SupportFileFormatEnum>(attributes[$"{basePath}/DataType"], true);
            }

            //public string Comment { get; set; }
            if (attributes.ContainsKey($"{basePath}/Comment"))
            {
                Comment = attributes[$"{basePath}/Comment"];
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

            //public S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }
            if (DigitalSignatureReference == null || !DigitalSignatureReference.IsInitialized)
            {
                Dictionary<string, string>
                    digitalSignatureReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureReference/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (digitalSignatureReferenceAttributes.Count > 0)
                {
                    DigitalSignatureReference = new S100_DigitalSignatureReference();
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

            //public PT_Locale? DefaultLocale { get; set; }
            if (DefaultLocale == null || !DefaultLocale.IsInitialized)
            {
                Dictionary<string, string>
                  defaultLocaleAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DefaultLocale/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (defaultLocaleAttributes.Count > 0)
                {
                    DefaultLocale = new PT_Locale();
                    DefaultLocale.Parse($"{basePath}/DefaultLocale", defaultLocaleAttributes);
                }
            }

            //public string[] SupportedResource { get; set; }
            Dictionary<string, string>
                supportedResourceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SupportedResource[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (supportedResourceAttributes != null && supportedResourceAttributes.Count > 0)
            {
                short i = 0;
                string supportedResourceValue = string.Empty;
                do
                {
                    if (supportedResourceAttributes.ContainsKey($"{basePath}/LayerID[{i}]"))
                    {
                        supportedResourceValue =
                            supportedResourceAttributes.Where(itm => itm.Key.Contains($"{basePath}/SupportedResource[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(supportedResourceValue))
                        {
                            if (SupportedResource.Length > i)
                            {
                                SupportedResource[i] = supportedResourceValue;
                            }
                            else
                            {
                                var localLayerId = SupportedResource.ToList();
                                localLayerId.Add(supportedResourceValue);
                                SupportedResource = localLayerId.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (supportedResourceAttributes.ContainsKey($"{basePath}/SupportedResource[{i}]"));
            }
            else
            {
                supportedResourceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SupportedResource/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (supportedResourceAttributes.Count > 0)
                {
                    var supportedResourceValue =
                            supportedResourceAttributes.Where(itm => itm.Key.Contains($"{basePath}/SupportedResource"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(supportedResourceValue))
                    {
                        var localLayerId = SupportedResource.ToList();
                        localLayerId.Add(supportedResourceValue);
                        SupportedResource = localLayerId.ToArray();
                    }
                }
            }

            //public S100_ResourcePurposeEnum? ResourcePurpose { get; set; }
            if (attributes.ContainsKey($"{basePath}/ResourcePurpose") && !String.IsNullOrEmpty(attributes[$"{basePath}/ResourcePurpose"]))
            {
                ResourcePurpose = Enum.Parse<S100_ResourcePurposeEnum>(attributes[$"{basePath}/ResourcePurpose"], true);
            }

            IsInitialized = true;
        }
    }
}