using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class S100_ExchangeCatalogue : XmlAssist, IS100_ExchangeCatalogue
    {
        /// <summary>
        ///     Uniquely identifies this exchange catalogue
        /// </summary>
        public S100_ExchangeCatalogueIdentifier Identifier { get; set; }

        /// <summary>
        ///     Details about the issuer of this exchange catalogue
        /// </summary>
        public S100_CataloguePointOfContact Contact { get; set; }

        /// <summary>
        ///     Details about the product specifications used for the datasets contained in the exchange catalogue
        /// </summary>
        public S100_ProductSpecification? ProductSpecification { get; set; }

        /// <summary>
        ///     Default language and character set used for all metadata records in this Exchange Catalogue
        /// </summary>
        public PT_Locale? DefaultLocale { get; set; }

        /// <summary>
        ///     Other languages and character sets used for the localized metadata records in this Exchange Catalogue 
        /// </summary>
        public PT_Locale[] OtherLocale { get; set; }

        /// <summary>
        ///     Catalogue Filename
        /// </summary>
        public string? ExchangeCatalogueName { get; set; }

        /// <summary>
        ///     Description of what the exchange catalogue contains
        /// </summary>
        public string ExchangeCatalogueDescription { get; set; }

        /// <summary>
        ///     Any additional information
        /// </summary>
        public string? ExchangeCatalogueComment { get; set; }

        /// <summary>
        ///    Signed public key certificates referred to by digital signatures in the Exchange Set 
        /// </summary>
        public S100_SE_CertificateContainer[] CertificateContainer { get; set; }

        /// <summary>
        ///     Identifies the data server for the permit
        /// </summary>
        public string DataServerIdentifier { get; set; }

        /// <summary>
        ///     Is the data compressed
        /// </summary>
        public bool? CompressionFlag { get; set; }

        /// <summary>
        ///     Distribution media
        /// </summary>
        public string? SourceMedia { get; set; }

        /// <summary>
        ///     If a data file is cancelled is it replaced 
        /// </summary>
        public bool? ReplacedData { get; set; }

        /// <summary>
        ///     Cell name
        /// </summary>
        public string? DataReplacement { get; set; }

        /// <summary>
        ///     Exchange catalogues may include or reference discovery metadata for the datasets in the exchange sets
        /// </summary>
        public IS100_V5_DatasetDiscoveryMetadata[] DatasetDiscoveryMetadata { get; set; }

        /// <summary>
        ///     Metadata for the catalogue
        /// </summary>
        public S100_CatalogueDiscoveryMetadata[] CatalogueDiscoveryMetadata { get; set; }

        /// <summary>
        ///     Exchange Catalogues may include or reference discovery metadata for the support files in the Exchange Set
        /// </summary>
        public S100_SupportFileDiscoveryMetadata[] SupportFileDiscoveryMetadata { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public S100_ExchangeCatalogue()
        {
            Identifier = new S100_ExchangeCatalogueIdentifier();
            Contact = new S100_CataloguePointOfContact();
            ProductSpecification = null;
            DefaultLocale = null;
            OtherLocale = Array.Empty<PT_Locale>();
            ExchangeCatalogueName = string.Empty;
            ExchangeCatalogueDescription = string.Empty;
            ExchangeCatalogueComment = null;
            SourceMedia = null;
            ReplacedData = null;
            DataReplacement = null;
            CertificateContainer = Array.Empty<S100_SE_CertificateContainer>();
            DataServerIdentifier = string.Empty;
            DatasetDiscoveryMetadata = Array.Empty<S100_V5_DatasetDiscoveryMetadata>();
            CatalogueDiscoveryMetadata = Array.Empty<S100_CatalogueDiscoveryMetadata>();
            SupportFileDiscoveryMetadata = Array.Empty<S100_SupportFileDiscoveryMetadata>();

            NamespacePrefix = "S100XC";
            NamespaceUrl = "http://www.iho.int/s100/xc/5.2";

            IsInitialized = false;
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
            WriteXml("S100_ExchangeCatalogue", writer);
        }

        /// <summary>
        ///     Wrties XML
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

            WriteNamespacesXml(writer);

            if (Identifier != null)
            {
                Identifier.NamespacePrefix = NamespacePrefix;
                Identifier.NamespaceUrl = NamespaceUrl;
                Identifier.WriteXml("identifier", writer);
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "identifier", NamespaceUrl);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            if (Contact != null)
            {
                Contact.NamespacePrefix = NamespacePrefix;
                Contact.NamespaceUrl = NamespaceUrl;
                Contact.WriteXml("contact", writer);
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "contact", NamespaceUrl);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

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

            if (DefaultLocale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "defaultLocale", NamespaceUrl);
                DefaultLocale.NamespacePrefix = "lan";
                DefaultLocale.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/lan/1.0";
                DefaultLocale.WriteXml(writer);
                writer.WriteEndElement();
            }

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

            //public string? ExchangeCatalogueName { get; set; }
            if (!String.IsNullOrEmpty(ExchangeCatalogueName))
            {
                writer.WriteStartElement(NamespacePrefix, "exchangeCatalogueName", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(ExchangeCatalogueName);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string ExchangeCatalogueDescription { get; set; }
            if (!String.IsNullOrEmpty(ExchangeCatalogueDescription))
            {
                writer.WriteStartElement(NamespacePrefix, "exchangeCatalogueDescription", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(ExchangeCatalogueDescription);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string? ExchangeCatalogueComment { get; set; }
            if (!String.IsNullOrEmpty(ExchangeCatalogueComment))
            {
                writer.WriteStartElement(NamespacePrefix, "exchangeCatalogueComment", NamespaceUrl);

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
                    writer.WriteStartElement(NamespacePrefix, "certificates", NamespaceUrl);

                    certificateContainer.NamespacePrefix = "S100SE";
                    certificateContainer.NamespaceUrl = "http://www.iho.int/s100/se/5.2";
                    certificateContainer.WriteXml("", writer, false);

                    writer.WriteEndElement();
                }
            }

            // public string DataServerIdentifier { get; set; }
            if (!String.IsNullOrEmpty(DataServerIdentifier))
            {
                writer.WriteStartElement(NamespacePrefix, "dataServerIdentifier", NamespaceUrl);
                writer.WriteString(DataServerIdentifier);
                writer.WriteEndElement();
            }

            //public bool? CompressionFlag { get; set; }
            if (CompressionFlag != null)
            {
                writer.WriteStartElement(NamespacePrefix, "compressionFlag", NamespaceUrl);
                writer.WriteString(CompressionFlag == true ? "true" : "false");
                writer.WriteEndElement();
            }

            //public string? SourceMedia { get; set; }
            if (!String.IsNullOrEmpty(SourceMedia))
            {
                writer.WriteStartElement(NamespacePrefix, "sourceMedia", NamespaceUrl);
                writer.WriteString(SourceMedia);
                writer.WriteEndElement();
            }

            //public bool? ReplacedData { get; set; }
            if (ReplacedData != null)
            {
                writer.WriteStartElement(NamespacePrefix, "replacedData", NamespaceUrl);
                writer.WriteString(ReplacedData == true ? "true" : "false");
                writer.WriteEndElement();
            }

            //public string? DataReplacement { get; set; }
            if (!String.IsNullOrEmpty(DataReplacement))
            {
                writer.WriteStartElement(NamespacePrefix, "dataReplacement", NamespaceUrl);
                writer.WriteString(DataReplacement);
                writer.WriteEndElement();
            }

            //public IS111_DatasetDiscoveryMetadata[] DatasetDiscoveryMetadata { get; set; }
            if (DatasetDiscoveryMetadata != null && DatasetDiscoveryMetadata.Length > 0)
            {
                writer.WriteStartElement(NamespacePrefix, "datasetDiscoveryMetadata", NamespaceUrl);
                foreach (IS100_V5_DatasetDiscoveryMetadata datasetDiscoveryMetadata in DatasetDiscoveryMetadata)
                {
                    datasetDiscoveryMetadata.NamespacePrefix = "S111XC";
                    datasetDiscoveryMetadata.NamespaceUrl = "http://www.iho.int/s111/1.0/xc";
                    datasetDiscoveryMetadata.WriteXml(writer);
                }
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "datasetDiscoveryMetadata", NamespaceUrl);
                writer.WriteEndElement();
            }

            if (ExportFeatureCatalog)
            {
                //public S100_CatalogueDiscoveryMetadata[] CatalogueDiscoveryMetadata { get; set; }
                if (CatalogueDiscoveryMetadata != null && CatalogueDiscoveryMetadata.Length > 0)
                {
                    writer.WriteStartElement(NamespacePrefix, "catalogueDiscoveryMetadata", NamespaceUrl);
                    foreach (S100_CatalogueDiscoveryMetadata catalogueDiscoveryMetadata in CatalogueDiscoveryMetadata)
                    {
                        catalogueDiscoveryMetadata.NamespacePrefix = NamespacePrefix;
                        catalogueDiscoveryMetadata.NamespaceUrl = NamespaceUrl;
                        catalogueDiscoveryMetadata.WriteXml(writer);
                    }
                    writer.WriteEndElement();
                }
                else
                {
                    writer.WriteStartElement(NamespacePrefix, "catalogueDiscoveryMetadata", NamespaceUrl);
                    writer.WriteEndElement();
                }
            }

            //public S100_SupportFileDiscoveryMetadata[] SupportFileDiscoveryMetadata { get; set; }
            if (SupportFileDiscoveryMetadata != null && SupportFileDiscoveryMetadata.Length > 0 && String.IsNullOrEmpty(SupportFileDiscoveryMetadata[0].FileName) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "supportFileDiscoveryMetadata", NamespaceUrl);
                foreach (S100_SupportFileDiscoveryMetadata supportFileDiscoveryMetadata in SupportFileDiscoveryMetadata)
                {
                    supportFileDiscoveryMetadata.NamespacePrefix = NamespacePrefix;
                    supportFileDiscoveryMetadata.NamespaceUrl = NamespaceUrl;
                    supportFileDiscoveryMetadata.WriteXml(writer);
                }
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "supportFileDiscoveryMetadata", NamespaceUrl);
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
        /// <param name="basePath">base path</param>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            if (attributes != null && attributes.Count > 0)
            {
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
                                var s100_DatasetDiscoveryMetadata = new S100_V5_DatasetDiscoveryMetadata();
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
                        var s100_DatasetDiscoveryMetadata = new S100_V5_DatasetDiscoveryMetadata();
                        s100_DatasetDiscoveryMetadata.Parse($"{basePath}/DatasetDiscoveryMetadata", datasetDiscoveryMetadataAttributes);

                        var localDatasetDiscoveryMetadata = DatasetDiscoveryMetadata.ToList();
                        localDatasetDiscoveryMetadata.Add(s100_DatasetDiscoveryMetadata);
                        DatasetDiscoveryMetadata = localDatasetDiscoveryMetadata.ToArray();
                    }
                }

                if (!IsInitialized)
                {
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

                    if (!IsInitialized)
                    {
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
                                    var otherLocale = new PT_Locale();
                                    otherLocale.Parse($"{basePath}/OtherLocale[{i}]", otherLocaleAttributes);

                                    var localOtherLocale = OtherLocale.ToList();
                                    localOtherLocale.Add(otherLocale);
                                    OtherLocale = localOtherLocale.ToArray();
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
                                    var certificateContainer = new S100_SE_CertificateContainer();
                                    certificateContainer.Parse($"{basePath}/CertificateContainer[{i}]", certificateContainerAttributes);

                                    var localCertificateContainer = CertificateContainer.ToList();
                                    localCertificateContainer.Add(certificateContainer);
                                    CertificateContainer = localCertificateContainer.ToArray();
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

                        if (attributes.ContainsKey($"{basePath}/CompressionFlag"))
                        {
                            if (bool.TryParse(attributes[$"{basePath}/CompressionFlag"], out bool compressionFlag))
                            {
                                CompressionFlag = compressionFlag;
                            }
                        }

                        if (attributes.ContainsKey($"{basePath}/SourceMedia"))
                        {
                            SourceMedia = attributes[$"{basePath}/CompressionFlag"]; ;
                        }

                        if (attributes.ContainsKey($"{basePath}/ReplacedData"))
                        {
                            if (bool.TryParse(attributes[$"{basePath}/ReplacedData"], out bool replacedData))
                            {
                                ReplacedData = replacedData;
                            }
                        }

                        if (attributes.ContainsKey($"{basePath}/DataReplacement"))
                        {
                            DataReplacement = attributes[$"{basePath}/DataReplacement"]; ;
                        }

                        IsInitialized = true;
                    }
                }
            }
        }
    }
}