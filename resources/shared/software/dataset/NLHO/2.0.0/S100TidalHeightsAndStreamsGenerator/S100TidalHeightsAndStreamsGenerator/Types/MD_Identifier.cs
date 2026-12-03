using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_Identifier : XmlAssist, IMD_Identifier
    {
        public string Code { get; set; }
        public string Description { get; set; }

        public MD_Identifier()
        {
            Code = string.Empty;
            Description = string.Empty;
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
            WriteXml("MD_Identifier", writer);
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

            if (String.IsNullOrEmpty(Code) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "code", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Code);
                writer.WriteEndElement();

                writer.WriteEndElement();

            }

            if (String.IsNullOrEmpty(Description) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "description", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Description);
                writer.WriteEndElement();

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
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string Code { get; set; }
            if (attributes.ContainsKey($"{basePath}/Code"))
            {
                Code = attributes[$"{basePath}/Code"];
            }

            //public string Description { get; set; }
            if (attributes.ContainsKey($"{basePath}/Description"))
            {
                Description = attributes[$"{basePath}/Description"];
            }

            IsInitialized = true;
        }
    }
}