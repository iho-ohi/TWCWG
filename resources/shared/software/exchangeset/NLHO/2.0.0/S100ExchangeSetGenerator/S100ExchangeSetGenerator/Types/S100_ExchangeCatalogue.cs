using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Exceptions;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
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
        public virtual IS100_V5_DatasetDiscoveryMetadata[] DatasetDiscoveryMetadata { get; set; }

        /// <summary>
        ///     Metadata for the catalogue
        /// </summary>
        public virtual S100_CatalogueDiscoveryMetadata[] CatalogueDiscoveryMetadata { get; set; }

        /// <summary>
        ///     Exchange Catalogues may include or reference discovery metadata for the support files in the Exchange Set
        /// </summary>
        public virtual S100_SupportFileDiscoveryMetadata[] SupportFileDiscoveryMetadata { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public S100_ExchangeCatalogue()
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

            var identifierNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/Identifier", xmlNamespaceManager);
            if (identifierNode != null && Identifier != null)
            {
                Identifier.LoadDataIntoTemplateNode(ref identifierNode, xmlNamespaceManager);
            }

            var contactNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/Contact", xmlNamespaceManager);
            if (contactNode != null && Contact != null)
            {
                Contact.LoadDataIntoTemplateNode(ref contactNode, xmlNamespaceManager);
            }

            var productSpecificationNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/ProductSpecification", xmlNamespaceManager);
            if (productSpecificationNode != null && ProductSpecification != null)
            {
                ProductSpecification.LoadDataIntoTemplateNode(ref productSpecificationNode, xmlNamespaceManager);
            }

            var defaultLocaleNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/DefaultLocale", xmlNamespaceManager);
            if (defaultLocaleNode != null && DefaultLocale != null)
            {
                DefaultLocale.LoadDataIntoTemplateNode(ref defaultLocaleNode, xmlNamespaceManager);  
            }

            var otherLocaleNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/OtherLocale", xmlNamespaceManager);
            if (otherLocaleNode != null && OtherLocale != null && OtherLocale.Length > 0 && otherLocaleNode.ParentNode != null)
            {
                bool first = true;
                foreach(var locale in OtherLocale)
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

            var exchangeCatalogueNameNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/ExchangeCatalogueName", xmlNamespaceManager);
            if (exchangeCatalogueNameNode != null && !String.IsNullOrEmpty(ExchangeCatalogueName))
            {
                exchangeCatalogueNameNode.InnerText = ExchangeCatalogueName;
            }

            var exchangeCatalogueDescriptionNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/ExchangeCatalogueDescription", xmlNamespaceManager);
            if (exchangeCatalogueDescriptionNode != null && !String.IsNullOrEmpty(ExchangeCatalogueDescription))
            {
                exchangeCatalogueDescriptionNode.InnerText = ExchangeCatalogueDescription;
            }

            var exchangeCatalogueCommentNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/ExchangeCatalogueComment", xmlNamespaceManager);
            if (exchangeCatalogueCommentNode != null && !String.IsNullOrEmpty(ExchangeCatalogueComment))
            {
                exchangeCatalogueCommentNode.InnerText = ExchangeCatalogueComment;
            }

            var certificateContainerNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/CertificateContainer", xmlNamespaceManager);
            if (certificateContainerNode != null && CertificateContainer != null && CertificateContainer.Length > 0 && certificateContainerNode.ParentNode != null)
            {
                bool first = true;
                foreach(var container in CertificateContainer)
                {
                    if (!first)
                    {
                        XmlNode tempNode = certificateContainerNode.CloneNode(true);
                        container.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        certificateContainerNode.ParentNode?.InsertAfter(tempNode, certificateContainerNode);
                    }
                    else
                    {
                        container.LoadDataIntoTemplateNode(ref certificateContainerNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var dataServerIdentifierNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/DataServerIdentifier", xmlNamespaceManager);
            if (dataServerIdentifierNode != null && !String.IsNullOrEmpty(DataServerIdentifier))
            {
                dataServerIdentifierNode.InnerText = DataServerIdentifier;
            }

            var compressionFlagNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/CompressionFlag", xmlNamespaceManager);
            if (compressionFlagNode != null && CompressionFlag != null)
            {
                compressionFlagNode.InnerText = (bool)CompressionFlag ? "true" : "false";
            }

            var sourceMediaNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/SourceMedia", xmlNamespaceManager);
            if (sourceMediaNode != null && !String.IsNullOrEmpty(SourceMedia))
            {
                sourceMediaNode.InnerText = SourceMedia;
            }

            var replacedDataNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/ReplacedData", xmlNamespaceManager);
            if (replacedDataNode != null && ReplacedData != null)
            {
                replacedDataNode.InnerText = (bool)ReplacedData ? "true" : "false";
            }

            var dataReplacementNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/DataReplacement", xmlNamespaceManager);
            if (dataReplacementNode != null && !String.IsNullOrEmpty(DataReplacement))
            {
                dataReplacementNode.InnerText = DataReplacement;
            }

            var catalogueDiscoveryMetadataNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/CatalogueDiscoveryMetadata", xmlNamespaceManager);
            if (catalogueDiscoveryMetadataNode != null && CatalogueDiscoveryMetadata.Length > 0 && catalogueDiscoveryMetadataNode.ParentNode != null)
            {
                bool first = true;
                foreach (var catalogueDiscoveryMetadataItem in CatalogueDiscoveryMetadata)
                {
                    if (!first)
                    {
                        XmlNode tempNode = catalogueDiscoveryMetadataNode.CloneNode(true);
                        catalogueDiscoveryMetadataItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        catalogueDiscoveryMetadataNode.ParentNode?.InsertAfter(tempNode, catalogueDiscoveryMetadataNode);
                    }
                    else
                    {
                        catalogueDiscoveryMetadataItem.LoadDataIntoTemplateNode(ref catalogueDiscoveryMetadataNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var supportFileDiscoveryMetadataNode = node.SelectSingleNode("/Metadata/MetadataElements/ExchangeCatalogue/SupportFileDiscoveryMetadata", xmlNamespaceManager);
            if (supportFileDiscoveryMetadataNode != null && SupportFileDiscoveryMetadata.Length > 0 && supportFileDiscoveryMetadataNode.ParentNode != null)
            {
                bool first = true;
                foreach (var supportFileDiscoveryMetadataItem in SupportFileDiscoveryMetadata)
                {
                    if (!first)
                    {
                        XmlNode tempNode = supportFileDiscoveryMetadataNode.CloneNode(true);
                        supportFileDiscoveryMetadataItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        supportFileDiscoveryMetadataNode.ParentNode?.InsertAfter(tempNode, supportFileDiscoveryMetadataNode);
                    }
                    else
                    {
                        supportFileDiscoveryMetadataItem.LoadDataIntoTemplateNode(ref supportFileDiscoveryMetadataNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            return true;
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public override void ReadXml(XmlReader reader)
        {
            switch (reader.LocalName)
            {
                case "identifier":
                    Identifier = new S100_ExchangeCatalogueIdentifier
                    {
                        NamespacePrefix = NamespacePrefix,
                        NamespaceUri = NamespaceUri
                    };
                    Identifier.ReadXml(reader);
                    break;

                case "contact":
                    Contact = new S100_CataloguePointOfContact
                    {
                        NamespacePrefix = NamespacePrefix,
                        NamespaceUri = NamespaceUri
                    };
                    Contact.ReadXml(reader);
                    break;

                case "productSpecification":
                    ProductSpecification = new S100_ProductSpecification
                    {
                        NamespacePrefix = NamespacePrefix,
                        NamespaceUri = NamespaceUri
                    };
                    ProductSpecification.ReadXml(reader);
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
                    OtherLocale = otherLocales.ToArray();
                    break;

                case "exchangeCatalogueName":
                    ExchangeCatalogueName = GcoReader.ReadCharacterStringWrapper(reader);
                    break;

                case "exchangeCatalogueDescription":
                    ExchangeCatalogueDescription = GcoReader.ReadCharacterStringWrapper(reader) ?? string.Empty;
                    break;

                case "exchangeCatalogueComment":
                    ExchangeCatalogueComment = GcoReader.ReadCharacterStringWrapper(reader);
                    break;

                case "certificateContainer":
                    var certificateContainers = new List<S100_SE_CertificateContainer>();
                    var certificateContainer = new S100_SE_CertificateContainer
                    {
                        NamespacePrefix = NamespacePrefix,
                        NamespaceUri = NamespaceUri
                    };
                    certificateContainers.Add(certificateContainer);
                    CertificateContainer = certificateContainers.ToArray();
                    break;

                case "dataServerIdentifier":
                    DataServerIdentifier = reader.ReadElementContentAsString();
                    break;

                case "compressionFlag":
                    CompressionFlag = reader.ReadElementContentAsBoolean();
                    break;

                case "sourceMedia":
                    SourceMedia = reader.ReadElementContentAsString();
                    break;

                case "replacedData":
                    ReplacedData = reader.ReadElementContentAsBoolean();
                    break;

                case "dataReplacement":
                    DataReplacement = reader.ReadElementContentAsString();
                    break;

                case "catalogueDiscoveryMetadata":
                    var catalogueDiscoveryMetadatas = new List<S100_CatalogueDiscoveryMetadata>();
                    var catalogueDiscoveryMetadata = new S100_CatalogueDiscoveryMetadata
                    {
                        NamespacePrefix = NamespacePrefix,
                        NamespaceUri = NamespaceUri
                    };

                    try
                    {
                        catalogueDiscoveryMetadata.ReadXml(reader);
                        catalogueDiscoveryMetadatas.Add(catalogueDiscoveryMetadata);
                        CatalogueDiscoveryMetadata = [.. catalogueDiscoveryMetadatas];
                    }
                    catch (EmptyXmlElementException)
                    {
                        // ignore this exception, just skip processing
                    }
                    break;

                case "supportFileDiscoveryMetadata":
                    var supportFileDiscoveryMetadatas = new List<S100_SupportFileDiscoveryMetadata>();
                    var supportFileDiscoveryMetadata = new S100_SupportFileDiscoveryMetadata
                    {
                        NamespacePrefix = NamespacePrefix,
                        NamespaceUri = NamespaceUri
                    };

                    try
                    {
                        supportFileDiscoveryMetadata.ReadXml(reader);
                        supportFileDiscoveryMetadatas.Add(supportFileDiscoveryMetadata);
                        SupportFileDiscoveryMetadata = [.. supportFileDiscoveryMetadatas];
                    }
                    catch (EmptyXmlElementException)
                    {
                        // ignore this exception, just skip processing
                    }
                    break;

                default:
                    reader.Skip();
                    break;
            }
        }

        /// <summary>
        ///     Resets data structures
        /// </summary>
        public override void Reset()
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            WriteNamespacesXml(writer);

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

            if (DefaultLocale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "defaultLocale", NamespaceUri);
                DefaultLocale.NamespacePrefix = "lan";
                DefaultLocale.NamespaceUri = "http://standards.iso.org/iso/19115/-3/lan/1.0";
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

            //public string? ExchangeCatalogueName { get; set; }
            if (!String.IsNullOrEmpty(ExchangeCatalogueName))
            {
                writer.WriteStartElement(NamespacePrefix, "exchangeCatalogueName", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(ExchangeCatalogueName);
                writer.WriteEndElement();

                writer.WriteEndElement();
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

            //public bool? CompressionFlag { get; set; }
            if (CompressionFlag != null)
            {
                writer.WriteStartElement(NamespacePrefix, "compressionFlag", NamespaceUri);
                writer.WriteString(CompressionFlag == true ? "true" : "false");
                writer.WriteEndElement();
            }

            //public string? SourceMedia { get; set; }
            if (!String.IsNullOrEmpty(SourceMedia))
            {
                writer.WriteStartElement(NamespacePrefix, "sourceMedia", NamespaceUri);
                writer.WriteString(SourceMedia);
                writer.WriteEndElement();
            }

            //public bool? ReplacedData { get; set; }
            if (ReplacedData != null)
            {
                writer.WriteStartElement(NamespacePrefix, "replacedData", NamespaceUri);
                writer.WriteString(ReplacedData == true ? "true" : "false");
                writer.WriteEndElement();
            }

            //public string? DataReplacement { get; set; }
            if (!String.IsNullOrEmpty(DataReplacement))
            {
                writer.WriteStartElement(NamespacePrefix, "dataReplacement", NamespaceUri);
                writer.WriteString(DataReplacement);
                writer.WriteEndElement();
            }

            //public IS111_DatasetDiscoveryMetadata[] DatasetDiscoveryMetadata { get; set; }
            if (DatasetDiscoveryMetadata != null && DatasetDiscoveryMetadata.Length > 0)
            {
                writer.WriteStartElement(NamespacePrefix, "datasetDiscoveryMetadata", NamespaceUri);
                foreach (IS100_V5_DatasetDiscoveryMetadata datasetDiscoveryMetadata in DatasetDiscoveryMetadata)
                {
                    datasetDiscoveryMetadata.NamespacePrefix = "S111XC";
                    datasetDiscoveryMetadata.NamespaceUri = "http://www.iho.int/s111/1.0/xc";
                    datasetDiscoveryMetadata.WriteXml(writer);
                }
                writer.WriteEndElement();
             }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "datasetDiscoveryMetadata", NamespaceUri);
                writer.WriteEndElement();
            }

            if (ExportFeatureCatalog)
            {
                //public S100_CatalogueDiscoveryMetadata[] CatalogueDiscoveryMetadata { get; set; }
                if (CatalogueDiscoveryMetadata != null && CatalogueDiscoveryMetadata.Length > 0)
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

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }
                
    }
}
