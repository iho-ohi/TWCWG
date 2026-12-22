using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class S100_TemporalExtent : XmlAssist, IS100_TemporalExtent
    {
        /// <summary>
        ///     The instant at which the temporal extent begins
        /// </summary>
        public DateTime TimeInstantBegin { get; set; }

        /// <summary>
        ///     The instant at which the temporal extent ends
        /// </summary>
        public DateTime TimeInstantEnd { get; set; }

        public S100_TemporalExtent()
        {
            TimeInstantBegin = DateTime.MinValue;
            TimeInstantEnd = DateTime.MinValue;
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

            var timeInstantBeginNode = node.SelectSingleNode("TimeInstantBegin", xmlNamespaceManager);
            if (timeInstantBeginNode != null && TimeInstantBegin != DateTime.MinValue)
            {
                timeInstantBeginNode.InnerText = TimeInstantBegin.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
            }

            var timeInstantEndNode = node.SelectSingleNode("TimeInstantEnd", xmlNamespaceManager);
            if (timeInstantEndNode != null && TimeInstantEnd != DateTime.MinValue)
            {
                timeInstantEndNode.InnerText = TimeInstantEnd.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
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
                    case "timeInstantBegin":
                        TimeInstantBegin = reader.ReadElementContentAsDateTime();
                        break;

                    case "timeInstantEnd":
                        TimeInstantEnd = reader.ReadElementContentAsDateTime();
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
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_TemporalExtent", writer);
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

            if (TimeInstantBegin != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "timeInstantBegin", NamespaceUri);
                writer.WriteString(TimeInstantBegin.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"));
                writer.WriteEndElement();
            }

            if (TimeInstantEnd != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "timeInstantEnd", NamespaceUri);
                writer.WriteString(TimeInstantEnd.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"));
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
        /// <param name="attributes"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            if (attributes.ContainsKey($"{basePath}/TimeInstantBegin"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/TimeInstantBegin"], out DateTime timeInstantBegin))
                {
                    TimeInstantBegin = timeInstantBegin;
                }
            }

            if (attributes.ContainsKey($"{basePath}/TimeInstantEnd"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/TimeInstantEnd"], out DateTime timeInstantEnd))
                {
                    TimeInstantEnd = timeInstantEnd;
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            TimeInstantBegin = DateTime.MinValue;
            TimeInstantEnd = DateTime.MinValue;
        }
    }
}
