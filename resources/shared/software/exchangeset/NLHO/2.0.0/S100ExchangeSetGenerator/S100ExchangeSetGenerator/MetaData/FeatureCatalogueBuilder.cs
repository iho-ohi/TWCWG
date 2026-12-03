using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;

namespace S100ExchangeSetGenerator.MetaData
{
    public class FeatureCatalogueBuilder : SupportFileBuilder, IFeatureCatalogueBuilder
    {
        /// <summary>
        ///     Folder name
        /// </summary>
        public string Foldername { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        public FeatureCatalogueBuilder() { }

        #region Private methods

        /// <summary>
        ///     Create file system for storage of feature catalogues
        /// </summary>
        /// <param name="file"></param>
        /// <param name="fileName"></param>
        /// <param name="versionDateString"></param>
        /// <param name="versionNumber"></param>
        /// <returns></returns>
        private bool CreateFolders(string file, string fileName, string versionDateString, string versionNumber)
        {
            if (file.Contains($"{Standard.Replace("S", "").Replace("-", "")}FC_") && file.ToUpper().Contains(".XML"))
            {
                DateTime versionDate;
                if (!DateTime.TryParse(versionDateString, out versionDate))
                {
                    versionDate = DateTime.MinValue;
                }
                string dateSubFolderName = versionDate != DateTime.MinValue ? versionDate.ToString("yyyyMMdd") : versionDateString.Replace(".", "");

                Foldername = @$"{BasePath}\{Standard.Replace("S", "").Replace("-", "")}_{versionNumber.Replace(".", "_")}_FC\{dateSubFolderName}";
                if (!Directory.Exists(Foldername))
                {
                    Directory.CreateDirectory(Foldername);
                }
                
                if (!File.Exists($@"{Foldername}\{fileName}"))
                {
                    File.Copy(file, $@"{Foldername}\{fileName}");
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns></returns>
        private static Dictionary<string, string> RemoveTemplateAtributes(Dictionary<string, string> attributes)
        {
            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/EditionNumber"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/EditionNumber");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/Purpose"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/Purpose");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/CompressionFlag"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/CompressionFlag");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureReference/Value"))
            {
                attributes.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureReference/Value");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Id"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Id");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/CertificateRef"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/CertificateRef");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Certificate"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Certificate");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/Scope"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/Scope");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/FileName"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/FileName");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/FileLocation"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/FileLocation");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/VersionNumber"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/VersionNumber");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/IssueDate"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/IssueDate");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/CompliancyCategory"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/CompliancyCategory");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/Language"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/Language");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/LanguageDescription"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/LanguageDescription");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/CharacterEncoding"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/CharacterEncoding");
            }

            return attributes;
        }

        /// <summary>
        ///     Modifies attribute collection to add information from feature catalogues
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="i"></param>
        /// <param name="fileName"></param>
        /// <param name="versionNumber"></param>
        /// <param name="versionDateString"></param>
        /// <returns></returns>
        private Dictionary<string, string> ProcessAttributes(Dictionary<string, string> attributes, int i, string fileName, string versionNumber, string versionDateString)
        {
            DateTime versionDate;
            if (!DateTime.TryParse(versionDateString, out versionDate))
            {
                versionDate = DateTime.MinValue;
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/EditionNumber"))
            {
                string editionNumber = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/EditionNumber"];
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/EditionNumber"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/EditionNumber", editionNumber);
                }
            }
            if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/EditionNumber") && !String.IsNullOrEmpty(versionNumber))
            {
                attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/EditionNumber", versionNumber.StringBefore(".", false));
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/Scope"))
            {
                string scope = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/Scope"];
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/Scope"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/Scope", scope);
                }
            }
            if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/Scope"))
            {
                attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/Scope", "featureCatalogue");
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/Purpose"))
            {
                string purpose = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/Purpose"];
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/Purpose"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/Purpose", purpose);
                }
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/CompressionFlag"))
            {
                string compressionFlag = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/CompressionFlag"];
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/CompressionFlag"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/CompressionFlag", compressionFlag);
                }
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/Language"))
            {
                var language = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/Language"];
                attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DefaultLocale/Language", language);
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/LanguageDescription"))
            {
                var languageDescription = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/LanguageDescription"];
                attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DefaultLocale/LanguageDescription", languageDescription);
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/CharacterEncoding"))
            {
                var characterEncoding = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DefaultLocale/CharacterEncoding"];
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DefaultLocale/CharacterEncoding"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DefaultLocale/CharacterEncoding", characterEncoding);
                }
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureReference/Value"))
            {
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DigitalSignatureReference/Value"))
                {
                    var digitalSignatureReference = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureReference/Value"];
                    if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DigitalSignatureReference/Value"))
                    {
                        attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DigitalSignatureReference/Value", digitalSignatureReference);
                    }
                }
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Id"))
            {
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DigitalSignatureValue[0]/SignatureOnData/Id"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DigitalSignatureValue[0]/SignatureOnData/Id", $"sig_ecd{i}");
                }
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/CertificateRef"))
            {
                string certificateRef = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/CertificateRef"];
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DigitalSignatureValue[0]/SignatureOnData/CertificateRef"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DigitalSignatureValue[0]/SignatureOnData/CertificateRef", certificateRef);
                }
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Certificate"))
            {
                string certificate = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Certificate"];
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DigitalSignatureValue[0]/SignatureOnData/Certificate"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/DigitalSignatureValue[0]/SignatureOnData/Certificate", certificate);
                }
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/Scope"))
            {
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/Scope"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/Scope", "featureCatalogue");
                }
            }
            
            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/FileName"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/FileName");
            }
            var relativeFoldername = @$"{BasePath.LastPart(@"\")}{Foldername.Replace(BasePath, "")}".Replace(@"\", "/");
            attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/FileName", $"file:/{Standard}/{relativeFoldername}/{fileName}");
                       
            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/FileLocation"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/FileLocation");
            }
            attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/FileLocation", relativeFoldername);

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/VersionNumber"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/VersionNumber");
            }
            attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/VersionNumber", versionNumber);

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/IssueDate"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/IssueDate");
            }
            attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/IssueDate", versionDate != DateTime.MinValue ? versionDate.ToString("yyyy-MM-dd") : versionDateString);

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Name"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Name");
            }
            attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Name", StandardName);

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Version"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Version");
            }
            attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Version", versionNumber);

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Date"))
            {
                attributes.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Date");
            }
            attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Date", versionDate != DateTime.MinValue ? versionDate.ToString("yyyy-MM-dd") : versionDateString);

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number"))
            {
                var number = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number"];
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Number"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/Number", number);
                }
            }

            if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/ProductIdentifier"))
            {
                attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/ProductIdentifier", Standard);
            }

            if (attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/CompliancyCategory"))
            {
                var compliancyCategory = attributes[$"/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/CompliancyCategory"];
                if (!attributes.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/CompliancyCategory"))
                {
                    attributes.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{i}]/ProductSpecification/CompliancyCategory", compliancyCategory);
                }
            }

            return attributes;
        }

        #endregion

        #region Public methods

        /// <summary>
        ///     Processes attributes to initialize feature catalogue(s)
        /// </summary>
        /// <param name="attributes"></param>
        public override Dictionary<string, string> Process(Dictionary<string, string> attributes, bool removeOnly = false)
        {
            if (!removeOnly)
            {
                if (Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + @"\Support"))
                {
                    var files = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory + @"Support");

                    short i = 0;
                    foreach (string file in files)
                    {
                        if (file.Contains($"{Standard}FC_") || file.Contains($"{Standard.Replace("S", "").Replace("-", "")}FC_"))
                        {
                            var fcXmlDom = new XmlDocument();
                            fcXmlDom.Load(file);

                            var xsdNsmgr = new XmlNamespaceManager(fcXmlDom.NameTable);
                            if (fcXmlDom.DocumentElement != null)
                            {
                                foreach (XmlAttribute attr in fcXmlDom.DocumentElement.Attributes)
                                {
                                    if (attr.Name == "xmlns")
                                    {
                                        // default namespace - only useful if you also use it explicitly in XPath
                                        xsdNsmgr.AddNamespace("", attr.Value); // note: XPath 1.0 can't use "" prefix directly in SelectNodes queries reliably
                                    }
                                    else if (attr.Name.StartsWith("xmlns:"))
                                    {
                                        var prefix = attr.LocalName; // e.g. "S122" instead of "xmlns:S122"
                                        xsdNsmgr.AddNamespace(prefix, attr.Value);
                                    }
                                }
                            }

                            var versionNumberNode = fcXmlDom.DocumentElement?.SelectSingleNode("/S100FC:S100_FC_FeatureCatalogue/S100FC:versionNumber", xsdNsmgr);
                            var versionNumber = versionNumberNode?.InnerText ?? "";
                            var fileName = @$"{Standard.Replace("S", "").Replace("-", "")}_{versionNumber.Replace(".", "_")}_FC.XML";

                            var versionDateNode = fcXmlDom.DocumentElement?.SelectSingleNode("/S100FC:S100_FC_FeatureCatalogue/S100FC:versionDate", xsdNsmgr);
                            var versionDateString = versionDateNode?.InnerText ?? "";

                            if (CreateFolders(file, fileName, versionDateString, versionNumber))
                            {
                                attributes = ProcessAttributes(attributes, i, fileName, versionNumber, versionDateString);
                            }

                            i++;
                        }
                    }
                }
            }

            return RemoveTemplateAtributes(attributes); 
        }

        #endregion

    }
}
