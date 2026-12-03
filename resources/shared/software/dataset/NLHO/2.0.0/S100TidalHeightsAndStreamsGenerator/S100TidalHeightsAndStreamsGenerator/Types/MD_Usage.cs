using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_Usage : XmlAssist, IMD_Usage
    {
        /// <summary>
        /// 
        /// </summary>
        public string SpecificUsage { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string UserContactInfo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_Usage()
        {
            SpecificUsage = string.Empty;
            UserContactInfo = string.Empty;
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
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("MD_Usage", writer);
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="elementName"></param>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true)
        {
            writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);

            writer.WriteStartElement(NamespacePrefix, "specificUsage", NamespaceUrl);
            writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(SpecificUsage);
            writer.WriteEndElement();
            writer.WriteEndElement();

            writer.WriteEndElement();
        }

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            if (attributes.ContainsKey($"{basePath}/SpecificUsage"))
            {
                SpecificUsage = attributes[$"{basePath}/SpecificUsage"];
            }

            if (attributes.ContainsKey($"{basePath}/UserContactInfo"))
            {
                UserContactInfo = attributes[$"{basePath}/UserContactInfo"];
            }
        }
    }
}
