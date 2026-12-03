using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Exceptions;
using S100ExchangeSetGenerator.Interface;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class S100_CatalogueDiscoveryMetadata : XmlAssist, IS100_CatalogueDiscoveryMetadata
    {
        /// <summary>
        ///     The name of the catalogue
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        ///     The purpose for which the Catalogue has been issued
        /// </summary>
        public S100_PurposeEnum? Purpose { get; set; }

        /// <summary>
        ///     The Edition number of the Catalogue
        /// </summary>
        public int? EditionNumber { get; set; }

        /// <summary>
        ///     Subject domain of the catalogue
        /// </summary>
        public S100_CatalogueScopeEnum? Scope { get; set; }

        /// <summary>
        ///     The version number of the product specification
        /// </summary>
        public string VersionNumber { get; set; }

        /// <summary>
        ///     The version date of the product specification
        /// </summary>
        public DateTime IssueDate { get; set; }

        /// <summary>
        ///     The product specification used to create this file
        /// </summary>
        public S100_ProductSpecification ProductSpecification { get; set; }

        /// <summary>
        ///     Digital signature of the file
        /// </summary>
        public S100_DigitalSignatureReference DigitalSignatureReference { get; set; }

        /// <summary>
        ///     Value derived from the digital signature
        /// </summary>
        public S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }

        /// <summary>
        ///     Indicates if the resource is compressed
        /// </summary>
        public bool? CompressionFlag { get; set; }

        /// <summary>
        ///     Default language and character set used in the exchange catalogue
        /// </summary>
        public PT_Locale DefaultLocale { get; set; }

        /// <summary>
        ///     Other language(s) and character set(s) used in the exchange catalogue
        /// </summary>
        public PT_Locale[] OtherLocale { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public S100_CatalogueDiscoveryMetadata()
        {
            FileName = string.Empty;
            Purpose = null;
            EditionNumber = null;
            Scope = null;
            VersionNumber = string.Empty;
            IssueDate = DateTime.MinValue;
            ProductSpecification = new S100_ProductSpecification();
            DigitalSignatureReference = new S100_DigitalSignatureReference();
            DigitalSignatureValue = [];
            CompressionFlag = false;
            DefaultLocale = new PT_Locale();
            OtherLocale = [];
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

            var purposeNode = node.SelectSingleNode("Purpose", xmlNamespaceManager);
            if (purposeNode != null && !String.IsNullOrEmpty(Purpose.ToString()))
            {
                purposeNode.InnerText = Purpose.ToString() ?? "";
            }

            var editionNumberNode = node.SelectSingleNode("EditionNumber", xmlNamespaceManager);
            if (editionNumberNode != null && EditionNumber != null)
            {
                editionNumberNode.InnerText = EditionNumber.ToString() ?? "";
            }

            var scopeNode = node.SelectSingleNode("Scope", xmlNamespaceManager);
            if (scopeNode != null && Scope != null)
            {
                scopeNode.InnerText = Scope.ToString() ?? string.Empty;
            }

            var versionNumberNode = node.SelectSingleNode("VersionNumber", xmlNamespaceManager);
            if (versionNumberNode != null && !String.IsNullOrEmpty(VersionNumber))
            {
                versionNumberNode.InnerText = VersionNumber;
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

            var compressionFlagNode = node.SelectSingleNode("CompressionFlag", xmlNamespaceManager);
            if (compressionFlagNode != null && CompressionFlag != null)
            {
                compressionFlagNode.InnerText = (bool)CompressionFlag ? "true" : "false";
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
                throw new EmptyXmlElementException("No S100_CatalogueDiscoveryMetadata!");
            }
            reader.ReadStartElement(); //catalogueDiscoveryMetadata
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
                throw new EmptyXmlElementException("No S100_CatalogueDiscoveryMetadata!");
            }
            reader.ReadStartElement(); //S100_CatalogueDiscoveryMetadata
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();

                reader.Read();
                reader.ReadEndElement();
                throw new EmptyXmlElementException("No S100_CatalogueDiscoveryMetadata!");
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

                    case "purpose":
                        var purposeString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(purposeString))
                        {
                            Purpose = Enum.Parse<S100_PurposeEnum>(purposeString);
                        }
                        break;

                    case "editionNumber":
                        var editionNumberString = reader.ReadElementContentAsString();
                        EditionNumber = editionNumberString.ToNumber();
                        break;

                    case "scope":
                        var scopeString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(scopeString))
                        {
                            Scope = Enum.Parse<S100_CatalogueScopeEnum>(scopeString);
                        }
                        break;

                    case "versionNumber":
                        VersionNumber = reader.ReadElementContentAsString();
                        break;

                    case "issueDate":
                        var issueDateString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(issueDateString))
                        {
                            IssueDate = DateTime.ParseExact(issueDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        }
                        break;

                    case "productSpecification":
                        ProductSpecification = new S100_ProductSpecification
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        ProductSpecification.ReadXml(reader);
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

                    case "compressionFlag":
                        CompressionFlag = reader.ReadElementContentAsBoolean();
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

                    default:
                        reader.Skip();
                        break;
                }
            }

            reader.ReadEndElement();
            reader.ReadEndElement();
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_CatalogueDiscoveryMetadata", writer);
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

            if (Purpose != null)
            {
                writer.WriteStartElement(NamespacePrefix, "purpose", NamespaceUri);
                writer.WriteString(Purpose.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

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

            writer.WriteStartElement(NamespacePrefix, "scope", NamespaceUri);
            if (Scope != null)
            {
                writer.WriteString(Scope.ToString()?.LastPart(".").ToCamelCase());
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "versionNumber", NamespaceUri);
            if (!String.IsNullOrEmpty(VersionNumber))
            {
                writer.WriteString(VersionNumber);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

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

            if (DigitalSignatureReference != null)
            {
                DigitalSignatureReference.NamespacePrefix = NamespacePrefix;
                DigitalSignatureReference.NamespaceUri = NamespaceUri;
                DigitalSignatureReference.WriteXml("digitalSignatureReference", writer);
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "digitalSignatureReference", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            if (DigitalSignatureValue == null || DigitalSignatureValue.Length == 0) // if no signature container exist, create a dummy container!
            {
                DigitalSignatureValue = [new S100_DigitalSignatureValue() { SignatureOnData = new S100_SE_SignatureOnData() { Id="0", CertificateRef="cref", Certificate="certificate"} }];
            }

            if (DigitalSignatureValue != null && DigitalSignatureValue.Length > 0)
            {
                foreach (S100_DigitalSignatureValue digitalSignatureValue in DigitalSignatureValue)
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

            if (DefaultLocale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "defaultLocale", NamespaceUri);
                DefaultLocale.NamespacePrefix = "lan";
                DefaultLocale.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/lan/1.0";
                DefaultLocale.WriteXml(writer);
                writer.WriteEndElement();
            }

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

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="basePath">base path</param>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string FileName { get; set; }
            if (attributes.ContainsKey($"{basePath}/FileName"))
            {
                FileName = attributes[$"{basePath}/FileName"];
            }

            //public S100_PurposeEnum? Purpose { get; set; }
            if (attributes.ContainsKey($"{basePath}/Purpose") && !String.IsNullOrEmpty(attributes[$"{basePath}/Purpose"]))
            {
                Purpose = Enum.Parse<S100_PurposeEnum>(attributes[$"{basePath}/Purpose"], true);
            }

            //public int? EditionNumber { get; set; }
            if (attributes.ContainsKey($"{basePath}/EditionNumber"))
            {
                if (int.TryParse(attributes[$"{basePath}/EditionNumber"], out int editionNumber))
                {
                    EditionNumber = editionNumber;
                }
            }

            //public string Scope { get; set; }
            if (attributes.ContainsKey($"{basePath}/Scope") && !String.IsNullOrEmpty(attributes[$"{basePath}/Scope"]))
            {
                Scope = Enum.Parse<S100_CatalogueScopeEnum>(attributes[$"{basePath}/Scope"], true);
            }

            //public string VersionNumber { get; set; }
            if (attributes.ContainsKey($"{basePath}/VersionNumber"))
            {
                VersionNumber = attributes[$"{basePath}/VersionNumber"];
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
            if (ProductSpecification == null || !ProductSpecification.IsInitialized)
            {
                Dictionary<string, string>
                    productSpecificationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProductSpecification/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (productSpecificationAttributes != null && productSpecificationAttributes.Count > 0)
                {
                    ProductSpecification = new S100_ProductSpecification();
                    ProductSpecification.Parse($"{basePath}/ProductSpecification", productSpecificationAttributes);
                }
            }

            //public S100_DigitalSignatureReference DigitalSignatureReference { get; set; }
            if (!DigitalSignatureReference.IsInitialized)
            {
                Dictionary<string, string>
                    digitalSignatureReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureReference/")).ToDictionary(kv => kv.Key, kv => kv.Value);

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

            //public bool CompressionFlag { get; set; }
            if (attributes.ContainsKey($"{basePath}/CompressionFlag"))
            {
                if (bool.TryParse(attributes[$"{basePath}/CompressionFlag"], out bool compressionFlag))
                {
                    CompressionFlag = compressionFlag;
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

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            FileName = string.Empty;
            Purpose = null;
            EditionNumber = null;
            Scope = null;
            VersionNumber = string.Empty;
            IssueDate = DateTime.MinValue;
            ProductSpecification = new S100_ProductSpecification();
            DigitalSignatureReference = new S100_DigitalSignatureReference();
            DigitalSignatureValue = [];
            CompressionFlag = false;
            DefaultLocale = new PT_Locale();
            OtherLocale = [];
        }
    }
}
