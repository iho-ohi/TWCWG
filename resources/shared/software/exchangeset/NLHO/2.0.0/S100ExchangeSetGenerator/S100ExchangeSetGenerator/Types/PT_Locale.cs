using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class PT_Locale : XmlAssist, IPT_Locale
    {
        /// <summary>
        ///     Designation of the local language
        /// </summary>
        public string Language { get; set; }

        /// <summary>
        ///     Descriptive version of Language
        /// </summary>
        public string LanguageDescription { get; set; }

        /// <summary>
        ///     Designation of the specific country of the local language
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        ///     Designation of the characterset to be used to encode the textual value of the locale. Use MD_CharacterSetCode defined in ISO 19115-1.
        /// </summary>
        public string CharacterEncoding { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public PT_Locale()
        {
            Language = "eng";
            LanguageDescription = "eng";
            Country = string.Empty;
            CharacterEncoding = "UTF-8";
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

            var languageNode = node.SelectSingleNode("Language", xmlNamespaceManager);
            if (languageNode != null && !String.IsNullOrEmpty(Language))
            {
                languageNode.InnerText = Language;
            }

            var languageDescriptionNode = node.SelectSingleNode("LanguageDescription", xmlNamespaceManager);
            if (languageDescriptionNode != null && !String.IsNullOrEmpty(LanguageDescription))
            {
                languageDescriptionNode.InnerText = LanguageDescription;
            }

            var countryNode = node.SelectSingleNode("Country", xmlNamespaceManager);
            if (countryNode != null && !String.IsNullOrEmpty(Country))
            {
                countryNode.InnerText = Country;
            }

            var characterEncodingNode = node.SelectSingleNode("CharacterEncoding", xmlNamespaceManager);
            if (characterEncodingNode != null)
            {
                characterEncodingNode.InnerText = CharacterEncoding;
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
                return;
            }

            reader.ReadStartElement(); //<S100XC:defaultLocale>
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
                return;
            }

            reader.ReadStartElement(); //<lan:PT_Locale>
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();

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

                if (reader.NamespaceURI != "http://standards.iso.org/iso/19115/-3/lan/1.0")
                {
                    reader.Skip();
                }

                switch (reader.LocalName)
                {
                    case "language":
                        Language = ReadType("language", "LanguageCode", "http://standards.iso.org/iso/19115/-3/lan/1.0", reader);
                        LanguageDescription = Language;
                        break;

                    case "languageDescription":
                        LanguageDescription = reader.ReadElementContentAsString();
                        break;

                    case "country":
                        Country = reader.ReadElementContentAsString();
                        break;

                    case "characterEncoding":
                        CharacterEncoding = ReadType("characterEncoding", "MD_CharacterSetCode", "http://standards.iso.org/iso/19115/-3/lan/1.0", reader);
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
        /// 
        /// </summary>
        /// <param name="wrapperElement"></param>
        /// <param name="localName"></param>
        /// <param name="namespaceUri"></param>
        /// <param name="reader"></param>
        private static string ReadType(string wrapperElement, string localName, string namespaceUri, XmlReader reader)
        {
            if (!String.IsNullOrEmpty(wrapperElement))
            {
                reader.ReadStartElement(wrapperElement, namespaceUri);
            }

            try
            {
                if (reader.NodeType == XmlNodeType.Element
                    && reader.LocalName == localName
                    && reader.NamespaceURI == namespaceUri)
                {
                    return reader.ReadElementContentAsString();
                }
                else
                {
                    reader.Skip();
                }
            }
            finally
            {
                if (!String.IsNullOrEmpty(wrapperElement))
                {
                    reader.ReadEndElement();
                }
            }

            return string.Empty;
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("PT_Locale", writer);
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
            writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);

            writer.WriteStartElement(NamespacePrefix, "language", NamespaceUri);
            if (!String.IsNullOrEmpty(Language))
            {
                writer.WriteStartElement(NamespacePrefix, "LanguageCode", NamespaceUri);
                writer.WriteAttributeString("codeList", @"http://www.iho.int/S100/5.0.0/resources/Codelists/cat/codelists.xml#S100_MD_LanguageCode");
                writer.WriteAttributeString("codeListValue", Language);

                writer.WriteString(LanguageDescription);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            if (!String.IsNullOrEmpty(Country))
            {
                writer.WriteStartElement(NamespacePrefix, "country", NamespaceUri);
                writer.WriteString(Country);
                writer.WriteEndElement();
            }

            writer.WriteStartElement(NamespacePrefix, "characterEncoding", NamespaceUri);
            if (!String.IsNullOrEmpty(CharacterEncoding))
            {
                writer.WriteStartElement(NamespacePrefix, "MD_CharacterSetCode", NamespaceUri);
                writer.WriteAttributeString("codeList", @"http://standards.iso.org/iso/19115/resources/Codelists/cat/codelists.xml#MD_ClassificationCode");
                writer.WriteAttributeString("codeListValue", CharacterEncoding);

                writer.WriteString(CharacterEncoding);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            writer.WriteEndElement();
        }

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string Language { get; set; }
            if (attributes.ContainsKey($"{basePath}/Language"))
            {
                Language = attributes[$"{basePath}/Language"];
            }

            //public string LanguageDescription { get; set; }
            if (attributes.ContainsKey($"{basePath}/LanguageDescription"))
            {
                LanguageDescription = attributes[$"{basePath}/LanguageDescription"];
            }

            //public string Country { get; set; }
            if (attributes.ContainsKey($"{basePath}/Country"))
            {
                Country = attributes[$"{basePath}/Country"];
            }

            //public string CharacterEncoding { get; set; }
            if (attributes.ContainsKey($"{basePath}/CharacterEncoding"))
            {
                CharacterEncoding = attributes[$"{basePath}/CharacterEncoding"];
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Language = "eng";
            LanguageDescription = "eng";
            Country = string.Empty;
            CharacterEncoding = "UTF-8";
        }
    }
}
