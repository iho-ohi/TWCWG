using S100ExchangeSetGenerator.Interface;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_Metadata : XmlAssist, IMD_Metadata
    {
        public MD_Identifier? MetadataIdentifier { get; set; }
        public PT_Locale? DefaultLocale { get; set; }
        public CI_Citation? ParentMetadata { get; set; }
        public CI_Responsibility[] Contact { get; set; }
        public CI_Date[] DateInfo { get; set; }
        public CI_Citation[] MetadataStandard { get; set; }
        public CI_Citation[] MetadataProfile { get; set; }
        public CI_Citation[] AlternativeMetadataReference { get; set; }
        public PT_Locale[] OtherLocale { get; set; }
        public CI_OnlineResource[] MetadataLinkage { get; set; }

        public MD_MaintenanceInformation? MaintenanceInformation { get; set; }
        public MD_DataIdentification[] IdentificationInformation { get; set; }
        public MD_Constraints[] MetadataConstraints { get; set; }
        public MD_Distribution[] DistributionInformation { get; set; }
        public MD_ContentInformation[] ContentInformation { get; set; }
        public MD_MetadataExtensionInformation[] MetadataExtensionInformation { get; set; }
        public MD_PortrayalCatalogueReference[] PortrayalCatalogueReference { get; set; }

        public LI_Lineage[] Lineage { get; set; }
        public MD_MetadataScope[] MetadataScope { get; set; }
        public MD_SpatialRepresentation[] SpatialRepresentation { get; set; }
        public MD_ReferenceSystem[] ReferenceSystem { get; set; }
        public MD_ApplicationSchemaInformation[] ApplicationSchemaInformation { get; set; }
        public DQ_DataQuality[] DataQuality { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_Metadata()
        {
            MetadataIdentifier = null;
            DefaultLocale = null;
            ParentMetadata = null;
            Contact = [];
            DateInfo = [];
            MetadataStandard = [];
            MetadataProfile = [];
            AlternativeMetadataReference = [];
            OtherLocale = [];
            MetadataLinkage = [];

            MaintenanceInformation = null;
            IdentificationInformation = [];
            MetadataConstraints = [];
            DistributionInformation = [];
            ContentInformation = [];
            MetadataExtensionInformation = [];
            PortrayalCatalogueReference = [];

            Lineage = [];
            MetadataScope = [];
            SpatialRepresentation = [];
            ReferenceSystem = [];
            ApplicationSchemaInformation = [];
            DataQuality = [];

            NamespacePrefix = "mdb";
            NamespaceUri = "http://standards.iso.org/iso/19115/-3/mdb/2.0";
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

            var metadataIdentifierNode = node.SelectSingleNode("/Metadata/MetadataElements/MD_MetaData/MetadataIdentifier", xmlNamespaceManager);
            if (metadataIdentifierNode != null && MetadataIdentifier != null)
            {
                MetadataIdentifier.LoadDataIntoTemplateNode(ref metadataIdentifierNode, xmlNamespaceManager);
            }

            var defaultLocaleNode = node.SelectSingleNode("/Metadata/MetadataElements/MD_MetaData/DefaultLocale", xmlNamespaceManager);
            if (defaultLocaleNode != null && DefaultLocale != null)
            {
                DefaultLocale.LoadDataIntoTemplateNode(ref defaultLocaleNode, xmlNamespaceManager);
            }

            var parentMetadataNode = node.SelectSingleNode("/Metadata/MetadataElements/MD_MetaData/ParentMetadata", xmlNamespaceManager);
            if (parentMetadataNode != null && ParentMetadata != null)
            {
                ParentMetadata.LoadDataIntoTemplateNode(ref parentMetadataNode, xmlNamespaceManager);
            }

            var contactNode = node.SelectSingleNode("/Metadata/MetadataElements/MD_MetaData/Contact", xmlNamespaceManager);
            if (contactNode != null && Contact != null && Contact.Length > 0 && contactNode.ParentNode != null)
            {
                bool first = true;
                foreach (var contactItem in Contact)
                {
                    if (!first)
                    {
                        XmlNode tempNode = contactNode.CloneNode(true);
                        contactItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        contactNode.ParentNode?.InsertAfter(tempNode, contactNode);
                    }
                    else
                    {
                        contactItem.LoadDataIntoTemplateNode(ref contactNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var dateInfoNode = node.SelectSingleNode("/Metadata/MetadataElements/MD_MetaData/DateInfo", xmlNamespaceManager);
            if (dateInfoNode !=null && DateInfo != null && DateInfo.Length > 0 && dateInfoNode.ParentNode != null)
            {
                bool first = true;
                foreach (var dateInfoItem in DateInfo)
                {
                    if (!first)
                    {
                        XmlNode tempNode = dateInfoNode.CloneNode(true);
                        dateInfoItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        dateInfoNode.ParentNode?.InsertAfter(tempNode, dateInfoNode);
                    }
                    else
                    {
                        dateInfoItem.LoadDataIntoTemplateNode(ref dateInfoNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var metadataStandardNode = node.SelectSingleNode("/Metadata/MetadataElements/MD_MetaData/MetadataStandard", xmlNamespaceManager);
            if (metadataStandardNode !=  null && MetadataStandard != null && MetadataStandard.Length > 0 && metadataStandardNode.ParentNode != null)
            {
                bool first = true;
                foreach (var metadataStandardItem in MetadataStandard)
                {
                    if (!first)
                    {
                        XmlNode tempNode = metadataStandardNode.CloneNode(true);
                        metadataStandardItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        metadataStandardNode.ParentNode?.InsertAfter(tempNode, metadataStandardNode);
                    }
                    else
                    {
                        metadataStandardItem.LoadDataIntoTemplateNode(ref metadataStandardNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var metadataProfileNode = node.SelectSingleNode("/Metadata/MetadataElements/MD_MetaData/MetadataProfile", xmlNamespaceManager);
            if (metadataProfileNode != null && MetadataProfile != null && MetadataProfile.Length > 0 && metadataProfileNode.ParentNode != null)
            {
                bool first = true;
                foreach (var metadataProfileItem in MetadataProfile)
                {
                    if (!first)
                    {
                        XmlNode tempNode = metadataProfileNode.CloneNode(true);
                        metadataProfileItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        metadataProfileNode.ParentNode?.InsertAfter(tempNode, metadataProfileNode);
                    }
                    else
                    {
                        metadataProfileItem.LoadDataIntoTemplateNode(ref metadataProfileNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var alternativeMetadataReferenceNode = node.SelectSingleNode("/Metadata/MetadataElements/MD_MetaData/AlternativeMetadataReference", xmlNamespaceManager);
            if (alternativeMetadataReferenceNode != null && AlternativeMetadataReference != null && AlternativeMetadataReference.Length > 0 && alternativeMetadataReferenceNode.ParentNode != null)
            {
                bool first = true;
                foreach (var alternativeMetadataReferenceItem in AlternativeMetadataReference)
                {
                    if (!first)
                    {
                        XmlNode tempNode = alternativeMetadataReferenceNode.CloneNode(true);
                        alternativeMetadataReferenceItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        alternativeMetadataReferenceNode.ParentNode?.InsertAfter(tempNode, alternativeMetadataReferenceNode);
                    }
                    else
                    {
                        alternativeMetadataReferenceItem.LoadDataIntoTemplateNode(ref alternativeMetadataReferenceNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var otherLocaleNode = node.SelectSingleNode("/Metadata/MetadataElements/MD_MetaData/OtherLocale", xmlNamespaceManager);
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

            var metadataLinkageNode = node.SelectSingleNode("MetadataLinkage", xmlNamespaceManager);
            if (metadataLinkageNode != null && MetadataLinkage != null && MetadataLinkage.Length > 0 && metadataLinkageNode.ParentNode != null)
            {
                bool first = true;
                foreach (var metadataLinkageItem in MetadataLinkage)
                {
                    if (!first)
                    {
                        XmlNode tempNode = metadataLinkageNode.CloneNode(true);
                        metadataLinkageItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        metadataLinkageNode.ParentNode?.InsertAfter(tempNode, metadataLinkageNode);
                    }
                    else
                    {
                        metadataLinkageItem.LoadDataIntoTemplateNode(ref metadataLinkageNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var maintenanceInformationNode = node.SelectSingleNode("MaintenanceInformation", xmlNamespaceManager);
            if (maintenanceInformationNode != null && MaintenanceInformation != null)
            {
                MaintenanceInformation.LoadDataIntoTemplateNode(ref maintenanceInformationNode, xmlNamespaceManager);
            }

            var identificationInformationNode = node.SelectSingleNode("IdentificationInformation", xmlNamespaceManager);
            if (identificationInformationNode != null && IdentificationInformation != null && IdentificationInformation.Length > 0 && identificationInformationNode.ParentNode != null)
            {
                bool first = true;
                foreach (var identificationInformationItem in IdentificationInformation)
                {
                    if (!first)
                    {
                        XmlNode tempNode = identificationInformationNode.CloneNode(true);
                        identificationInformationItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        identificationInformationNode.ParentNode?.InsertAfter(tempNode, identificationInformationNode);
                    }
                    else
                    {
                        identificationInformationItem.LoadDataIntoTemplateNode(ref identificationInformationNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var metadataConstraintsNode = node.SelectSingleNode("MetadataConstraints", xmlNamespaceManager);
            if (metadataConstraintsNode != null && MetadataConstraints != null && MetadataConstraints.Length > 0 && metadataConstraintsNode.ParentNode != null)
            {
                bool first = true;
                foreach (var metadataConstraintsItem in MetadataConstraints)
                {
                    if (!first)
                    {
                        XmlNode tempNode = metadataConstraintsNode.CloneNode(true);
                        metadataConstraintsItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        metadataConstraintsNode.ParentNode?.InsertAfter(tempNode, metadataConstraintsNode);
                    }
                    else
                    {
                        metadataConstraintsItem.LoadDataIntoTemplateNode(ref metadataConstraintsNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var distributionInformationNode = node.SelectSingleNode("DistributionInformation", xmlNamespaceManager);
            if (distributionInformationNode != null && DistributionInformation != null && DistributionInformation.Length > 0 && distributionInformationNode.ParentNode != null)
            {
                bool first = true;
                foreach (var distributionInformationItem in DistributionInformation)
                {
                    if (!first)
                    {
                        XmlNode tempNode = distributionInformationNode.CloneNode(true);
                        distributionInformationItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        distributionInformationNode.ParentNode?.InsertAfter(tempNode, distributionInformationNode);
                    }
                    else
                    {
                        distributionInformationItem.LoadDataIntoTemplateNode(ref distributionInformationNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var contentInformationNode = node.SelectSingleNode("ContentInformation", xmlNamespaceManager);
            if (contentInformationNode != null && ContentInformation != null && ContentInformation.Length > 0 && contentInformationNode.ParentNode != null)
            {
                bool first = true;
                foreach (var contentInformationItem in ContentInformation)
                {
                    if (!first)
                    {
                        XmlNode tempNode = contentInformationNode.CloneNode(true);
                        contentInformationItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        contentInformationNode.ParentNode?.InsertAfter(tempNode, contentInformationNode);
                    }
                    else
                    {
                        contentInformationItem.LoadDataIntoTemplateNode(ref contentInformationNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var metadataExtensionInformationNode = node.SelectSingleNode("MetadataExtensionInformation", xmlNamespaceManager);
            if (metadataExtensionInformationNode != null && MetadataExtensionInformation != null && MetadataExtensionInformation.Length > 0 && metadataExtensionInformationNode.ParentNode != null)
            {
                bool first = true;
                foreach (var metadataExtensionInformationItem in MetadataExtensionInformation)
                {
                    if (!first)
                    {
                        XmlNode tempNode = metadataExtensionInformationNode.CloneNode(true);
                        metadataExtensionInformationItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        metadataExtensionInformationNode.ParentNode?.InsertAfter(tempNode, metadataExtensionInformationNode);
                    }
                    else
                    {
                        metadataExtensionInformationItem.LoadDataIntoTemplateNode(ref metadataExtensionInformationNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var portrayalCatalogueReferenceNode = node.SelectSingleNode("PortrayalCatalogueReference", xmlNamespaceManager);
            if (portrayalCatalogueReferenceNode != null && PortrayalCatalogueReference != null && PortrayalCatalogueReference.Length > 0 && portrayalCatalogueReferenceNode.ParentNode != null)
            {
                bool first = true;
                foreach (var portrayalCatalogueReferenceItem in PortrayalCatalogueReference)
                {
                    if (!first)
                    {
                        XmlNode tempNode = portrayalCatalogueReferenceNode.CloneNode(true);
                        portrayalCatalogueReferenceItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        portrayalCatalogueReferenceNode.ParentNode?.InsertAfter(tempNode, portrayalCatalogueReferenceNode);
                    }
                    else
                    {
                        portrayalCatalogueReferenceItem.LoadDataIntoTemplateNode(ref portrayalCatalogueReferenceNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var lineageNode = node.SelectSingleNode("Lineage", xmlNamespaceManager);
            if (lineageNode != null && Lineage != null && Lineage.Length > 0 && lineageNode.ParentNode != null)
            {
                bool first = true;
                foreach (var lineageItem in Lineage)
                {
                    if (!first)
                    {
                        XmlNode tempNode = lineageNode.CloneNode(true);
                        lineageItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        lineageNode.ParentNode?.InsertAfter(tempNode, lineageNode);
                    }
                    else
                    {
                        lineageItem.LoadDataIntoTemplateNode(ref lineageNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var metadataScopeNode = node.SelectSingleNode("MetadataScope", xmlNamespaceManager);
            if (metadataScopeNode != null && MetadataScope != null && MetadataScope.Length > 0 && metadataScopeNode.ParentNode != null)
            {
                bool first = true;
                foreach (var metadataScopeItem in MetadataScope)
                {
                    if (!first)
                    {
                        XmlNode tempNode = metadataScopeNode.CloneNode(true);
                        metadataScopeItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        metadataScopeNode.ParentNode?.InsertAfter(tempNode, metadataScopeNode);
                    }
                    else
                    {
                        metadataScopeItem.LoadDataIntoTemplateNode(ref metadataScopeNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var spatialRepresentationNode = node.SelectSingleNode("SpatialRepresentation", xmlNamespaceManager);
            if (spatialRepresentationNode != null && SpatialRepresentation != null && SpatialRepresentation.Length > 0 && spatialRepresentationNode.ParentNode != null)
            {
                bool first = true;
                foreach (var spatialRepresentationItem in SpatialRepresentation)
                {
                    if (!first)
                    {
                        XmlNode tempNode = spatialRepresentationNode.CloneNode(true);
                        spatialRepresentationItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        spatialRepresentationNode.ParentNode?.InsertAfter(tempNode, spatialRepresentationNode);
                    }
                    else
                    {
                        spatialRepresentationItem.LoadDataIntoTemplateNode(ref spatialRepresentationNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var referenceSystemNode = node.SelectSingleNode("ReferenceSystem", xmlNamespaceManager);
            if (referenceSystemNode != null && ReferenceSystem != null && ReferenceSystem.Length > 0 && referenceSystemNode.ParentNode != null)
            {
                bool first = true;
                foreach (var referenceSystemItem in ReferenceSystem)
                {
                    if (!first)
                    {
                        XmlNode tempNode = referenceSystemNode.CloneNode(true);
                        referenceSystemItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        referenceSystemNode.ParentNode?.InsertAfter(tempNode, referenceSystemNode);
                    }
                    else
                    {
                        referenceSystemItem.LoadDataIntoTemplateNode(ref referenceSystemNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var applicationSchemaInformationNode = node.SelectSingleNode("ApplicationSchemaInformation", xmlNamespaceManager);
            if (applicationSchemaInformationNode != null && ApplicationSchemaInformation != null && ApplicationSchemaInformation.Length > 0 && applicationSchemaInformationNode.ParentNode != null)
            {
                bool first = true;
                foreach (var applicationSchemaInformationItem in ApplicationSchemaInformation)
                {
                    if (!first)
                    {
                        XmlNode tempNode = applicationSchemaInformationNode.CloneNode(true);
                        applicationSchemaInformationItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        applicationSchemaInformationNode.ParentNode?.InsertAfter(tempNode, applicationSchemaInformationNode);
                    }
                    else
                    {
                        applicationSchemaInformationItem.LoadDataIntoTemplateNode(ref applicationSchemaInformationNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var dataQualityNode = node.SelectSingleNode("DataQuality", xmlNamespaceManager);
            if (dataQualityNode != null && DataQuality != null && DataQuality.Length > 0 && dataQualityNode.ParentNode != null)
            {
                bool first = true;
                foreach (var dataQualityItem in DataQuality)
                {
                    if (!first)
                    {
                        XmlNode tempNode = dataQualityNode.CloneNode(true);
                        dataQualityItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        dataQualityNode.ParentNode?.InsertAfter(tempNode, dataQualityNode);
                    }
                    else
                    {
                        dataQualityItem.LoadDataIntoTemplateNode(ref dataQualityNode, xmlNamespaceManager);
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
        /// <exception cref="NotImplementedException"></exception>
        public override void ReadXml(XmlReader reader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("MD_Metadata", writer);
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

            WriteNamespacesXml(writer);

            //public MD_Identifier? MetadataIdentifier { get; set; }
            if (MetadataIdentifier != null)
            {
                writer.WriteStartElement(NamespacePrefix, "metadataIdentifier", NamespaceUri);
                MetadataIdentifier.NamespacePrefix = "mcc";
                MetadataIdentifier.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mcc/1.0";
                MetadataIdentifier.WriteXml(writer);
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

            //public CI_Citation? ParentMetadata { get; set; }
            if (ParentMetadata != null)
            {
                writer.WriteStartElement(NamespacePrefix, "parentMetadata", NamespaceUri);
                ParentMetadata.NamespaceUri = NamespaceUri;
                ParentMetadata.NamespacePrefix = NamespacePrefix;
                ParentMetadata.WriteXml(writer);
                writer.WriteEndElement();
            }

            //public CI_Responsibility[] Contact { get; set; }
            writer.WriteStartElement(NamespacePrefix, "contact", NamespaceUri);
            if (Contact != null && Contact.Length > 0)
            {
                foreach(CI_Responsibility contact in Contact)
                {
                    contact.NamespacePrefix = "cit";
                    contact.NamespaceUri = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                    contact.WriteXml(writer);
                }
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", "http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public CI_Date[] DateInfo { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dateInfo", NamespaceUri);
            if (DateInfo != null)
            {
                foreach(CI_Date dateInfo in DateInfo)
                {
                    dateInfo.NamespacePrefix = "cit";
                    dateInfo.NamespaceUri = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                    dateInfo.WriteXml(writer);
                }
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", "http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public CI_Citation[] MetadataStandard { get; set; }
            if (MetadataStandard != null && MetadataStandard.Length > 0)
            {
                foreach (CI_Citation metadataStandard in MetadataStandard)
                {
                    writer.WriteStartElement(NamespacePrefix, "metadataStandard", NamespaceUri);
                    metadataStandard.NamespacePrefix = "cit";
                    metadataStandard.NamespaceUri = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                    metadataStandard.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public CI_Citation[] MetadataProfile { get; set; }
            if (MetadataProfile != null && MetadataProfile.Length > 0)
            {
                foreach (var metadataProfile in MetadataProfile)
                {
                    writer.WriteStartElement(NamespacePrefix, "metadataProfile", NamespaceUri);
                    metadataProfile.NamespacePrefix = "cit";
                    metadataProfile.NamespaceUri = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                    metadataProfile.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public CI_Citation[] AlternativeMetadataReference { get; set; }
            if (AlternativeMetadataReference != null && AlternativeMetadataReference.Length > 0)
            {
                foreach (var alternativeMetadataReference in AlternativeMetadataReference)
                {
                    writer.WriteStartElement(NamespacePrefix, "alternativeMetadataReference", NamespaceUri);
                    alternativeMetadataReference.NamespacePrefix = "cit";
                    alternativeMetadataReference.NamespaceUri = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                    alternativeMetadataReference.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public PT_Locale[] OtherLocale { get; set; }
            if (OtherLocale != null && OtherLocale.Length > 0)
            {
                foreach (var otherLocale in OtherLocale)
                {
                    otherLocale.NamespacePrefix = NamespacePrefix;
                    otherLocale.NamespaceUri = NamespaceUri;
                    otherLocale.WriteXml(writer);
                }
            }

            //public CI_OnlineResource[] MetadataLinkage { get; set; }
            if (MetadataLinkage != null && MetadataLinkage.Length > 0)
            {
                foreach (var metadataLinkage in MetadataLinkage)
                {
                    metadataLinkage.NamespaceUri = NamespaceUri;
                    metadataLinkage.NamespacePrefix = NamespacePrefix;
                    metadataLinkage.WriteXml(writer);
                }
            }

            /// First set of extras

            //public MD_MaintenanceInformation? MaintenanceInformation { get; set; }
            if (MaintenanceInformation != null)
            {
                MaintenanceInformation.NamespacePrefix = "mmi";
                MaintenanceInformation.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mmi/1.0";
                MaintenanceInformation.WriteXml(writer);
            }

            //public MD_DataIdentification[] IdentificationInformation { get; set; }
            writer.WriteStartElement(NamespacePrefix, "identificationInfo", NamespaceUri);
            if (IdentificationInformation != null && IdentificationInformation.Length > 0)
            {
                foreach (var identificationInfo in IdentificationInformation)
                {
                    identificationInfo.NamespacePrefix = "mri";
                    identificationInfo.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                    identificationInfo.WriteXml(writer);
                }
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", "http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public MD_Constraints[] MetadataConstraints { get; set; }
            if (MetadataConstraints != null && MetadataConstraints.Length > 0)
            {
                foreach (var metadataConstraints in MetadataConstraints)
                {
                    writer.WriteStartElement(NamespacePrefix, "metadataConstraints", NamespaceUri);
                    metadataConstraints.NamespacePrefix = "mco";
                    metadataConstraints.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mco/1.0";
                    metadataConstraints.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_Distribution[] DistributionInformation { get; set; }
            if (DistributionInformation != null && DistributionInformation.Length > 0)
            {
                foreach (var distributionInfo in DistributionInformation)
                {
                    writer.WriteStartElement(NamespacePrefix, "distributionInfo", NamespaceUri);
                    distributionInfo.NamespacePrefix = "mrd";
                    distributionInfo.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                    distributionInfo.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_ContentInformation[] ContentInformation { get; set; }
            if (ContentInformation != null && ContentInformation.Length > 0)
            {
                foreach (MD_ContentInformation contentInfo in ContentInformation)
                {
                    writer.WriteStartElement(NamespacePrefix, "contentInfo", NamespaceUri);
                    contentInfo.NamespacePrefix = "mri";
                    contentInfo.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mrd/1.0";
                    contentInfo.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_MetadataExtensionInformation[] MetadataExtensionInformation { get; set; }
            if (MetadataExtensionInformation != null && MetadataExtensionInformation.Length > 0)
            {
                foreach (var metadataExtensionInfo in MetadataExtensionInformation)
                {
                    writer.WriteStartElement(NamespacePrefix, "metadataExtensionInfo", NamespaceUri);
                    metadataExtensionInfo.NamespacePrefix = "mex";
                    metadataExtensionInfo.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mex/1.0";
                    metadataExtensionInfo.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_PortrayalCatalogueReference[] PortrayalCatalogueReference { get; set; }
            if (PortrayalCatalogueReference != null && PortrayalCatalogueReference.Length > 0)
            {
                foreach (var portrayal in PortrayalCatalogueReference)
                {
                    writer.WriteStartElement(NamespacePrefix, "portrayalCatalogueReference", NamespaceUri);
                    portrayal.NamespacePrefix = "mri";
                    portrayal.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                    portrayal.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            // Second set of extras

            //public LI_Lineage[] Lineage { get; set; }
            if (Lineage != null && Lineage.Length > 0)
            {
                foreach(var lineage in Lineage)
                {
                    writer.WriteStartElement(NamespacePrefix, "lineage", NamespaceUri);
                    lineage.NamespacePrefix = "mrl";
                    lineage.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mrl/1.0";
                    lineage.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_MetadataScope[] MetadataScope { get; set; }
            if (MetadataScope != null && MetadataScope.Length > 0)
            {
                foreach (var metadataScope in MetadataScope)
                {
                    writer.WriteStartElement(NamespacePrefix, "metadataScope", NamespaceUri);
                    metadataScope.NamespacePrefix = "mdb";
                    metadataScope.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mdb/2.0";
                    metadataScope.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_SpatialRepresentation[] SpatialRepresentation { get; set; }
            if (SpatialRepresentation != null && SpatialRepresentation.Length > 0)
            {
                foreach (var spatialRepresentation in SpatialRepresentation)
                {
                    writer.WriteStartElement(NamespacePrefix, "spatialRepresentation", NamespaceUri);
                    spatialRepresentation.NamespacePrefix = "mri";
                    spatialRepresentation.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                    spatialRepresentation.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_ReferenceSystem[] ReferenceSystem { get; set; }
            if (ReferenceSystem != null && ReferenceSystem.Length > 0)
            {
                foreach (var referenceSystem in ReferenceSystem)
                {
                    writer.WriteStartElement(NamespacePrefix, "referenceSystem", NamespaceUri);
                    referenceSystem.NamespacePrefix = "mri";
                    referenceSystem.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                    referenceSystem.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_ApplicationSchemaInformation[] ApplicationSchemaInformation { get; set; }
            if (ApplicationSchemaInformation != null && ApplicationSchemaInformation.Length > 0)
            {
                foreach (var applicationSchemaInformation in ApplicationSchemaInformation)
                {
                    writer.WriteStartElement(NamespacePrefix, "applicationSchemaInformation", NamespaceUri);
                    applicationSchemaInformation.NamespacePrefix = "mas";
                    applicationSchemaInformation.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mas/1.0";
                    applicationSchemaInformation.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public DQ_DataQuality[] DataQuality { get; set; }
            if (DataQuality != null && DataQuality.Length > 0)
            {
                foreach (var dataQuality in DataQuality)
                {
                    writer.WriteStartElement(NamespacePrefix, "dataQuality", NamespaceUri);
                    dataQuality.NamespacePrefix = "mri";
                    dataQuality.NamespaceUri = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                    dataQuality.WriteXml(writer);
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
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public MD_Identifier MetadataIdentifier { get; set; }
            if (MetadataIdentifier == null || !MetadataIdentifier.IsInitialized)
            {
                Dictionary<string, string>
                    metadataIdentifierAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataIdentifier/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (metadataIdentifierAttributes.Count > 0)
                {
                    MetadataIdentifier = new MD_Identifier();
                    MetadataIdentifier.Parse($"{basePath}/MetadataIdentifier", metadataIdentifierAttributes);
                }
            }

            //public PT_Locale DefaultLocale { get; set; }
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

            //public CI_Citation? ParentMetadata { get; set; }
            if (ParentMetadata == null || !ParentMetadata.IsInitialized)
            {
                Dictionary<string, string>
                    parentMetadataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ParentMetadata/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (parentMetadataAttributes.Count > 0)
                {
                    ParentMetadata = new CI_Citation();
                    ParentMetadata.Parse($"{basePath}/ParentMetadata", parentMetadataAttributes);
                }
            }

            //public CI_Responsibility[] Contact { get; set; }
            Dictionary<string, string>
              contactAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Contact[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (contactAttributes != null && contactAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    contactAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Contact[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (contactAttributes != null && contactAttributes.Count > 0)
                    {
                        if (Contact.Length > i)
                        {
                            Contact[i].Parse($"{basePath}/Contact[{i}]", contactAttributes);
                        }
                        else
                        {
                            var ciResponsibility = new CI_Responsibility();
                            ciResponsibility.Parse($"{basePath}/Contact[{i}]", contactAttributes);

                            var localContact = Contact.ToList();
                            localContact.Add(ciResponsibility);
                            Contact = localContact.ToArray();
                        }
                    }

                    i++;
                }
                while (contactAttributes != null && contactAttributes.Count > 0);
            }
            else
            {
                contactAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Contact/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (contactAttributes.Count > 0)
                {
                    var ciResponsibility = new CI_Responsibility();
                    ciResponsibility.Parse($"{basePath}/Contact", contactAttributes);

                    var localContact = Contact.ToList();
                    localContact.Add(ciResponsibility);
                    Contact = localContact.ToArray();
                }
            }

            //public CI_Date[] DateInfo { get; set; }
            Dictionary<string, string>
                dateInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DateInfo[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (dateInfoAttributes != null && dateInfoAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    dateInfoAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/DateInfo[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (dateInfoAttributes != null && dateInfoAttributes.Count > 0)
                    {
                        if (DateInfo.Length > i)
                        {
                            DateInfo[i].Parse($"{basePath}/DateInfo[{i}]", dateInfoAttributes);
                        }
                        else
                        {
                            var ciDate = new CI_Date();
                            ciDate.Parse($"{basePath}/DateInfo[{i}]", dateInfoAttributes);

                            var localDateInfo = DateInfo.ToList();
                            localDateInfo.Add(ciDate);
                            DateInfo = localDateInfo.ToArray();
                        }
                    }

                    i++;
                }
                while (dateInfoAttributes != null && dateInfoAttributes.Count > 0);
            }
            else
            {
                dateInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DateInfo/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (dateInfoAttributes.Count > 0)
                {
                    var ciDate = new CI_Date();
                    ciDate.Parse($"{basePath}/DateInfo", dateInfoAttributes);

                    var localDateInfo = DateInfo.ToList();
                    localDateInfo.Add(ciDate);
                    DateInfo = localDateInfo.ToArray();
                }
            }

            //public CI_Citation[] MetadataStandard { get; set; }
            Dictionary<string, string>
                metadataStandardAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataStandard[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (metadataStandardAttributes != null && metadataStandardAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    metadataStandardAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataStandard[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (metadataStandardAttributes != null && metadataStandardAttributes.Count > 0)
                    {
                        if (MetadataStandard.Length > i)
                        {
                            MetadataStandard[i].Parse($"{basePath}/MetadataStandard[{i}]", metadataStandardAttributes);
                        }
                        else
                        {
                            var ciCitation = new CI_Citation();
                            ciCitation.Parse($"{basePath}/MetadataStandard[{i}]", metadataStandardAttributes);

                            var localMetadataStandard = MetadataStandard.ToList();
                            localMetadataStandard.Add(ciCitation);
                            MetadataStandard = localMetadataStandard.ToArray();
                        }
                    }

                    i++;
                }
                while (metadataStandardAttributes != null && metadataStandardAttributes.Count > 0);
            }
            else
            {
                metadataStandardAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataStandard/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (metadataStandardAttributes.Count > 0)
                {
                    var ciCitation = new CI_Citation();
                    ciCitation.Parse($"{basePath}/MetadataStandard", metadataStandardAttributes);

                    var localMetadataStandard = MetadataStandard.ToList();
                    localMetadataStandard.Add(ciCitation);
                    MetadataStandard = localMetadataStandard.ToArray();
                }
            }

            //public CI_Citation[] MetadataProfile { get; set; }
            Dictionary<string, string>
                metadataProfileAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataProfile[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (metadataProfileAttributes != null && metadataProfileAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    metadataProfileAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataProfile[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (metadataProfileAttributes != null && metadataProfileAttributes.Count > 0)
                    {
                        if (MetadataProfile.Length > i)
                        {
                            MetadataProfile[i].Parse($"{basePath}/MetadataProfile[{i}]", metadataProfileAttributes);
                        }
                        else
                        {
                            var ciCitation = new CI_Citation();
                            ciCitation.Parse($"{basePath}/MetadataProfile[{i}]", metadataProfileAttributes);

                            var localMetadataProfile = MetadataProfile.ToList();
                            localMetadataProfile.Add(ciCitation);
                            MetadataProfile = localMetadataProfile.ToArray();
                        }
                    }

                    i++;
                }
                while (metadataProfileAttributes != null && metadataProfileAttributes.Count > 0);
            }
            else
            {
                metadataProfileAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataProfile/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (metadataProfileAttributes.Count > 0)
                {
                    var ciCitation = new CI_Citation();
                    ciCitation.Parse($"{basePath}/MetadataProfile", metadataProfileAttributes);

                    var localMetadataProfile = MetadataProfile.ToList();
                    localMetadataProfile.Add(ciCitation);
                    MetadataProfile = localMetadataProfile.ToArray();
                }
            }

            //public CI_Citation[] AlternativeMetadataReference { get; set; }
            Dictionary<string, string>
                alternativeMetadataReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/AlternativeMetadataReference[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (alternativeMetadataReferenceAttributes != null && alternativeMetadataReferenceAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    alternativeMetadataReferenceAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/AlternativeMetadataReference[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (alternativeMetadataReferenceAttributes != null && alternativeMetadataReferenceAttributes.Count > 0)
                    {
                        if (AlternativeMetadataReference.Length > i)
                        {
                            AlternativeMetadataReference[i].Parse($"{basePath}/AlternativeMetadataReference[{i}]", alternativeMetadataReferenceAttributes);

                        }
                        else
                        {
                            var ciCitation = new CI_Citation();
                            ciCitation.Parse($"{basePath}/AlternativeMetadataReference[{i}]", alternativeMetadataReferenceAttributes);

                            var localAlternativeMetadataReference = AlternativeMetadataReference.ToList();
                            localAlternativeMetadataReference.Add(ciCitation);
                            AlternativeMetadataReference = localAlternativeMetadataReference.ToArray();
                        }
                    }
                }
                while (alternativeMetadataReferenceAttributes != null && alternativeMetadataReferenceAttributes.Count > 0);
            }
            else
            {
                alternativeMetadataReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/AlternativeMetadataReference/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (alternativeMetadataReferenceAttributes.Count > 0)
                {
                    var ciCitation = new CI_Citation();
                    ciCitation.Parse($"{basePath}/AlternativeMetadataReference", alternativeMetadataReferenceAttributes);

                    var localAlternativeMetadataReference = AlternativeMetadataReference.ToList();
                    localAlternativeMetadataReference.Add(ciCitation);
                    AlternativeMetadataReference = localAlternativeMetadataReference.ToArray();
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

            //public CI_OnlineResource[] MetadataLinkage { get; set; }
            Dictionary<string, string>
                metadataLinkageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataLinkage[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (metadataLinkageAttributes != null && metadataLinkageAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    metadataLinkageAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataLinkage[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (metadataLinkageAttributes != null && metadataLinkageAttributes.Count > 0)
                    {
                        if (MetadataLinkage.Length > i)
                        {
                            MetadataLinkage[i].Parse($"{basePath}/MetadataLinkage[{i}]", metadataLinkageAttributes);
                        }
                        else
                        {
                            var ciOnlineResource = new CI_OnlineResource();
                            ciOnlineResource.Parse($"{basePath}/MetadataLinkage[{i}]", metadataLinkageAttributes);

                            var localMetadataLinkage = MetadataLinkage.ToList();
                            localMetadataLinkage.Add(ciOnlineResource);
                            MetadataLinkage = localMetadataLinkage.ToArray();
                        }
                    }

                    i++;
                }
                while (metadataLinkageAttributes != null && metadataLinkageAttributes.Count > 0);
            }
            else
            {
                metadataLinkageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataLinkage/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (metadataStandardAttributes.Count > 0)
                {
                    var ciOnlineResource = new CI_OnlineResource();
                    ciOnlineResource.Parse($"{basePath}/MetadataLinkage", metadataLinkageAttributes);

                    var localMetadataLinkage = MetadataLinkage.ToList();
                    localMetadataLinkage.Add(ciOnlineResource);
                    MetadataLinkage = localMetadataLinkage.ToArray();

                }
            }

            //public MD_MaintenanceInformation MaintenanceInformation { get; set; }
            if (MaintenanceInformation == null || !MaintenanceInformation.IsInitialized)
            {
                Dictionary<string, string>
                    maintenanceInformationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MaintenanceInformation/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (maintenanceInformationAttributes.Count > 0)
                {
                    MaintenanceInformation = new MD_MaintenanceInformation();
                    MaintenanceInformation.Parse($"{basePath}/MaintenanceInformation", maintenanceInformationAttributes);
                }
            }

            //public MD_DataIdentification[] IdentificationInformation { get; set; }
            Dictionary<string, string>
               identificationInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/IdentificationInformation[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (identificationInfoAttributes != null && identificationInfoAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    identificationInfoAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/IdentificationInformation[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (identificationInfoAttributes != null && identificationInfoAttributes.Count > 0)
                    {
                        if (IdentificationInformation.Length > i)
                        {
                            IdentificationInformation[i].Parse($"{basePath}/IdentificationInformation[{i}]", identificationInfoAttributes);
                        }
                        else
                        {
                            var mdDataIdentification = new MD_DataIdentification();
                            mdDataIdentification.Parse($"{basePath}/IdentificationInformation[{i}]", identificationInfoAttributes);

                            var localIdentificationInfo = IdentificationInformation.ToList();
                            localIdentificationInfo.Add(mdDataIdentification);
                            IdentificationInformation = localIdentificationInfo.ToArray();
                        }
                    }

                    i++;
                }
                while (identificationInfoAttributes != null && identificationInfoAttributes.Count > 0);
            }
            else
            {
                identificationInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/IdentificationInformation/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (identificationInfoAttributes.Count > 0)
                {
                    var mdDataIdentification = new MD_DataIdentification();
                    mdDataIdentification.Parse($"{basePath}/IdentificationInformation", identificationInfoAttributes);

                    var localIdentificationInfo = IdentificationInformation.ToList();
                    localIdentificationInfo.Add(mdDataIdentification);
                    IdentificationInformation = localIdentificationInfo.ToArray();
                }
            }

            //public MD_Constraints[] MetadataConstraints { get; set; }
            Dictionary<string, string>
                metadataConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataConstraints[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (metadataConstraintsAttributes != null && metadataConstraintsAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    metadataConstraintsAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataConstraints[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (metadataConstraintsAttributes != null && metadataConstraintsAttributes.Count > 0)
                    {
                        if (MetadataConstraints.Length > i)
                        {
                            MetadataConstraints[i].Parse($"{basePath}/MetadataConstraints[{i}]", metadataConstraintsAttributes);
                        }
                        else
                        {
                            var mdConstraints = new MD_Constraints();
                            mdConstraints.Parse($"{basePath}/MetadataConstraints[{i}]", metadataConstraintsAttributes);

                            var localMetadataConstraints = MetadataConstraints.ToList();
                            localMetadataConstraints.Add(mdConstraints);
                            MetadataConstraints = localMetadataConstraints.ToArray();
                        }
                    }

                    i++;
                }
                while (metadataConstraintsAttributes != null && metadataConstraintsAttributes.Count > 0);
            }
            else
            {
                metadataConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataConstraints/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (metadataConstraintsAttributes.Count > 0)
                {
                    var mdConstraints = new MD_Constraints();
                    mdConstraints.Parse($"{basePath}/MetadataConstraints", metadataConstraintsAttributes);

                    var localMetadataConstraints = MetadataConstraints.ToList();
                    localMetadataConstraints.Add(mdConstraints);
                    MetadataConstraints = localMetadataConstraints.ToArray();
                }
            }

            //public MD_Distribution[] DistributionInfo { get; set; }
            Dictionary<string, string>
                distributionInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DistributionInfo[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (distributionInfoAttributes != null && distributionInfoAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    distributionInfoAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/DistributionInfo[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (distributionInfoAttributes != null && distributionInfoAttributes.Count > 0)
                    {
                        if (DistributionInformation.Length > i)
                        {
                            DistributionInformation[i].Parse($"{basePath}/DistributionInfo[{i}]", distributionInfoAttributes);
                        }
                        else
                        {
                            var mdDistribution = new MD_Distribution();
                            mdDistribution.Parse($"{basePath}/DistributionInfo[{i}]", distributionInfoAttributes);

                            var localDistributionInfo = DistributionInformation.ToList();
                            localDistributionInfo.Add(mdDistribution);
                            DistributionInformation = localDistributionInfo.ToArray();
                        }
                    }

                    i++;
                }
                while (distributionInfoAttributes != null && distributionInfoAttributes.Count > 0);
            }
            else
            {
                distributionInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DistributionInfo/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (distributionInfoAttributes.Count > 0)
                {
                    var mdDistribution = new MD_Distribution();
                    mdDistribution.Parse($"{basePath}/DistributionInfo", distributionInfoAttributes);

                    var localDistributionInfo = DistributionInformation.ToList();
                    localDistributionInfo.Add(mdDistribution);
                    DistributionInformation = localDistributionInfo.ToArray();
                }
            }

            //public MD_ContentInfo[] ContentInfo { get; set; }
            // class is an abstract!
            Dictionary<string, string>
                coverageDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_CoverageDescription[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (coverageDescriptionAttributes != null && coverageDescriptionAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    coverageDescriptionAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_CoverageDescription[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (coverageDescriptionAttributes != null && coverageDescriptionAttributes.Count > 0)
                    {
                        if (ContentInformation.Length > i)
                        {
                            ContentInformation[i].Parse($"{basePath}/MD_CoverageDescription[{i}]", coverageDescriptionAttributes);
                        }
                        else
                        {
                            var mdContentInfo = new MD_CoverageDescription();
                            mdContentInfo.Parse($"{basePath}/MD_CoverageDescription[{i}]", coverageDescriptionAttributes);

                            var localContentInfo = ContentInformation.ToList();
                            localContentInfo.Add(mdContentInfo);
                            ContentInformation = localContentInfo.ToArray();
                        }
                    }

                    i++;
                }
                while (coverageDescriptionAttributes != null && coverageDescriptionAttributes.Count > 0);
            }
            else
            {
                coverageDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_CoverageDescription/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (coverageDescriptionAttributes.Count > 0)
                {
                    var mdContentInfo = new MD_CoverageDescription();
                    mdContentInfo.Parse($"{basePath}/MD_CoverageDescription", coverageDescriptionAttributes);

                    var localContentInfo = ContentInformation.ToList();
                    localContentInfo.Add(mdContentInfo);
                    ContentInformation = localContentInfo.ToArray();
                }
            }

            Dictionary<string, string>
                imageDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_ImageDescription[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (imageDescriptionAttributes != null && imageDescriptionAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    imageDescriptionAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_ImageDescription[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (imageDescriptionAttributes != null && imageDescriptionAttributes.Count > 0)
                    {
                        if (ContentInformation.Length > i)
                        {
                            ContentInformation[i].Parse($"{basePath}/MD_ImageDescription[{i}]", imageDescriptionAttributes);
                        }
                        else
                        {
                            var mdContentInfo = new MD_ImageDescription();
                            mdContentInfo.Parse($"{basePath}/MD_ImageDescription[{i}]", imageDescriptionAttributes);

                            var localContentInfo = ContentInformation.ToList();
                            localContentInfo.Add(mdContentInfo);
                            ContentInformation = localContentInfo.ToArray();
                        }
                    }

                    i++;
                }
                while (imageDescriptionAttributes != null && imageDescriptionAttributes.Count > 0);
            }
            else
            {
                imageDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_ImageDescription/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (imageDescriptionAttributes.Count > 0)
                {
                    var mdContentInfo = new MD_ImageDescription();
                    mdContentInfo.Parse($"{basePath}/MD_ImageDescription", imageDescriptionAttributes);

                    var localContentInfo = ContentInformation.ToList();
                    localContentInfo.Add(mdContentInfo);
                    ContentInformation = localContentInfo.ToArray();
                }
            }

            Dictionary<string, string>
                featureCatalogueAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_FeatureCatalogue[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (featureCatalogueAttributes != null && featureCatalogueAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    featureCatalogueAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_FeatureCatalogue[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (featureCatalogueAttributes != null && featureCatalogueAttributes.Count > 0)
                    {
                        if (ContentInformation.Length > i)
                        {
                            ContentInformation[i].Parse($"{basePath}/MD_FeatureCatalogue[{i}]", featureCatalogueAttributes);
                        }
                        else
                        {
                            var mdContentInfo = new MD_FeatureCatalogue();
                            mdContentInfo.Parse($"{basePath}/MD_FeatureCatalogue[{i}]", featureCatalogueAttributes);

                            var localContentInfo = ContentInformation.ToList();
                            localContentInfo.Add(mdContentInfo);
                            ContentInformation = localContentInfo.ToArray();
                        }
                    }

                    i++;
                }
                while (featureCatalogueAttributes != null && featureCatalogueAttributes.Count > 0);
            }
            else
            {
                featureCatalogueAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_FeatureCatalogue/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (featureCatalogueAttributes.Count > 0)
                {
                    var mdContentInfo = new MD_FeatureCatalogue();
                    mdContentInfo.Parse($"{basePath}/MD_FeatureCatalogue", featureCatalogueAttributes);

                    var localContentInfo = ContentInformation.ToList();
                    localContentInfo.Add(mdContentInfo);
                    ContentInformation = localContentInfo.ToArray();
                }
            }

            Dictionary<string, string>
                featureCatalogueDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_FeatureCatalogueDescription[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (featureCatalogueDescriptionAttributes != null && featureCatalogueDescriptionAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    featureCatalogueDescriptionAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_FeatureCatalogueDescription[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (featureCatalogueDescriptionAttributes != null && featureCatalogueDescriptionAttributes.Count > 0)
                    {
                        if (ContentInformation.Length > i)
                        {
                            ContentInformation[i].Parse($"{basePath}/MD_FeatureCatalogueDescription[{i}]", featureCatalogueDescriptionAttributes);
                        }
                        else
                        {
                            var mdContentInfo = new MD_FeatureCatalogueDescription();
                            mdContentInfo.Parse($"{basePath}/MD_FeatureCatalogueDescription[{i}]", featureCatalogueDescriptionAttributes);

                            var localContentInfo = ContentInformation.ToList();
                            localContentInfo.Add(mdContentInfo);
                            ContentInformation = localContentInfo.ToArray();
                        }
                    }

                    i++;
                }
                while (featureCatalogueDescriptionAttributes != null && featureCatalogueDescriptionAttributes.Count > 0);
            }
            else
            {
                featureCatalogueDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_FeatureCatalogueDescription/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (featureCatalogueDescriptionAttributes.Count > 0)
                {
                    var mdContentInfo = new MD_FeatureCatalogueDescription();
                    mdContentInfo.Parse($"{basePath}/MD_FeatureCatalogueDescription", featureCatalogueDescriptionAttributes);

                    var localContentInfo = ContentInformation.ToList();
                    localContentInfo.Add(mdContentInfo);
                    ContentInformation = localContentInfo.ToArray();
                }
            }

            //public MD_MetadataExtensionInformation[] MetadataExtensionInfo { get; set; }
            Dictionary<string, string>
                metadataExtensionInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataExtensionInfo[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (metadataExtensionInfoAttributes != null && metadataExtensionInfoAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    metadataExtensionInfoAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataExtensionInfo[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (metadataExtensionInfoAttributes != null && metadataExtensionInfoAttributes.Count > 0)
                    {
                        if (MetadataExtensionInformation.Length > i)
                        {
                            MetadataExtensionInformation[i].Parse($"{basePath}/MetadataExtensionInfo[{i}]", metadataExtensionInfoAttributes);
                        }
                        else
                        {
                            var mdMetadataExtensionInformation = new MD_MetadataExtensionInformation();
                            mdMetadataExtensionInformation.Parse($"{basePath}/MetadataExtensionInfo[{i}]", metadataExtensionInfoAttributes);

                            var localMetadataExtensionInformation = MetadataExtensionInformation.ToList();
                            localMetadataExtensionInformation.Add(mdMetadataExtensionInformation);
                            MetadataExtensionInformation = localMetadataExtensionInformation.ToArray();
                        }
                    }

                    i++;
                }
                while (metadataExtensionInfoAttributes != null && metadataExtensionInfoAttributes.Count > 0);
            }
            else
            {
                metadataExtensionInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataExtensionInfo/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (metadataExtensionInfoAttributes.Count > 0)
                {
                    var mdMetadataExtensionInformation = new MD_MetadataExtensionInformation();
                    mdMetadataExtensionInformation.Parse($"{basePath}/MetadataExtensionInfo", metadataExtensionInfoAttributes);

                    var localMetadataExtensionInformation = MetadataExtensionInformation.ToList();
                    localMetadataExtensionInformation.Add(mdMetadataExtensionInformation);
                    MetadataExtensionInformation = localMetadataExtensionInformation.ToArray();
                }
            }

            //public MD_PortrayalCatalogueReference[] PortrayalCatalogueReference { get; set; }
            Dictionary<string, string>
                portrayalCatalogueReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/PortrayalCatalogueReference[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (portrayalCatalogueReferenceAttributes != null && portrayalCatalogueReferenceAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    portrayalCatalogueReferenceAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/PortrayalCatalogueReference[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (portrayalCatalogueReferenceAttributes != null && portrayalCatalogueReferenceAttributes.Count > 0)
                    {
                        if (PortrayalCatalogueReference.Length > i)
                        {
                            PortrayalCatalogueReference[i].Parse($"{basePath}/PortrayalCatalogueReference[{i}]", portrayalCatalogueReferenceAttributes);
                        }
                        else
                        {
                            var mdPortrayalCatalogueReference = new MD_PortrayalCatalogueReference();
                            mdPortrayalCatalogueReference.Parse($"{basePath}/PortrayalCatalogueReference[{i}]", portrayalCatalogueReferenceAttributes);

                            var localPortrayalCatalogueReference = PortrayalCatalogueReference.ToList();
                            localPortrayalCatalogueReference.Add(mdPortrayalCatalogueReference);
                            PortrayalCatalogueReference = localPortrayalCatalogueReference.ToArray();
                        }
                    }

                    i++;
                }
                while (portrayalCatalogueReferenceAttributes != null && portrayalCatalogueReferenceAttributes.Count > 0);
            }
            else
            {
                portrayalCatalogueReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/PortrayalCatalogueReference/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (portrayalCatalogueReferenceAttributes.Count > 0)
                {
                    var mdPortrayalCatalogueReference = new MD_PortrayalCatalogueReference();
                    mdPortrayalCatalogueReference.Parse($"{basePath}/PortrayalCatalogueReference", portrayalCatalogueReferenceAttributes);

                    var localPortrayalCatalogueReference = PortrayalCatalogueReference.ToList();
                    localPortrayalCatalogueReference.Add(mdPortrayalCatalogueReference);
                    PortrayalCatalogueReference = localPortrayalCatalogueReference.ToArray();
                }
            }

            //public LI_Lineage[] Lineage { get; set; }
            Dictionary<string, string>
                lineageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Lineage[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (lineageAttributes != null && lineageAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    lineageAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Lineage[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (lineageAttributes != null && lineageAttributes.Count > 0)
                    {
                        if (Lineage.Length > i)
                        {
                            Lineage[i].Parse($"{basePath}/Lineage[{i}]", lineageAttributes);
                        }
                        else
                        {
                            var liLineage = new LI_Lineage();
                            liLineage.Parse($"{basePath}/Lineage[{i}]", lineageAttributes);

                            var localLineage = Lineage.ToList();
                            localLineage.Add(liLineage);
                            Lineage = localLineage.ToArray();
                        }
                    }

                    i++;
                }
                while (lineageAttributes != null && lineageAttributes.Count > 0);
            }
            else
            {
                lineageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Lineage/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (lineageAttributes.Count > 0)
                {
                    var liLineage = new LI_Lineage();
                    liLineage.Parse($"{basePath}/Lineage", lineageAttributes);

                    var localLineage = Lineage.ToList();
                    localLineage.Add(liLineage);
                    Lineage = localLineage.ToArray();
                }
            }

            //public MD_MetadataScope[] MetadataScope { get; set; }
            Dictionary<string, string>
                metadataScopeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataScope[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (metadataScopeAttributes != null && metadataScopeAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    metadataScopeAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataScope[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (metadataScopeAttributes != null && metadataScopeAttributes.Count > 0)
                    {
                        if (MetadataScope.Length > i)
                        {
                            MetadataScope[i].Parse($"{basePath}/MetadataScope[{i}]", metadataScopeAttributes);
                        }
                        else
                        {
                            var mdMetadataScope = new MD_MetadataScope();
                            mdMetadataScope.Parse($"{basePath}/MetadataScope[{i}]", metadataScopeAttributes);

                            var localMetadataScope = MetadataScope.ToList();
                            localMetadataScope.Add(mdMetadataScope);
                            MetadataScope = localMetadataScope.ToArray();
                        }
                    }

                    i++;
                }
                while (metadataScopeAttributes != null && metadataScopeAttributes.Count > 0);
            }
            else
            {
                metadataScopeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MetadataScope/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (metadataScopeAttributes.Count > 0)
                {
                    var mdMetadataScope = new MD_MetadataScope();
                    mdMetadataScope.Parse($"{basePath}/MetadataScope", metadataScopeAttributes);

                    var localMetadataScope = MetadataScope.ToList();
                    localMetadataScope.Add(mdMetadataScope);
                    MetadataScope = localMetadataScope.ToArray();
                }
            }

            //public MD_SpatialRepresentation[] SpatialRepresentation { get; set; }
            // class is an abstract!
            Dictionary<string, string>
                gridSpatialRepresentationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_GridSpatialRepresentation[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (gridSpatialRepresentationAttributes != null && gridSpatialRepresentationAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    gridSpatialRepresentationAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_GridSpatialRepresentation[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (gridSpatialRepresentationAttributes != null && gridSpatialRepresentationAttributes.Count > 0)
                    {
                        if (SpatialRepresentation.Length > i)
                        {
                            SpatialRepresentation[i].Parse($"{basePath}/MD_GridSpatialRepresentation[{i}]", gridSpatialRepresentationAttributes);
                        }
                        else
                        {
                            var mdSpatialRepresentation = new MD_GridSpatialRepresentation();
                            mdSpatialRepresentation.Parse($"{basePath}/MD_GridSpatialRepresentation[{i}]", gridSpatialRepresentationAttributes);

                            var localSpatialRepresentation = SpatialRepresentation.ToList();
                            localSpatialRepresentation.Add(mdSpatialRepresentation);
                            SpatialRepresentation = localSpatialRepresentation.ToArray();
                        }
                    }

                    i++;
                }
                while (gridSpatialRepresentationAttributes != null && gridSpatialRepresentationAttributes.Count > 0);
            }
            else
            {
                gridSpatialRepresentationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_GridSpatialRepresentation/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (gridSpatialRepresentationAttributes.Count > 0)
                {
                    var mdSpatialRepresentation = new MD_GridSpatialRepresentation();
                    mdSpatialRepresentation.Parse($"{basePath}/MD_GridSpatialRepresentation", gridSpatialRepresentationAttributes);

                    var localSpatialRepresentation = SpatialRepresentation.ToList();
                    localSpatialRepresentation.Add(mdSpatialRepresentation);
                    SpatialRepresentation = localSpatialRepresentation.ToArray();
                }
            }

            Dictionary<string, string>
                vectorSpatialRepresentationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_VectorSpatialRepresentation[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (vectorSpatialRepresentationAttributes != null && vectorSpatialRepresentationAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    vectorSpatialRepresentationAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_VectorSpatialRepresentation[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (vectorSpatialRepresentationAttributes != null && vectorSpatialRepresentationAttributes.Count > 0)
                    {
                        if (SpatialRepresentation.Length > i)
                        {
                            SpatialRepresentation[i].Parse($"{basePath}/MD_VectorSpatialRepresentation[{i}]", vectorSpatialRepresentationAttributes);
                        }
                        else
                        {
                            var mdSpatialRepresentation = new MD_VectorSpatialRepresentation();
                            mdSpatialRepresentation.Parse($"{basePath}/MD_VectorSpatialRepresentation[{i}]", vectorSpatialRepresentationAttributes);

                            var localSpatialRepresentation = SpatialRepresentation.ToList();
                            localSpatialRepresentation.Add(mdSpatialRepresentation);
                            SpatialRepresentation = localSpatialRepresentation.ToArray();
                        }
                    }

                    i++;
                }
                while (vectorSpatialRepresentationAttributes != null && vectorSpatialRepresentationAttributes.Count > 0);
            }
            else
            {
                vectorSpatialRepresentationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/MD_VectorSpatialRepresentation/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (vectorSpatialRepresentationAttributes.Count > 0)
                {
                    var mdSpatialRepresentation = new MD_VectorSpatialRepresentation();
                    mdSpatialRepresentation.Parse($"{basePath}/MD_VectorSpatialRepresentation", vectorSpatialRepresentationAttributes);

                    var localSpatialRepresentation = SpatialRepresentation.ToList();
                    localSpatialRepresentation.Add(mdSpatialRepresentation);
                    SpatialRepresentation = localSpatialRepresentation.ToArray();
                }
            }

            //public MD_ReferenceSystem[] ReferenceSystem { get; set; }
            Dictionary<string, string>
                referenceSystemAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ReferenceSystem[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (referenceSystemAttributes != null && referenceSystemAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    referenceSystemAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ReferenceSystem[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (referenceSystemAttributes != null && referenceSystemAttributes.Count > 0)
                    {
                        if (ReferenceSystem.Length > i)
                        {
                            ReferenceSystem[i].Parse($"{basePath}/ReferenceSystem[{i}]", referenceSystemAttributes);
                        }
                        else
                        {
                            var mdReferenceSystem = new MD_ReferenceSystem();
                            mdReferenceSystem.Parse($"{basePath}/ReferenceSystem[{i}]", referenceSystemAttributes);

                            var localReferenceSystem = ReferenceSystem.ToList();
                            localReferenceSystem.Add(mdReferenceSystem);
                            ReferenceSystem = localReferenceSystem.ToArray();
                        }
                    }

                    i++;
                }
                while (referenceSystemAttributes != null && referenceSystemAttributes.Count > 0);
            }
            else
            {
                referenceSystemAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ReferenceSystem/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (referenceSystemAttributes.Count > 0)
                {
                    var mdReferenceSystem = new MD_ReferenceSystem();
                    mdReferenceSystem.Parse($"{basePath}/ReferenceSystem", referenceSystemAttributes);

                    var localReferenceSystem = ReferenceSystem.ToList();
                    localReferenceSystem.Add(mdReferenceSystem);
                    ReferenceSystem = localReferenceSystem.ToArray();
                }
            }

            //public MD_ApplicationSchemaInformation[] ApplicationSchemaInformation { get; set; }
            Dictionary<string, string>
                applicationSchemaInformationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ApplicationSchemaInformation[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (applicationSchemaInformationAttributes != null && applicationSchemaInformationAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    applicationSchemaInformationAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ApplicationSchemaInformation[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (applicationSchemaInformationAttributes != null && applicationSchemaInformationAttributes.Count > 0)
                    {
                        if (ApplicationSchemaInformation.Length > i)
                        {
                            ApplicationSchemaInformation[i].Parse($"{basePath}/ApplicationSchemaInformation[{i}]", applicationSchemaInformationAttributes);
                        }
                        else
                        {
                            var mdApplicationSchemaInformation = new MD_ApplicationSchemaInformation();
                            mdApplicationSchemaInformation.Parse($"{basePath}/ApplicationSchemaInformation[{i}]", applicationSchemaInformationAttributes);

                            var localApplicationSchemaInformation = ApplicationSchemaInformation.ToList();
                            localApplicationSchemaInformation.Add(mdApplicationSchemaInformation);
                            ApplicationSchemaInformation = localApplicationSchemaInformation.ToArray();
                        }
                    }

                    i++;
                }
                while (applicationSchemaInformationAttributes != null && applicationSchemaInformationAttributes.Count > 0);
            }
            else
            {
                applicationSchemaInformationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ApplicationSchemaInformation/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (applicationSchemaInformationAttributes.Count > 0)
                {
                    var mdApplicationSchemaInformation = new MD_ApplicationSchemaInformation();
                    mdApplicationSchemaInformation.Parse($"{basePath}/ApplicationSchemaInformation", applicationSchemaInformationAttributes);

                    var localApplicationSchemaInformation = ApplicationSchemaInformation.ToList();
                    localApplicationSchemaInformation.Add(mdApplicationSchemaInformation);
                    ApplicationSchemaInformation = localApplicationSchemaInformation.ToArray();
                }
            }

            //public DQ_DataQuality[] DataQuality { get; set; }
            Dictionary<string, string>
                dataQualityAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DataQuality[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (dataQualityAttributes != null && dataQualityAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    dataQualityAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/DataQuality[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (dataQualityAttributes != null && dataQualityAttributes.Count > 0)
                    {
                        if (DataQuality.Length > i)
                        {
                            DataQuality[i].Parse($"{basePath}/DataQuality[{i}]", dataQualityAttributes);
                        }
                        else
                        {
                            var dqDataQuality = new DQ_DataQuality();
                            dqDataQuality.Parse($"{basePath}/DataQuality[{i}]", dataQualityAttributes);

                            var localDataQuality = DataQuality.ToList();
                            localDataQuality.Add(dqDataQuality);
                            DataQuality = localDataQuality.ToArray();
                        }
                    }

                    i++;
                }
                while (dataQualityAttributes != null && dataQualityAttributes.Count > 0);
            }
            else
            {
                dataQualityAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DataQuality/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (dataQualityAttributes.Count > 0)
                {
                    var dqDataQuality = new DQ_DataQuality();
                    dqDataQuality.Parse($"{basePath}/DataQuality", dataQualityAttributes);

                    var localDataQuality = DataQuality.ToList();
                    localDataQuality.Add(dqDataQuality);
                    DataQuality = localDataQuality.ToArray();
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            MetadataIdentifier = null;
            DefaultLocale = null;
            ParentMetadata = null;
            Contact = [];
            DateInfo = [];
            MetadataStandard = [];
            MetadataProfile = [];
            AlternativeMetadataReference = [];
            OtherLocale = [];
            MetadataLinkage = [];

            MaintenanceInformation = null;
            IdentificationInformation = [];
            MetadataConstraints = [];
            DistributionInformation = [];
            ContentInformation = [];
            MetadataExtensionInformation = [];
            PortrayalCatalogueReference = [];

            Lineage = [];
            MetadataScope = [];
            SpatialRepresentation = [];
            ReferenceSystem = [];
            ApplicationSchemaInformation = [];
            DataQuality = [];

            NamespacePrefix = "mdb";
            NamespaceUri = "http://standards.iso.org/iso/19115/-3/mdb/2.0";
        }
    }
}