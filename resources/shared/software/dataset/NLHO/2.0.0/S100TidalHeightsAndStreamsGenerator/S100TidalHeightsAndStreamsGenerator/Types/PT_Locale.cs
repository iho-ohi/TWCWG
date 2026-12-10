using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
            LanguageDescription = "English";
            Country = string.Empty;
            CharacterEncoding = "UTF-8";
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
            writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);

            writer.WriteStartElement(NamespacePrefix, "language", NamespaceUrl);
            if (String.IsNullOrEmpty(Language) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "LanguageCode", NamespaceUrl);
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

            if (String.IsNullOrEmpty(Country) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "country", NamespaceUrl);
                writer.WriteString(Country);
                writer.WriteEndElement();
            }

            writer.WriteStartElement(NamespacePrefix, "characterEncoding", NamespaceUrl);
            if (String.IsNullOrEmpty(CharacterEncoding) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "MD_CharacterSetCode", NamespaceUrl);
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
    }
}
