using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class S100_CatalogueMetadata : XmlAssist, IS100_CatalogueMetadata
    {        
        /// <summary>
        ///     The name of the catalogue
        /// </summary>
        public string[] FileName { get; set; }

        /// <summary>
        ///     Full location from the exchange set root director
        /// </summary>
        public string[] FileLocation { get; set; }

        /// <summary>
        ///     Subject domain of the catalogue
        /// </summary>
        public S100_CatalogueScopeEnum[] Scope { get; set; }

        /// <summary>
        ///     The version number of the product specification
        /// </summary>
        public string[] VersionNumber { get; set; }

        /// <summary>
        ///     The version date of the product specification
        /// </summary>
        public DateTime[] IssueDate { get; set; }

        /// <summary>
        ///     The product specification used to create this file
        /// </summary>
        public S100_ProductSpecification[] ProductSpecification { get; set; }

        /// <summary>
        ///     Digital signature of the file
        /// </summary>
        public S100_DigitalSignatureReference DigitalSignatureReference { get; set; }

        /// <summary>
        ///     Value derived from the digital signature
        /// </summary>
        public S100_DigitalSignatureValue DigitalSignatureValue { get; set; }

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
        public S100_CatalogueMetadata()
        {
            FileName = [];
            FileLocation = [];
            Scope = [];
            VersionNumber = [];
            IssueDate = [];
            ProductSpecification = [];
            DigitalSignatureReference = new S100_DigitalSignatureReference();
            DigitalSignatureValue = new S100_DigitalSignatureValue();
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





            return true;
        }

        public override void ReadXml(XmlReader reader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_CatalogueMetadata", writer);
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

            if (FileName != null && FileName.Length > 0)
            {
                foreach (string filename in FileName)
                {
                    writer.WriteStartElement(NamespacePrefix, "filename", NamespaceUri);
                    writer.WriteString(filename);
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "filename", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            if (FileLocation != null && FileLocation.Length > 0)
            {
                foreach (string filelocation in FileLocation)
                {
                    writer.WriteStartElement(NamespacePrefix, "filelocation", NamespaceUri);
                    writer.WriteString(filelocation);
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "filelocation", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            if (Scope != null && Scope.Length > 0)
            {
                foreach (var scope in Scope)
                {
                    writer.WriteStartElement(NamespacePrefix, "scope", NamespaceUri);
                    writer.WriteString(scope.ToString().LastPart(".").ToCamelCase());
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "scope", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            if (VersionNumber != null && VersionNumber.Length > 0)
            {
                foreach (string versionNumber in VersionNumber)
                {
                    writer.WriteStartElement(NamespacePrefix, "versionNumber", NamespaceUri);
                    writer.WriteString(versionNumber);
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "versionNumber", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            if (IssueDate != null && IssueDate.Length > 0)
            {
                foreach (DateTime issueDate in IssueDate)
                {
                    writer.WriteStartElement(NamespacePrefix, "issueDate", NamespaceUri);
                    writer.WriteString(issueDate.ToString("yyyy-MM-dd"));
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "issueDate", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
                writer.WriteEndElement();
            }

            if (ProductSpecification != null && ProductSpecification.Length > 0)
            {
                foreach (S100_ProductSpecification productSpecification in ProductSpecification)
                {
                    productSpecification.NamespacePrefix = NamespacePrefix;
                    productSpecification.NamespaceUri = NamespaceUri;
                    productSpecification.WriteXml(writer);
                }
            }

            if (DigitalSignatureReference != null)
            {
                DigitalSignatureReference.NamespacePrefix = NamespacePrefix;
                DigitalSignatureReference.NamespaceUri = NamespaceUri;
                DigitalSignatureReference.WriteXml("digitalSignatureReference", writer);
            }

            if (DigitalSignatureValue != null)
            {
                DigitalSignatureValue.NamespacePrefix = NamespacePrefix;
                DigitalSignatureValue.NamespaceUri = NamespaceUri;
                DigitalSignatureValue.WriteXml("digitalSignatureValue", writer);
            }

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
            //public string[] FileName { get; set; }
            Dictionary<string, string>
               fileNameAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/FileName[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (fileNameAttributes != null && fileNameAttributes.Count > 0)
            {
                string fileNameValue = string.Empty;
                short i = 0;
                do
                {
                    if (fileNameAttributes.ContainsKey($"{basePath}/FileName[{i}]"))
                    {
                        fileNameValue =
                            fileNameAttributes.Where(itm => itm.Key.Contains($"{basePath}/FileName[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(fileNameValue))
                        {
                            if (FileName.Length > i)
                            {
                                FileName[i] = fileNameValue;
                            }
                            else
                            {
                                var localFileName = FileName.ToList();
                                localFileName.Add(fileNameValue);
                                FileName = localFileName.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (fileNameAttributes.ContainsKey($"{basePath}/FileName[{i}]"));
            }
            else 
            { 
                fileNameAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/FileName/")).ToDictionary(kv => kv.Key, kv => kv.Value); 
                if (fileNameAttributes.Count > 0)
                {
                    var fileNameValue =
                            fileNameAttributes.Where(itm => itm.Key.Contains($"{basePath}/FileName"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(fileNameValue))
                    {
                        var localFileName = FileName.ToList();
                        localFileName.Add(fileNameValue);
                        FileName = localFileName.ToArray();
                    }
                }
            }

            //public string[] FileLocation { get; set; }
            Dictionary<string, string>
                fileLocationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/FileLocation[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (fileLocationAttributes != null && fileLocationAttributes.Count > 0)
            {
                string fileLocationValue = string.Empty;
                short i = 0;
                do
                {
                    if (fileLocationAttributes.ContainsKey($"{basePath}/FileLocation[{i}]"))
                    {
                        fileLocationValue =
                            fileLocationAttributes.Where(itm => itm.Key.Contains($"{basePath}/FileLocation[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(fileLocationValue))
                        {
                            if (FileLocation.Length > i)
                            {
                                FileLocation[i] = fileLocationValue;
                            }
                            else
                            {
                                var localFileLocation = FileLocation.ToList();
                                localFileLocation.Add(fileLocationValue);
                                FileLocation = localFileLocation.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (fileLocationAttributes.ContainsKey($"{basePath}/FileLocation[{i}]"));
            }
            else
            {
                fileLocationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/FileLocation/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (fileLocationAttributes.Count > 0)
                {
                    var fileLocationValue =
                            fileLocationAttributes.Where(itm => itm.Key.Contains($"{basePath}/FileLocation"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(fileLocationValue))
                    {
                        var localFileLocation = FileLocation.ToList();
                        localFileLocation.Add(fileLocationValue);
                        FileLocation = localFileLocation.ToArray();
                    }
                }
            }

            //public string[] Scope { get; set; }
            Dictionary<string, string>
                scopeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Scope[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (scopeAttributes != null && scopeAttributes.Count > 0)
            {
                string scopeStringValue = string.Empty;
                short i = 0;
                do
                {
                    if (scopeAttributes.ContainsKey($"{basePath}/Scope[{i}]"))
                    {
                        scopeStringValue =
                            scopeAttributes.Where(itm => itm.Key.Contains($"{basePath}/Scope[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(scopeStringValue))
                        {
                            var scopeValue = Enum.Parse<S100_CatalogueScopeEnum>(scopeStringValue, true);
                            if (Scope.Length > i)
                            {
                                Scope[i] = scopeValue;
                            }
                            else
                            {
                                var localScope = Scope.ToList();
                                localScope.Add(scopeValue);
                                Scope = localScope.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (scopeAttributes.ContainsKey($"{basePath}/Scope[{i}]"));
            }
            else
            {
                scopeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Scope/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (scopeAttributes.Count > 0)
                {
                    var scopeStringValue =
                           scopeAttributes.Where(itm => itm.Key.Contains($"{basePath}/Scope"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(scopeStringValue))
                    {
                        var scopeValue = Enum.Parse<S100_CatalogueScopeEnum>(scopeStringValue, true);
                        var localScope = Scope.ToList();
                        localScope.Add(scopeValue);
                        Scope = localScope.ToArray();
                    }
                }
            }

            //public string[] VersionNumber { get; set; }
            Dictionary<string, string>
                versionNumberAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/VersionNumber[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (versionNumberAttributes != null && versionNumberAttributes.Count > 0)
            {
                string versionNumberValue = string.Empty;
                short i = 0;
                do
                {
                    if (versionNumberAttributes.ContainsKey($"{basePath}/VersionNumber[{i}]"))
                    {
                        versionNumberValue =
                            versionNumberAttributes.Where(itm => itm.Key.Contains($"{basePath}/VersionNumber[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(versionNumberValue))
                        {
                            if (VersionNumber.Length > i)
                            {
                                VersionNumber[i] = versionNumberValue;
                            }
                            else
                            {
                                var localVersionNumber = VersionNumber.ToList();
                                localVersionNumber.Add(versionNumberValue);
                                VersionNumber = localVersionNumber.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (versionNumberAttributes.ContainsKey($"{basePath}/VersionNumber[{i}]"));
            }
            else
            {
                versionNumberAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/VersionNumber/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (versionNumberAttributes.Count > 0)
                {
                    var versionNumberValue =
                           versionNumberAttributes.Where(itm => itm.Key.Contains($"{basePath}/VersionNumber"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(versionNumberValue))
                    {
                        var localVersionNumber = VersionNumber.ToList();
                        localVersionNumber.Add(versionNumberValue);
                        VersionNumber = localVersionNumber.ToArray();
                    }
                }
            }

            //public DateTime[] IssueDate { get; set; }
            Dictionary<string, string>
                issueDateAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/IssueDate[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (issueDateAttributes != null && issueDateAttributes.Count > 0)
            {
                string issueDateValue = string.Empty;
                short i = 0;
                do
                {
                    if (issueDateAttributes.ContainsKey($"{basePath}/IssueDate[{i}]"))
                    {
                        issueDateValue =
                            issueDateAttributes.Where(itm => itm.Key.Contains($"{basePath}/IssueDate[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(issueDateValue) && DateTime.TryParse(issueDateValue, out DateTime issueDate))
                        {
                            if (IssueDate.Length > i)
                            {
                                IssueDate[i] = issueDate;
                            }
                            else
                            {
                                var localIssueDate = IssueDate.ToList();
                                localIssueDate.Add(issueDate);
                                IssueDate = localIssueDate.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (issueDateAttributes.ContainsKey($"{basePath}/IssueDate[{i}]"));
            }
            else
            {
                issueDateAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/IssueDate/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (issueDateAttributes.Count > 0)
                {
                    var issueDateValue =
                           issueDateAttributes.Where(itm => itm.Key.Contains($"{basePath}/IssueDate"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(issueDateValue) && DateTime.TryParse(issueDateValue, out DateTime issueDate))
                    {
                        var localIssueDate = IssueDate.ToList();
                        localIssueDate.Add(issueDate);
                        IssueDate = localIssueDate.ToArray();
                    }
                }
            }

            //public S100_ProductSpecification[] ProductSpecification { get; set; }
            Dictionary<string, string>
                productSpecificationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProductSpecification[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (productSpecificationAttributes != null && productSpecificationAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    productSpecificationAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ProductSpecification[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (productSpecificationAttributes != null && productSpecificationAttributes.Count > 0)
                    {
                        if (ProductSpecification.Length > i)
                        {
                            ProductSpecification[i].Parse($"{basePath}/ProductSpecification[{i}]", productSpecificationAttributes);
                        }
                        else
                        {
                            var productSpecification = new S100_ProductSpecification();
                            productSpecification.Parse($"{basePath}/ProductSpecification[{i}]", productSpecificationAttributes);

                            var localProductSpecification = ProductSpecification.ToList();
                            localProductSpecification.Add(productSpecification);
                            ProductSpecification = localProductSpecification.ToArray();
                        }
                    }

                    i++;
                }
                while (productSpecificationAttributes != null && productSpecificationAttributes.Count > 0);
            }
            else
            {
                productSpecificationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ProductSpecification/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (productSpecificationAttributes.Count > 0)
                {
                    var productSpecification = new S100_ProductSpecification();
                    productSpecification.Parse($"{basePath}/ProductSpecification", productSpecificationAttributes);

                    var localProductSpecification = ProductSpecification.ToList();
                    localProductSpecification.Add(productSpecification);
                    ProductSpecification = localProductSpecification.ToArray();
                }
            }

            //public S100_DigitalSignature DigitalSignatureReference { get; set; }
            if (!DigitalSignatureReference.IsInitialized)
            {
                Dictionary<string, string>
                    digitalSignatureReferenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureReference/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (digitalSignatureReferenceAttributes.Count > 0)
                {
                    DigitalSignatureReference.Parse($"{basePath}/DigitalSignatureReference", digitalSignatureReferenceAttributes);
                }
            }

            //public S100_DigitalSignatureValue DigitalSignatureValue { get; set; }
            if (!DigitalSignatureValue.IsInitialized)
            {
                Dictionary<string, string>
                    digitalSignatureValueAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DigitalSignatureValue/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (digitalSignatureValueAttributes.Count > 0)
                {
                    DigitalSignatureValue.Parse($"{basePath}/DigitalSignatureValue", digitalSignatureValueAttributes);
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
            FileName = [];
            FileLocation = [];
            Scope = [];
            VersionNumber = [];
            IssueDate = [];
            ProductSpecification = [];
            DigitalSignatureReference = new S100_DigitalSignatureReference();
            DigitalSignatureValue = new S100_DigitalSignatureValue();
            DefaultLocale = new PT_Locale();
            OtherLocale = [];
        }
    }
}
