using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_Identification : XmlAssist, IMD_Identification
    {
        public CI_Citation Citation { get; set; }
        public string Abstract { get; set; }
        public string Purpose { get; set; }
        public string[] Credit { get; set; }
        public string[] Status { get; set; }
        public CI_Responsibility[] PointOfContact { get; set; }
        public string[] SpatialRepresentationType { get; set; }
        public MD_Resolution[] SpatialResolution { get; set; }
        public TM_Duration[] TemporalResolution { get; set; }
        public string[] TopicCategory { get; set; }
        public EX_Extent[] Extent { get; set; }
        public MD_Usage[] ResourceSpecificUsage { get; set; }
        public MD_AssociatedResource[] AssociatedResource { get; set; }
        public MD_Identifier ProcessingLevel { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_Identification()
        {
            Citation = new CI_Citation();
            Abstract = string.Empty;
            Purpose = string.Empty;
            Credit = Array.Empty<string>();
            Status = Array.Empty<string>();
            PointOfContact = Array.Empty<CI_Responsibility>();
            SpatialRepresentationType = Array.Empty<string>();
            SpatialResolution = Array.Empty<MD_Resolution>();
            TemporalResolution = Array.Empty<TM_Duration>();
            TopicCategory = Array.Empty<string>();
            Extent = Array.Empty<EX_Extent>();
            ResourceSpecificUsage = Array.Empty<MD_Usage>();
            AssociatedResource = Array.Empty<MD_AssociatedResource>();
            ProcessingLevel = new MD_Identifier();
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
            WriteXml("MD_Identification", writer);
        }

        public override void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true)
        {
            if (createRootElement)
            {
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            writer.WriteStartElement(NamespacePrefix, "citation", NamespaceUrl);
            if (Citation != null)
            {
                Citation.NamespacePrefix = "cit";
                Citation.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                Citation.WriteXml(writer);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "abstract", NamespaceUrl);
            if (!String.IsNullOrEmpty(Abstract))
            {
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Abstract);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            if (!String.IsNullOrEmpty(Purpose))
            {
                writer.WriteStartElement(NamespacePrefix, "purpose", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Abstract);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            if (Credit != null && Credit.Length > 0)
            {
                foreach (var credit in Credit)
                {
                    writer.WriteStartElement(NamespacePrefix, "credit", NamespaceUrl);

                    writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                    writer.WriteString(credit);
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                }
            }

            if (Status != null && Status.Length > 0)
            {
                foreach (var status in Status)
                {
                    writer.WriteStartElement(NamespacePrefix, "status", NamespaceUrl);

                    writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                    writer.WriteString(status);
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                }
            }

            if (PointOfContact != null && PointOfContact.Length > 0)
            {
                foreach (var poc in PointOfContact)
                {
                    writer.WriteStartElement(NamespacePrefix, "pointOfContact", NamespaceUrl);

                    poc.NamespacePrefix = "cit";
                    poc.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                    poc.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (SpatialRepresentationType != null && SpatialRepresentationType.Length > 0)
            {
                foreach (var spatialrepresentation in SpatialRepresentationType)
                {
                    writer.WriteStartElement(NamespacePrefix, "spatialRepresentationType", NamespaceUrl);
                    writer.WriteString(spatialrepresentation);
                    writer.WriteEndElement();
                }
            }

            if (SpatialResolution != null && SpatialResolution.Length > 0)
            {
                foreach (var spatialResolution in SpatialResolution)
                {
                    spatialResolution.NamespacePrefix = NamespacePrefix;
                    spatialResolution.NamespaceUrl = NamespaceUrl;
                    spatialResolution.WriteXml(writer);
                }
            }

            if (TemporalResolution != null && TemporalResolution.Length > 0)
            {
                foreach (var temporalResolution in TemporalResolution)
                {
                    temporalResolution.NamespacePrefix = NamespacePrefix;
                    temporalResolution.NamespaceUrl = NamespaceUrl;
                    temporalResolution.WriteXml(writer);
                }
            }

            if (TopicCategory != null && TopicCategory.Length > 0)
            {
                foreach (var topicCategory in TopicCategory)
                {
                    writer.WriteStartElement(NamespacePrefix, "topicCategory", NamespaceUrl);

                    writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                    writer.WriteString(topicCategory);
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                }
            }

            if (Extent != null && Extent.Length > 0)
            {
                foreach (var extent in Extent)
                {
                    writer.WriteStartElement(NamespacePrefix, "extent", NamespaceUrl);

                    extent.NamespacePrefix = "gex";
                    extent.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/gex/1.0";
                    extent.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (ResourceSpecificUsage != null && ResourceSpecificUsage.Length > 0)
            {
                foreach (var resourceSpecificUsage in ResourceSpecificUsage)
                {
                    writer.WriteStartElement(NamespacePrefix, "resourceSpecificUsage", NamespaceUrl);

                    resourceSpecificUsage.NamespacePrefix = NamespacePrefix;
                    resourceSpecificUsage.NamespaceUrl = NamespaceUrl;
                    resourceSpecificUsage.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (AssociatedResource != null && AssociatedResource.Length > 0)
            {
                foreach (var associatedResource in AssociatedResource)
                {
                    writer.WriteStartElement(NamespacePrefix, "associatedResource", NamespaceUrl);

                    associatedResource.NamespaceUrl = NamespaceUrl;
                    associatedResource.NamespacePrefix = NamespacePrefix;
                    associatedResource.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (ProcessingLevel != null)
            {
                ProcessingLevel.NamespacePrefix = NamespacePrefix;
                ProcessingLevel.NamespaceUrl = NamespaceUrl;
                ProcessingLevel.WriteXml(writer);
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
            //public CI_Citation Citation { get; set; }
            if (!Citation.IsInitialized)
            {
                Dictionary<string, string>
                    citationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Citation/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (citationAttributes.Count > 0)
                {
                    Citation.Parse($"{basePath}/Citation", citationAttributes);
                }
            }

            //public string Abstract { get; set; }
            if (attributes.ContainsKey($"{basePath}/Abstract"))
            {
                Abstract = attributes[$"{basePath}/Abstract"];
            }

            //public string Purpose { get; set; }
            if (attributes.ContainsKey($"{basePath}/Purpose"))
            {
                Purpose = attributes[$"{basePath}/Purpose"];
            }

            //public string[] Credit { get; set; }
            Dictionary<string, string>
                creditAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Credit[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (creditAttributes != null && creditAttributes.Count > 0)
            {
                short i = 0;
                string creditValue = string.Empty;
                do
                {
                    if (creditAttributes.ContainsKey($"{basePath}/Credit[{i}]"))
                    {
                        creditValue =
                            creditAttributes.Where(itm => itm.Key.Contains($"{basePath}/Credit[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(creditValue))
                        {
                            var localCredit = Credit.ToList();
                            localCredit.Add(creditValue);
                            Credit = localCredit.ToArray();
                        }

                        i++;
                    }
                }
                while (creditAttributes.ContainsKey($"{basePath}/Credit[{i}]"));
            }
            else
            {
                creditAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Credit/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (creditAttributes.Count > 0)
                {
                    var creditValue =
                            creditAttributes.Where(itm => itm.Key.Contains($"{basePath}/Credit"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(creditValue))
                    {
                        var localCredit = Credit.ToList();
                        localCredit.Add(creditValue);
                        Credit = localCredit.ToArray();
                    }
                }
            }

            //public string[] Status { get; set; }
            Dictionary<string, string>
                statusAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Status[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (statusAttributes != null && statusAttributes.Count > 0)
            {
                short i = 0;
                string statusValue = string.Empty;
                do
                {
                    if (statusAttributes.ContainsKey($"{basePath}/Status[{i}]"))
                    {
                        statusValue =
                            statusAttributes.Where(itm => itm.Key.Contains($"{basePath}/Status[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(statusValue))
                        {
                            var localStatus = Status.ToList();
                            localStatus.Add(statusValue);
                            Status = localStatus.ToArray();
                        }

                        i++;
                    }
                }
                while (statusAttributes.ContainsKey($"{basePath}/Status[{i}]"));
            }
            else
            {
                statusAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Status/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (statusAttributes.Count > 0)
                {
                    var statusValue =
                            statusAttributes.Where(itm => itm.Key.Contains($"{basePath}/Status"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(statusValue))
                    {
                        var localStatus = Status.ToList();
                        localStatus.Add(statusValue);
                        Status = localStatus.ToArray();
                    }
                }
            }

            //public CI_Responsibility[] PointOfContact { get; set; }
            Dictionary<string, string>
               pointOfContactAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/PointOfContact[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (pointOfContactAttributes != null && pointOfContactAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    pointOfContactAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/PointOfContact[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (pointOfContactAttributes != null && pointOfContactAttributes.Count > 0)
                    {
                        var ciResponsibility = new CI_Responsibility();
                        ciResponsibility.Parse($"{basePath}/PointOfContact[{i}]", pointOfContactAttributes);

                        var localPointOfContact = PointOfContact.ToList();
                        localPointOfContact.Add(ciResponsibility);
                        PointOfContact = localPointOfContact.ToArray();
                    }
                }
                while (pointOfContactAttributes != null && pointOfContactAttributes.Count > 0);
            }
            else
            {
                pointOfContactAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/PointOfContact/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (pointOfContactAttributes.Count > 0)
                {
                    var ciResponsibility = new CI_Responsibility();
                    ciResponsibility.Parse($"{basePath}/PointOfContact", pointOfContactAttributes);

                    var localPointOfContact = PointOfContact.ToList();
                    localPointOfContact.Add(ciResponsibility);
                    PointOfContact = localPointOfContact.ToArray();
                }
            }

            //public string[] SpatialRepresentationType { get; set; }
            Dictionary<string, string>
                spatialRepresentationTypeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SpatialRepresentationType[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (spatialRepresentationTypeAttributes != null && spatialRepresentationTypeAttributes.Count > 0)
            {
                short i = 0;
                string spatialRepresentationValue = string.Empty;
                do
                {
                    if (spatialRepresentationTypeAttributes.ContainsKey($"{basePath}/SpatialRepresentationType[{i}]"))
                    {
                        spatialRepresentationValue =
                            spatialRepresentationTypeAttributes.Where(itm => itm.Key.Contains($"{basePath}/SpatialRepresentationType[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(spatialRepresentationValue))
                        {
                            var localSpatialRepresentationType = SpatialRepresentationType.ToList();
                            localSpatialRepresentationType.Add(spatialRepresentationValue);
                            SpatialRepresentationType = localSpatialRepresentationType.ToArray();
                        }

                        i++;
                    }
                }
                while (spatialRepresentationTypeAttributes.ContainsKey($"{basePath}/SpatialRepresentationType[{i}]"));
            }
            else
            {
                spatialRepresentationTypeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SpatialRepresentationType/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (spatialRepresentationTypeAttributes.Count > 0)
                {
                    var spatialRepresentationValue =
                            spatialRepresentationTypeAttributes.Where(itm => itm.Key.Contains($"{basePath}/SpatialRepresentationType"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(spatialRepresentationValue))
                    {
                        var localSpatialRepresentationType = SpatialRepresentationType.ToList();
                        localSpatialRepresentationType.Add(spatialRepresentationValue);
                        SpatialRepresentationType = localSpatialRepresentationType.ToArray();
                    }
                }
            }

            //public MD_Resolution[] SpatialResolution { get; set; }
            Dictionary<string, string>
               spatialResolutionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SpatialResolution[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (spatialResolutionAttributes != null && spatialResolutionAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    spatialResolutionAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/SpatialResolution[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (spatialResolutionAttributes != null && spatialResolutionAttributes.Count > 0)
                    {
                        var mdResolution = new MD_Resolution();
                        mdResolution.Parse($"{basePath}/SpatialResolution[{i}]", spatialResolutionAttributes);

                        var localSpatialResolution = SpatialResolution.ToList();
                        localSpatialResolution.Add(mdResolution);
                        SpatialResolution = localSpatialResolution.ToArray();  
                    }

                    i++;
                }
                while (spatialResolutionAttributes != null && spatialResolutionAttributes.Count > 0);
            }
            else
            {
                spatialResolutionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SpatialResolution/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (spatialRepresentationTypeAttributes.Count > 0)
                {
                    var mdResolution = new MD_Resolution();
                    mdResolution.Parse($"{basePath}/SpatialResolution", spatialResolutionAttributes);

                    var localSpatialResolution = SpatialResolution.ToList();
                    localSpatialResolution.Add(mdResolution);
                    SpatialResolution = localSpatialResolution.ToArray();
                }
            }

            //public TM_Duration[] TemporalResolution { get; set; }
            Dictionary<string, string>
               temporalResolutionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/TemporalResolution[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (temporalResolutionAttributes != null && temporalResolutionAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    temporalResolutionAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/TemporalResolution[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (temporalResolutionAttributes != null && temporalResolutionAttributes.Count > 0)
                    {
                        var tmDuration = new TM_Duration();
                        tmDuration.Parse($"{basePath}/TemporalResolution[{i}]", temporalResolutionAttributes);

                        var localTemporalResolution = TemporalResolution.ToList();
                        localTemporalResolution.Add(tmDuration);
                        TemporalResolution = localTemporalResolution.ToArray();
                    }

                    i++;
                }
                while (temporalResolutionAttributes != null && temporalResolutionAttributes.Count > 0);
            }
            else
            {
                temporalResolutionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/TemporalResolution/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (temporalResolutionAttributes.Count > 0)
                {
                    var tmDuration = new TM_Duration();
                    tmDuration.Parse($"{basePath}/TemporalResolution", temporalResolutionAttributes);

                    var localTemporalResolution = TemporalResolution.ToList();
                    localTemporalResolution.Add(tmDuration);
                    TemporalResolution = localTemporalResolution.ToArray();
                }
            }

            //public string[] TopicCategory { get; set; }
            Dictionary<string, string>
                topicCategoryAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/TopicCategory[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (topicCategoryAttributes != null && topicCategoryAttributes.Count > 0)
            {
                short i = 0;
                string topicCategoryValue = string.Empty;
                do
                {
                    if (topicCategoryAttributes.ContainsKey($"{basePath}/TopicCategory[{i}]"))
                    {
                        topicCategoryValue =
                            topicCategoryAttributes.Where(itm => itm.Key.Contains($"{basePath}/TopicCategory[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(topicCategoryValue))
                        {
                            var localTopicCategory = TopicCategory.ToList();
                            localTopicCategory.Add(topicCategoryValue);
                            TopicCategory = localTopicCategory.ToArray();
                        }

                        i++;
                    }
                }
                while (topicCategoryAttributes.ContainsKey($"{basePath}/TopicCategory[{i}]"));
            }
            else
            {
                topicCategoryAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/TopicCategory/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (topicCategoryAttributes.Count > 0)
                {
                    var topicCategoryValue =
                                topicCategoryAttributes.Where(itm => itm.Key.Contains($"{basePath}/TopicCategory"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(topicCategoryValue))
                    {
                        var localTopicCategory = TopicCategory.ToList();
                        localTopicCategory.Add(topicCategoryValue);
                        TopicCategory = localTopicCategory.ToArray();
                    }
                }
            }

            //public EX_Extent[] Extent { get; set; }
            Dictionary<string, string>
               extentAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (extentAttributes != null && extentAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    extentAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (extentAttributes != null && extentAttributes.Count > 0)
                    {
                        var exExtent = new EX_Extent();
                        exExtent.Parse($"{basePath}/Extent[{i}]", extentAttributes);

                        var localExtent = Extent.ToList();
                        localExtent.Add(exExtent);
                        Extent = localExtent.ToArray();
                    }

                    i++;
                }
                while (extentAttributes != null && extentAttributes.Count > 0);
            }
            else
            {
                extentAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (extentAttributes.Count > 0)
                {
                    var exExtent = new EX_Extent();
                    exExtent.Parse($"{basePath}/Extent", extentAttributes);

                    var localExtent = Extent.ToList();
                    localExtent.Add(exExtent);
                    Extent = localExtent.ToArray();
                }
            }

            //public MD_Usage[] ResourceSpecificUsage { get; set; }
            Dictionary<string, string>
               resourceSpecificUsageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ResourceSpecificUsage[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (resourceSpecificUsageAttributes != null && resourceSpecificUsageAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    resourceSpecificUsageAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ResourceSpecificUsage[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (resourceSpecificUsageAttributes != null && resourceSpecificUsageAttributes.Count > 0)
                    {
                        var mdUsage = new MD_Usage();
                        mdUsage.Parse($"{basePath}/ResourceSpecificUsage[{i}]", resourceSpecificUsageAttributes);

                        var localResourceSpecificUsage = ResourceSpecificUsage.ToList();
                        localResourceSpecificUsage.Add(mdUsage);
                        ResourceSpecificUsage = localResourceSpecificUsage.ToArray();
                    }

                    i++;
                }
                while (resourceSpecificUsageAttributes != null && resourceSpecificUsageAttributes.Count > 0);
            }
            else
            {
                resourceSpecificUsageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ResourceSpecificUsage/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (resourceSpecificUsageAttributes.Count > 0)
                {
                    var mdUsage = new MD_Usage();
                    mdUsage.Parse($"{basePath}/ResourceSpecificUsage", resourceSpecificUsageAttributes);

                    var localResourceSpecificUsage = ResourceSpecificUsage.ToList();
                    localResourceSpecificUsage.Add(mdUsage);
                    ResourceSpecificUsage = localResourceSpecificUsage.ToArray();
                }
            }

            //public MD_AssociatedResource[] AssociatedResource { get; set; }
            Dictionary<string, string>
               associatedResourceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/AssociatedResource[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (associatedResourceAttributes != null && associatedResourceAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    associatedResourceAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/AssociatedResource[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (associatedResourceAttributes != null && associatedResourceAttributes.Count > 0)
                    {
                        var mdAssociatedResource = new MD_AssociatedResource();
                        mdAssociatedResource.Parse($"{basePath}/AssociatedResource[{i}]", associatedResourceAttributes);

                        var localAssociatedResource = AssociatedResource.ToList();
                        localAssociatedResource.Add(mdAssociatedResource);
                        AssociatedResource = localAssociatedResource.ToArray();
                    }

                    i++;
                }
                while (associatedResourceAttributes != null && associatedResourceAttributes.Count > 0);
            }
            else
            {
                associatedResourceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/AssociatedResource/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (associatedResourceAttributes.Count > 0)
                {
                    var mdAssociatedResource = new MD_AssociatedResource();
                    mdAssociatedResource.Parse($"{basePath}/AssociatedResource", associatedResourceAttributes);

                    var localAssociatedResource = AssociatedResource.ToList();
                    localAssociatedResource.Add(mdAssociatedResource);
                    AssociatedResource = localAssociatedResource.ToArray();
                }
            }

            //public MD_Identifier ProcessingLevel { get; set; }
            if (!ProcessingLevel.IsInitialized)
            {
                Dictionary<string, string>
                    processingLevelAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProcessingLevel/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (processingLevelAttributes.Count > 0)
                {
                    ProcessingLevel.Parse($"{basePath}/ProcessingLevel", processingLevelAttributes);
                }
            }

            IsInitialized = true;
        }
    }
}
