using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
            Contact = new CI_Responsibility[0];
            DateInfo = new CI_Date[0];
            MetadataStandard = new CI_Citation[0];
            MetadataProfile = new CI_Citation[0];
            AlternativeMetadataReference = new CI_Citation[0];
            OtherLocale = new PT_Locale[0];
            MetadataLinkage = new CI_OnlineResource[0];

            MaintenanceInformation = null;
            IdentificationInformation = new MD_DataIdentification[0];
            MetadataConstraints = new MD_Constraints[0];
            DistributionInformation = new MD_Distribution[0];
            ContentInformation = new MD_ContentInformation[0];
            MetadataExtensionInformation = new MD_MetadataExtensionInformation[0];
            PortrayalCatalogueReference = new MD_PortrayalCatalogueReference[0];

            Lineage = new LI_Lineage[0];
            MetadataScope = new MD_MetadataScope[0];
            SpatialRepresentation = new MD_SpatialRepresentation[0];
            ReferenceSystem = new MD_ReferenceSystem[0];
            ApplicationSchemaInformation = new MD_ApplicationSchemaInformation[0];
            DataQuality = new DQ_DataQuality[0];

            NamespacePrefix = "mdb";
            NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mdb/2.0";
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            WriteNamespacesXml(writer);

            //public MD_Identifier? MetadataIdentifier { get; set; }
            if (MetadataIdentifier != null)
            {
                writer.WriteStartElement(NamespacePrefix, "metadataIdentifier", NamespaceUrl);
                MetadataIdentifier.NamespacePrefix = "mcc";
                MetadataIdentifier.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mcc/1.0";
                MetadataIdentifier.WriteXml(writer);
                writer.WriteEndElement();
            }

            //public PT_Locale? DefaultLocale { get; set; }
            if (DefaultLocale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "defaultLocale", NamespaceUrl);
                DefaultLocale.NamespacePrefix = "lan";
                DefaultLocale.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/lan/1.0";
                DefaultLocale.WriteXml(writer);
                writer.WriteEndElement();
            }

            //public CI_Citation? ParentMetadata { get; set; }
            if (ParentMetadata != null)
            {
                writer.WriteStartElement(NamespacePrefix, "parentMetadata", NamespaceUrl);
                ParentMetadata.NamespaceUrl = NamespaceUrl;
                ParentMetadata.NamespacePrefix = NamespacePrefix;
                ParentMetadata.WriteXml(writer);
                writer.WriteEndElement();
            }

            //public CI_Responsibility[] Contact { get; set; }
            writer.WriteStartElement(NamespacePrefix, "contact", NamespaceUrl);
            if (Contact != null && Contact.Length > 0)
            {
                foreach(CI_Responsibility contact in Contact)
                {
                    contact.NamespacePrefix = "cit";
                    contact.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                    contact.WriteXml(writer);
                }
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", "http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public CI_Date[] DateInfo { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dateInfo", NamespaceUrl);
            if (DateInfo != null)
            {
                foreach(CI_Date dateInfo in DateInfo)
                {
                    dateInfo.NamespacePrefix = "cit";
                    dateInfo.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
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
                    writer.WriteStartElement(NamespacePrefix, "metadataStandard", NamespaceUrl);
                    metadataStandard.NamespacePrefix = "cit";
                    metadataStandard.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                    metadataStandard.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public CI_Citation[] MetadataProfile { get; set; }
            if (MetadataProfile != null && MetadataProfile.Length > 0)
            {
                foreach (var metadataProfile in MetadataProfile)
                {
                    writer.WriteStartElement(NamespacePrefix, "metadataProfile", NamespaceUrl);
                    metadataProfile.NamespacePrefix = "cit";
                    metadataProfile.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                    metadataProfile.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public CI_Citation[] AlternativeMetadataReference { get; set; }
            if (AlternativeMetadataReference != null && AlternativeMetadataReference.Length > 0)
            {
                foreach (var alternativeMetadataReference in AlternativeMetadataReference)
                {
                    writer.WriteStartElement(NamespacePrefix, "alternativeMetadataReference", NamespaceUrl);
                    alternativeMetadataReference.NamespacePrefix = "cit";
                    alternativeMetadataReference.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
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
                    otherLocale.NamespaceUrl = NamespaceUrl;
                    otherLocale.WriteXml(writer);
                }
            }

            //public CI_OnlineResource[] MetadataLinkage { get; set; }
            if (MetadataLinkage != null && MetadataLinkage.Length > 0)
            {
                foreach (var metadataLinkage in MetadataLinkage)
                {
                    metadataLinkage.NamespaceUrl = NamespaceUrl;
                    metadataLinkage.NamespacePrefix = NamespacePrefix;
                    metadataLinkage.WriteXml(writer);
                }
            }

            /// First set of extras

            //public MD_MaintenanceInformation? MaintenanceInformation { get; set; }
            if (MaintenanceInformation != null)
            {
                MaintenanceInformation.NamespacePrefix = "mmi";
                MaintenanceInformation.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mmi/1.0";
                MaintenanceInformation.WriteXml(writer);
            }

            //public MD_DataIdentification[] IdentificationInformation { get; set; }
            writer.WriteStartElement(NamespacePrefix, "identificationInfo", NamespaceUrl);
            if (IdentificationInformation != null && IdentificationInformation.Length > 0)
            {
                foreach (var identificationInfo in IdentificationInformation)
                {
                    identificationInfo.NamespacePrefix = "mri";
                    identificationInfo.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mri/1.0";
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
                    writer.WriteStartElement(NamespacePrefix, "metadataConstraints", NamespaceUrl);
                    metadataConstraints.NamespacePrefix = "mco";
                    metadataConstraints.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mco/1.0";
                    metadataConstraints.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_Distribution[] DistributionInformation { get; set; }
            if (DistributionInformation != null && DistributionInformation.Length > 0)
            {
                foreach (var distributionInfo in DistributionInformation)
                {
                    writer.WriteStartElement(NamespacePrefix, "distributionInfo", NamespaceUrl);
                    distributionInfo.NamespacePrefix = "mrd";
                    distributionInfo.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                    distributionInfo.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_ContentInformation[] ContentInformation { get; set; }
            if (ContentInformation != null && ContentInformation.Length > 0)
            {
                foreach (MD_ContentInformation contentInfo in ContentInformation)
                {
                    writer.WriteStartElement(NamespacePrefix, "contentInfo", NamespaceUrl);
                    contentInfo.NamespacePrefix = "mri";
                    contentInfo.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mrd/1.0";
                    contentInfo.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_MetadataExtensionInformation[] MetadataExtensionInformation { get; set; }
            if (MetadataExtensionInformation != null && MetadataExtensionInformation.Length > 0)
            {
                foreach (var metadataExtensionInfo in MetadataExtensionInformation)
                {
                    writer.WriteStartElement(NamespacePrefix, "metadataExtensionInfo", NamespaceUrl);
                    metadataExtensionInfo.NamespacePrefix = "mex";
                    metadataExtensionInfo.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mex/1.0";
                    metadataExtensionInfo.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_PortrayalCatalogueReference[] PortrayalCatalogueReference { get; set; }
            if (PortrayalCatalogueReference != null && PortrayalCatalogueReference.Length > 0)
            {
                foreach (var portrayal in PortrayalCatalogueReference)
                {
                    writer.WriteStartElement(NamespacePrefix, "portrayalCatalogueReference", NamespaceUrl);
                    portrayal.NamespacePrefix = "mri";
                    portrayal.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mri/1.0";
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
                    writer.WriteStartElement(NamespacePrefix, "lineage", NamespaceUrl);
                    lineage.NamespacePrefix = "mrl";
                    lineage.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mrl/1.0";
                    lineage.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_MetadataScope[] MetadataScope { get; set; }
            if (MetadataScope != null && MetadataScope.Length > 0)
            {
                foreach (var metadataScope in MetadataScope)
                {
                    writer.WriteStartElement(NamespacePrefix, "metadataScope", NamespaceUrl);
                    metadataScope.NamespacePrefix = "mdb";
                    metadataScope.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mdb/2.0";
                    metadataScope.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_SpatialRepresentation[] SpatialRepresentation { get; set; }
            if (SpatialRepresentation != null && SpatialRepresentation.Length > 0)
            {
                foreach (var spatialRepresentation in SpatialRepresentation)
                {
                    writer.WriteStartElement(NamespacePrefix, "spatialRepresentation", NamespaceUrl);
                    spatialRepresentation.NamespacePrefix = "mri";
                    spatialRepresentation.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                    spatialRepresentation.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_ReferenceSystem[] ReferenceSystem { get; set; }
            if (ReferenceSystem != null && ReferenceSystem.Length > 0)
            {
                foreach (var referenceSystem in ReferenceSystem)
                {
                    writer.WriteStartElement(NamespacePrefix, "referenceSystem", NamespaceUrl);
                    referenceSystem.NamespacePrefix = "mri";
                    referenceSystem.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mri/1.0";
                    referenceSystem.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_ApplicationSchemaInformation[] ApplicationSchemaInformation { get; set; }
            if (ApplicationSchemaInformation != null && ApplicationSchemaInformation.Length > 0)
            {
                foreach (var applicationSchemaInformation in ApplicationSchemaInformation)
                {
                    writer.WriteStartElement(NamespacePrefix, "applicationSchemaInformation", NamespaceUrl);
                    applicationSchemaInformation.NamespacePrefix = "mas";
                    applicationSchemaInformation.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mas/1.0";
                    applicationSchemaInformation.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public DQ_DataQuality[] DataQuality { get; set; }
            if (DataQuality != null && DataQuality.Length > 0)
            {
                foreach (var dataQuality in DataQuality)
                {
                    writer.WriteStartElement(NamespacePrefix, "dataQuality", NamespaceUrl);
                    dataQuality.NamespacePrefix = "mri";
                    dataQuality.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/mri/1.0";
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
    }
}