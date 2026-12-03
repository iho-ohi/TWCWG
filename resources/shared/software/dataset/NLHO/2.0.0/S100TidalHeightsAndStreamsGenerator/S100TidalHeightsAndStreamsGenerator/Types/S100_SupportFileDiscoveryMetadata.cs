using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
            DigitalSignatureValue = Array.Empty<S100_DigitalSignatureValue>();
            DefaultLocale = new PT_Locale();
            SupportedResource = Array.Empty<string>();
            ResourcePurpose = null;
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            //public string FileName { get; set; }
            writer.WriteStartElement(NamespacePrefix, "fileName", NamespaceUrl);
            if (String.IsNullOrEmpty(FileName) == false)
            {
                writer.WriteString(FileName);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public S100_SupportFileRevisionStatus? RevisionStatus { get; set; }
            writer.WriteStartElement(NamespacePrefix, "revisionStatus", NamespaceUrl);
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
            writer.WriteStartElement(NamespacePrefix, "editionNumber", NamespaceUrl);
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
                writer.WriteStartElement(NamespacePrefix, "issueDate", NamespaceUrl);
                writer.WriteString(IssueDate.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();
            }

            //public S100_SupportFileSpecification? SupportFileSpecification { get; set; }
            if (SupportFileSpecification != null)
            {
                SupportFileSpecification.NamespacePrefix = NamespacePrefix;
                SupportFileSpecification.NamespaceUrl = NamespaceUrl;
                SupportFileSpecification.WriteXml("supportFileSpecification", writer);
            }

            //public S100_SupportFileFormatEnum? DataType { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dataType", NamespaceUrl);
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
            if (String.IsNullOrEmpty(Comment) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "comment", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Comment);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public bool? CompressionFlag { get; set; }
            writer.WriteStartElement(NamespacePrefix, "compressionFlag", NamespaceUrl);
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
            writer.WriteStartElement(NamespacePrefix, "digitalSignatureReference", NamespaceUrl);
            if (DigitalSignatureReference != null)
            {
                DigitalSignatureReference.NamespacePrefix = NamespacePrefix;
                DigitalSignatureReference.NamespaceUrl = NamespaceUrl;
                DigitalSignatureReference.WriteXml("", writer, false);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public S100_DigitalSignatureValue[] DigitalSignatureValue { get; set; }
            if (DigitalSignatureValue != null && DigitalSignatureValue.Length > 0)
            {
                short i = 1;
                foreach (S100_DigitalSignatureValue digitalSignatureValue in DigitalSignatureValue)
                {
                    digitalSignatureValue.NamespacePrefix = NamespacePrefix;
                    digitalSignatureValue.NamespaceUrl = NamespaceUrl;

                    if (digitalSignatureValue.SignatureOnData != null)
                    {
                        digitalSignatureValue.SignatureOnData.Id = $"sig_{i++}"; // create unique signatures in the scope of this instance
                    }

                    digitalSignatureValue.WriteXml("digitalSignatureValue", writer);
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "digitalSignatureValue", NamespaceUrl);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            //public PT_Locale? DefaultLocale { get; set; }
            if (DefaultLocale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "defaultLocale", NamespaceUrl);
                DefaultLocale.NamespacePrefix = "lan";
                DefaultLocale.NamespaceUrl = @"http://standards.iso.org/iso/19115/-3/lan/1.0";

                DefaultLocale.WriteXml(writer);
                writer.WriteEndElement();
            }

            //public string SupportedResource { get; set; }
            foreach (string supportedResource in SupportedResource)
            {
                writer.WriteStartElement(NamespacePrefix, "supportedResource", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(supportedResource);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public S100_ResourcePurpose? ResourcePurpose { get; set; }
            if (ResourcePurpose != null)
            {
                writer.WriteStartElement(NamespacePrefix, "resourcePurpose", NamespaceUrl);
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
            if (attributes.ContainsKey($"{basePath}/RevisionStatus"))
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
            if (SupportFileSpecification == null || SupportFileSpecification.IsInitialized == false)
            {
                Dictionary<string, string>
                   supportFileSpecificationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SupportFileSpecification/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (supportFileSpecificationAttributes.Count() > 0)
                {
                    SupportFileSpecification = new S100_SupportFileSpecification();
                    SupportFileSpecification.Parse($"{basePath}/SupportFileSpecification", supportFileSpecificationAttributes);
                }
            }

            //public S100_SupportFileFormatEnum? DataType { get; set; }
            if (attributes.ContainsKey($"{basePath}/DataType"))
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
                    CompressionFlag = (attributes[$"{basePath}/CompressionFlag"] ?? "0") == "1" ? true : false;
                }
            }

            //public S100_DigitalSignatureReference? DigitalSignatureReference { get; set; }
            if (DigitalSignatureReference == null || !DigitalSignatureReference.IsInitialized)
            {
                Dictionary<string, string>
                    digitalSignatureReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureReference/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (digitalSignatureReferenceAttributes.Count() > 0)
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
                var localDigitalSignatureValues = DigitalSignatureValue.ToList();
                do
                {
                    digitalSignatureValueAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureValue[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (digitalSignatureValueAttributes != null && digitalSignatureValueAttributes.Count > 0)
                    {
                        var digitalSignatureValue = new S100_DigitalSignatureValue();
                        digitalSignatureValue.Parse($"{basePath}/DigitalSignatureValue[{i}]", digitalSignatureValueAttributes);

                        localDigitalSignatureValues.Add(digitalSignatureValue);
                    }

                    i++;
                }
                while (digitalSignatureValueAttributes != null && digitalSignatureValueAttributes.Count > 0);
                DigitalSignatureValue = localDigitalSignatureValues.ToArray();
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
            if (DefaultLocale == null || DefaultLocale.IsInitialized == false)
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
                var localLayerId = SupportedResource.ToList();
                do
                {
                    if (supportedResourceAttributes.ContainsKey($"{basePath}/LayerID[{i}]"))
                    {
                        supportedResourceValue =
                            supportedResourceAttributes.Where(itm => itm.Key.Contains($"{basePath}/SupportedResource[{i}]"))?.First().Value ?? "";

                        if (String.IsNullOrEmpty(supportedResourceValue) == false)
                        {
                            localLayerId.Add(supportedResourceValue);
                        }

                        i++;
                    }
                }
                while (supportedResourceAttributes.ContainsKey($"{basePath}/SupportedResource[{i}]"));
                SupportedResource = localLayerId.ToArray();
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
            if (attributes.ContainsKey($"{basePath}/ResourcePurpose"))
            {
                ResourcePurpose = Enum.Parse<S100_ResourcePurposeEnum>(attributes[$"{basePath}/ResourcePurpose"], true);
            }

            IsInitialized = true;
        }
    }
}