using S100ExchangeSetGenerator.Exceptions;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class S101_ExchangeCatalogue : S100_ExchangeCatalogue, IS101_ExchangeCatalogue
    {
        /// <summary>
        /// 
        /// </summary>
        public S101_ExchangeCatalogue()
        {
            Identifier = new S100_ExchangeCatalogueIdentifier();
            Contact = new S100_CataloguePointOfContact();
            ProductSpecification = null;
            DefaultLocale = null;
            OtherLocale = [];
            ExchangeCatalogueName = string.Empty;
            ExchangeCatalogueDescription = string.Empty;
            ExchangeCatalogueComment = null;
            SourceMedia = null;
            ReplacedData = null;
            DataReplacement = null;
            CertificateContainer = [];
            DataServerIdentifier = string.Empty;
            DatasetDiscoveryMetadata = [];
            CatalogueDiscoveryMetadata = [];
            SupportFileDiscoveryMetadata = [];

            NamespacePrefix = "S100XC";
            NamespaceUri = "http://www.iho.int/s100/xc/5.2";

            IsInitialized = false;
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

            if (!base.LoadDataIntoTemplateNode(ref node, xmlNamespaceManager))
            {
                return false;
            }

            var datasetDiscoveryMetadataNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/DatasetDiscoveryMetadata", xmlNamespaceManager);
            if (datasetDiscoveryMetadataNode != null && DatasetDiscoveryMetadata.Length > 0 && datasetDiscoveryMetadataNode.ParentNode != null)
            {
                bool first = true;
                foreach (var datasetDiscoveryMetadataItem in DatasetDiscoveryMetadata)
                {
                    if (!first)
                    {
                        XmlNode tempNode = datasetDiscoveryMetadataNode.CloneNode(true);
                        datasetDiscoveryMetadataItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        datasetDiscoveryMetadataNode.ParentNode?.InsertAfter(tempNode, datasetDiscoveryMetadataNode);
                    }
                    else
                    {
                        datasetDiscoveryMetadataItem.LoadDataIntoTemplateNode(ref datasetDiscoveryMetadataNode, xmlNamespaceManager);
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
            reader.ReadStartElement();
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
                return;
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
                    case "datasetDiscoveryMetadata":
                        var datasetDiscoveryMetadatas = DatasetDiscoveryMetadata.ToList();
                        var datasetDiscoveryMetadata = new S101_DatasetDiscoveryMetadata
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };

                        try
                        {
                            datasetDiscoveryMetadata.ReadXml(reader);
                            datasetDiscoveryMetadatas.Add(datasetDiscoveryMetadata);
                            DatasetDiscoveryMetadata = [.. datasetDiscoveryMetadatas];
                        }
                        catch (EmptyXmlElementException)
                        {
                            // ignore this exception, just skip processing
                        }
                        break;

                    default:
                        base.ReadXml(reader);
                        break;
                }
            }

            reader.ReadEndElement();
        }

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="basePath">base path</param>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            if (attributes != null && attributes.Count > 0)
            {
                //public S101_DatasetDiscoveryMetadata[] DatasetDiscoveryMetadata { get; set; }
                Dictionary<string, string>
                    datasetDiscoveryMetadataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DatasetDiscoveryMetadata[")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (datasetDiscoveryMetadataAttributes != null && datasetDiscoveryMetadataAttributes.Count > 0)
                {
                    short i = 0;
                    do
                    {
                        datasetDiscoveryMetadataAttributes =
                            attributes.Where(itm => itm.Key.Contains($"{basePath}/DatasetDiscoveryMetadata[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                        if (datasetDiscoveryMetadataAttributes != null && datasetDiscoveryMetadataAttributes.Count > 0)
                        {
                            if (DatasetDiscoveryMetadata.Length > i)
                            {
                                DatasetDiscoveryMetadata[i].Parse($"{basePath}/DatasetDiscoveryMetadata[{i}]", datasetDiscoveryMetadataAttributes);
                            }
                            else
                            {
                                var s100_DatasetDiscoveryMetadata = new S101_DatasetDiscoveryMetadata();
                                s100_DatasetDiscoveryMetadata.Parse($"{basePath}/DatasetDiscoveryMetadata[{i}]", datasetDiscoveryMetadataAttributes);

                                var localDatasetDiscoveryMetadata = DatasetDiscoveryMetadata.ToList();
                                localDatasetDiscoveryMetadata.Add(s100_DatasetDiscoveryMetadata);
                                DatasetDiscoveryMetadata = localDatasetDiscoveryMetadata.ToArray();
                            }
                        }

                        i++;
                    }
                    while (datasetDiscoveryMetadataAttributes != null && datasetDiscoveryMetadataAttributes.Count > 0);
                }
                else
                {
                    datasetDiscoveryMetadataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DatasetDiscoveryMetadata/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                    if (datasetDiscoveryMetadataAttributes.Count > 0)
                    {
                        var s100_DatasetDiscoveryMetadata = new S101_DatasetDiscoveryMetadata();
                        s100_DatasetDiscoveryMetadata.Parse($"{basePath}/DatasetDiscoveryMetadata", datasetDiscoveryMetadataAttributes);

                        var localDatasetDiscoveryMetadata = DatasetDiscoveryMetadata.ToList();
                        localDatasetDiscoveryMetadata.Add(s100_DatasetDiscoveryMetadata);
                        DatasetDiscoveryMetadata = localDatasetDiscoveryMetadata.ToArray();
                    }
                }

                if (!IsInitialized)
                {
                    //public S100_SupportFileDiscoveryMetadata[] SupportFileDiscoveryMetadata { get; set; }
                    Dictionary<string, string>
                      supportFileDiscoveryMetadataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SupportFileDiscoveryMetadata[")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (supportFileDiscoveryMetadataAttributes != null && supportFileDiscoveryMetadataAttributes.Count > 0)
                    {
                        short i = 0;
                        do
                        {
                            supportFileDiscoveryMetadataAttributes =
                                attributes.Where(itm => itm.Key.Contains($"{basePath}/SupportFileDiscoveryMetadata[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                            if (supportFileDiscoveryMetadataAttributes != null && supportFileDiscoveryMetadataAttributes.Count > 0)
                            {
                                if (SupportFileDiscoveryMetadata.Length > i)
                                {
                                    SupportFileDiscoveryMetadata[i].Parse($"{basePath}/SupportFileDiscoveryMetadata[{i}]", supportFileDiscoveryMetadataAttributes);
                                }
                                else
                                {
                                    var s100_SupportFileDiscoveryMetadata = new S100_SupportFileDiscoveryMetadata();
                                    s100_SupportFileDiscoveryMetadata.Parse($"{basePath}/SupportFileDiscoveryMetadata[{i}]", supportFileDiscoveryMetadataAttributes);

                                    var localSupportFileDiscoveryMetadata = SupportFileDiscoveryMetadata.ToList();
                                    localSupportFileDiscoveryMetadata.Add(s100_SupportFileDiscoveryMetadata);
                                    SupportFileDiscoveryMetadata = localSupportFileDiscoveryMetadata.ToArray();
                                }
                            }

                            i++;
                        }
                        while (supportFileDiscoveryMetadataAttributes != null && supportFileDiscoveryMetadataAttributes.Count > 0);
                    }
                    else
                    {
                        supportFileDiscoveryMetadataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SupportFileDiscoveryMetadata/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                        if (supportFileDiscoveryMetadataAttributes.Count > 0)
                        {
                            var s100_SupportFileDiscoveryMetadata = new S100_SupportFileDiscoveryMetadata();
                            s100_SupportFileDiscoveryMetadata.Parse($"{basePath}/SupportFileDiscoveryMetadata", supportFileDiscoveryMetadataAttributes);

                            var localSupportFileDiscoveryMetadata = SupportFileDiscoveryMetadata.ToList();
                            localSupportFileDiscoveryMetadata.Add(s100_SupportFileDiscoveryMetadata);
                            SupportFileDiscoveryMetadata = localSupportFileDiscoveryMetadata.ToArray();
                        }
                    }

                    //public S100_CatalogueDiscoveryMetadata[] CatalogueDiscoveryMetadata { get; set; }
                    Dictionary<string, string>
                        catalogueDiscoveryMetadataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/CatalogueDiscoveryMetadata[")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (catalogueDiscoveryMetadataAttributes != null && catalogueDiscoveryMetadataAttributes.Count > 0)
                    {
                        short i = 0;
                        do
                        {
                            catalogueDiscoveryMetadataAttributes =
                                attributes.Where(itm => itm.Key.Contains($"{basePath}/CatalogueDiscoveryMetadata[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                            if (catalogueDiscoveryMetadataAttributes != null && catalogueDiscoveryMetadataAttributes.Count > 0)
                            {
                                if (CatalogueDiscoveryMetadata.Length > i)
                                {
                                    CatalogueDiscoveryMetadata[i].Parse($"{basePath}/CatalogueDiscoveryMetadata[{i}]", catalogueDiscoveryMetadataAttributes);
                                }
                                else
                                {
                                    var s100_CatalogueDiscoveryMetadata = new S100_CatalogueDiscoveryMetadata();
                                    s100_CatalogueDiscoveryMetadata.Parse($"{basePath}/CatalogueDiscoveryMetadata[{i}]", catalogueDiscoveryMetadataAttributes);

                                    var localCatalogueDiscoveryMetadata = CatalogueDiscoveryMetadata.ToList();
                                    localCatalogueDiscoveryMetadata.Add(s100_CatalogueDiscoveryMetadata);
                                    CatalogueDiscoveryMetadata = localCatalogueDiscoveryMetadata.ToArray();
                                }
                            }

                            i++;
                        }
                        while (catalogueDiscoveryMetadataAttributes != null && catalogueDiscoveryMetadataAttributes.Count > 0);
                    }
                    else
                    {
                        catalogueDiscoveryMetadataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/CatalogueDiscoveryMetadata/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                        if (catalogueDiscoveryMetadataAttributes.Count > 0)
                        {
                            var s100_CatalogueDiscoveryMetadata = new S100_CatalogueDiscoveryMetadata();
                            s100_CatalogueDiscoveryMetadata.Parse($"{basePath}/CatalogueDiscoveryMetadata", catalogueDiscoveryMetadataAttributes);

                            var localCatalogueDiscoveryMetadata = CatalogueDiscoveryMetadata.ToList();
                            localCatalogueDiscoveryMetadata.Add(s100_CatalogueDiscoveryMetadata);
                            CatalogueDiscoveryMetadata = localCatalogueDiscoveryMetadata.ToArray();
                        }
                    }

                    if (!Identifier.IsInitialized)
                    {
                        Dictionary<string, string>
                            identifierAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Identifier/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                        if (identifierAttributes != null && identifierAttributes.Count > 0)
                        {
                            Identifier.Parse($"{basePath}/Identifier", identifierAttributes);
                        }
                    }

                    if (!Contact.IsInitialized)
                    {
                        Dictionary<string, string>
                            contactAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Contact/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                        if (contactAttributes != null && contactAttributes.Count > 0)
                        {
                            Contact.Parse($"{basePath}/Contact", contactAttributes);
                        }
                    }

                    if (ProductSpecification == null || !ProductSpecification.IsInitialized)
                    {
                        Dictionary<string, string>
                            productspecificationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProductSpecification/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                        if (productspecificationAttributes != null && productspecificationAttributes.Count > 0)
                        {
                            ProductSpecification = new S100_ProductSpecification();
                            ProductSpecification.Parse($"{basePath}/ProductSpecification", productspecificationAttributes);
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

                    if (attributes.ContainsKey($"{basePath}/ExchangeCatalogueDescription"))
                    {
                        ExchangeCatalogueDescription = attributes[$"{basePath}/ExchangeCatalogueDescription"];
                    }

                    if (attributes.ContainsKey($"{basePath}/ExchangeCatalogueComment"))
                    {
                        ExchangeCatalogueComment = attributes[$"{basePath}/ExchangeCatalogueComment"];
                    }

                    //public S100_SE_CertificateContainer[] Certificates { get; set; }
                    Dictionary<string, string>
                       certificateContainerAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/CertificateContainer[")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (certificateContainerAttributes != null && certificateContainerAttributes.Count > 0)
                    {
                        short i = 0;
                        do
                        {
                            certificateContainerAttributes =
                                attributes.Where(itm => itm.Key.Contains($"{basePath}/CertificateContainer[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                            if (certificateContainerAttributes != null && certificateContainerAttributes.Count > 0)
                            {
                                if (CertificateContainer.Length > i)
                                {
                                    CertificateContainer[i].Parse($"{basePath}/CertificateContainer[{i}]", certificateContainerAttributes);
                                }
                                else
                                {
                                    var certificateContainer = new S100_SE_CertificateContainer();
                                    certificateContainer.Parse($"{basePath}/CertificateContainer[{i}]", certificateContainerAttributes);

                                    var localCertificateContainer = CertificateContainer.ToList();
                                    localCertificateContainer.Add(certificateContainer);
                                    CertificateContainer = localCertificateContainer.ToArray();
                                }
                            }

                            i++;
                        }
                        while (certificateContainerAttributes != null && certificateContainerAttributes.Count > 0);
                    }
                    else
                    {
                        certificateContainerAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/CertificateContainer/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                        if (certificateContainerAttributes.Count > 0)
                        {
                            var certificateContainer = new S100_SE_CertificateContainer();
                            certificateContainer.Parse($"{basePath}/CertificateContainer", certificateContainerAttributes);

                            var localCertificateContainer = CertificateContainer.ToList();
                            localCertificateContainer.Add(certificateContainer);
                            CertificateContainer = localCertificateContainer.ToArray();
                        }
                    }

                    if (attributes.ContainsKey($"{basePath}/DataServerIdentifier"))
                    {
                        DataServerIdentifier = attributes[$"{basePath}/DataServerIdentifier"];
                    }

                    if (attributes.ContainsKey($"{basePath}/CompressionFlag") && bool.TryParse(attributes[$"{basePath}/CompressionFlag"], out bool compressionFlag))
                    {
                        CompressionFlag = compressionFlag;
                    }

                    if (attributes.ContainsKey($"{basePath}/SourceMedia"))
                    {
                        SourceMedia = attributes[$"{basePath}/CompressionFlag"];
                    }

                    if (attributes.ContainsKey($"{basePath}/ReplacedData") && bool.TryParse(attributes[$"{basePath}/ReplacedData"], out bool replacedData))
                    {
                        ReplacedData = replacedData;
                    }

                    if (attributes.ContainsKey($"{basePath}/DataReplacement"))
                    {
                        DataReplacement = attributes[$"{basePath}/DataReplacement"];
                    }

                    IsInitialized = true;
                }
            }
        }

        /// <summary>
        ///     Writes XML
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_ExchangeCatalogue", writer);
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

            WriteNamespacesXml(writer);

            //public S100_ExchangeCatalogueIdentifier Identifier { get; set; }
            if (Identifier != null)
            {
                Identifier.NamespacePrefix = NamespacePrefix;
                Identifier.NamespaceUri = NamespaceUri;
                Identifier.WriteXml("identifier", writer);
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "identifier", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public S100_CataloguePointOfContact Contact { get; set; }
            if (Contact != null)
            {
                Contact.NamespacePrefix = NamespacePrefix;
                Contact.NamespaceUri = NamespaceUri;
                Contact.WriteXml("contact", writer);
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "contact", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public S100_ProductSpecification? ProductSpecification { get; set; }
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

            //public PT_Locale? DefaultLocale { get; set; }
            if (DefaultLocale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "defaultLocale", NamespaceUri);
                DefaultLocale.NamespacePrefix = "lan";
                DefaultLocale.NamespaceUri = "http://standards.iso.org/iso/19115/-3/lan/1.0";
                DefaultLocale.WriteXml(writer);
                writer.WriteEndElement();
            }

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

            //public string ExchangeCatalogueDescription { get; set; }
            if (!String.IsNullOrEmpty(ExchangeCatalogueDescription))
            {
                writer.WriteStartElement(NamespacePrefix, "exchangeCatalogueDescription", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(ExchangeCatalogueDescription);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public string? ExchangeCatalogueComment { get; set; }
            if (!String.IsNullOrEmpty(ExchangeCatalogueComment))
            {
                writer.WriteStartElement(NamespacePrefix, "exchangeCatalogueComment", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(ExchangeCatalogueComment);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public S100_SE_CertificateContainer[] Certificates { get; set; }
            if (CertificateContainer.Length > 0)
            {
                foreach (S100_SE_CertificateContainer certificateContainer in CertificateContainer)
                {
                    writer.WriteStartElement(NamespacePrefix, "certificates", NamespaceUri);

                    certificateContainer.NamespacePrefix = "S100SE";
                    certificateContainer.NamespaceUri = "http://www.iho.int/s100/se/5.2";
                    certificateContainer.WriteXml("", writer, false);

                    writer.WriteEndElement();
                }
            }

            // public string DataServerIdentifier { get; set; }
            if (!String.IsNullOrEmpty(DataServerIdentifier))
            {
                writer.WriteStartElement(NamespacePrefix, "dataServerIdentifier", NamespaceUri);
                writer.WriteString(DataServerIdentifier);
                writer.WriteEndElement();
            }

            //public S111_DatasetDiscoveryMetadata[] DatasetDiscoveryMetadata { get; set; }
            if (DatasetDiscoveryMetadata != null && DatasetDiscoveryMetadata.Length > 0)
            {
                writer.WriteStartElement(NamespacePrefix, "datasetDiscoveryMetadata", NamespaceUri);
                foreach (var datasetDiscoveryMetadata in DatasetDiscoveryMetadata)
                {
                    datasetDiscoveryMetadata.NamespacePrefix = NamespacePrefix;
                    datasetDiscoveryMetadata.NamespaceUri = NamespaceUri;
                    datasetDiscoveryMetadata.WriteXml(writer);
                }
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "datasetDiscoveryMetadata", NamespaceUri);
                writer.WriteEndElement();
            }

            //public S100_SupportFileDiscoveryMetadata[] SupportFileDiscoveryMetadata { get; set; }
            if (SupportFileDiscoveryMetadata != null && SupportFileDiscoveryMetadata.Length > 0 && !String.IsNullOrEmpty(SupportFileDiscoveryMetadata[0].FileName))
            {
                writer.WriteStartElement(NamespacePrefix, "supportFileDiscoveryMetadata", NamespaceUri);
                foreach (S100_SupportFileDiscoveryMetadata supportFileDiscoveryMetadata in SupportFileDiscoveryMetadata)
                {
                    supportFileDiscoveryMetadata.NamespacePrefix = NamespacePrefix;
                    supportFileDiscoveryMetadata.NamespaceUri = NamespaceUri;
                    supportFileDiscoveryMetadata.WriteXml(writer);
                }
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "supportFileDiscoveryMetadata", NamespaceUri);
                writer.WriteEndElement();
            }

            //public CatalogueDiscoveryMetadata[] CatalogueDiscoveryMetadata { get; set; }
            if (CatalogueDiscoveryMetadata != null && CatalogueDiscoveryMetadata.Length > 0)
            {
                if (ExportFeatureCatalog)
                {
                    writer.WriteStartElement(NamespacePrefix, "catalogueDiscoveryMetadata", NamespaceUri);
                    foreach (S100_CatalogueDiscoveryMetadata catalogueDiscoveryMetadata in CatalogueDiscoveryMetadata)
                    {
                        catalogueDiscoveryMetadata.NamespacePrefix = NamespacePrefix;
                        catalogueDiscoveryMetadata.NamespaceUri = NamespaceUri;
                        catalogueDiscoveryMetadata.WriteXml(writer);
                    }
                    writer.WriteEndElement();
                }
                else
                {
                    writer.WriteStartElement(NamespacePrefix, "catalogueDiscoveryMetadata", NamespaceUri);
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "catalogueDiscoveryMetadata", NamespaceUri);
                writer.WriteEndElement();
            }

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }
    }
}
