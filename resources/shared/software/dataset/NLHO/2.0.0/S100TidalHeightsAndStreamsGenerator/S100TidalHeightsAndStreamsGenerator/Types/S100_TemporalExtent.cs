using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            if (TimeInstantBegin != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "timeInstantBegin", NamespaceUrl);
                writer.WriteString(TimeInstantBegin.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"));
                writer.WriteEndElement();
            }

            if (TimeInstantEnd != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "timeInstantEnd", NamespaceUrl);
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
    }
}
