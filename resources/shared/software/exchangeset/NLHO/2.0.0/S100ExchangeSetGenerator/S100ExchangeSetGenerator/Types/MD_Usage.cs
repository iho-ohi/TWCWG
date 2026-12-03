using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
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

            var specificUsageNode = node.SelectSingleNode("SpecificUsage", xmlNamespaceManager);
            if (specificUsageNode != null && !String.IsNullOrEmpty(SpecificUsage))
            {
                specificUsageNode.InnerText = SpecificUsage;
            }

            var userContactInfoNode = node.SelectSingleNode("UserContactInfo", xmlNamespaceManager);
            if (userContactInfoNode != null && !String.IsNullOrEmpty(UserContactInfo))
            {
                userContactInfoNode.InnerText = UserContactInfo;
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

            reader.ReadStartElement();
            if (reader.IsEmptyElement)
            {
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

                switch (reader.LocalName)
                {
                    case "specificUsage":
                        SpecificUsage = reader.ReadElementContentAsString();
                        break;

                    case "userContactInfo":
                        UserContactInfo = reader.ReadElementContentAsString();
                        break;

                    default:
                        reader.Skip();
                        break;
                }
            }

            reader.ReadEndElement();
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
            writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);

            writer.WriteStartElement(NamespacePrefix, "specificUsage", NamespaceUri);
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

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            SpecificUsage = string.Empty;
            UserContactInfo = string.Empty;
        }
    }
}
