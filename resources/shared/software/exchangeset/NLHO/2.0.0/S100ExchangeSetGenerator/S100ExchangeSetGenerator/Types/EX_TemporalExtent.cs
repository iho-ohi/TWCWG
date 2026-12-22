using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class EX_TemporalExtent : XmlAssist, IEX_TemporalExtent
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public EX_TemporalExtent()
        {
            StartDate = DateTime.MinValue;
            EndDate = DateTime.MinValue;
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

            var startDateNode = node.SelectSingleNode("StartDate", xmlNamespaceManager);
            if (startDateNode != null && StartDate != DateTime.MinValue)
            {
                startDateNode.InnerText = StartDate.ToString("yyyy-MM-dd");
            }

            var endDateNode = node.SelectSingleNode("EndDate", xmlNamespaceManager);
            if (endDateNode != null && EndDate != DateTime.MinValue)
            {
                endDateNode.InnerText = EndDate.ToString("yyyy-MM-dd");
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <exception cref="NotImplementedException"></exception>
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
            WriteXml("EX_TemporalExtent", writer);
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

            writer.WriteStartElement(NamespacePrefix, "extent", NamespaceUri);
            writer.WriteStartElement("gml", "TimePeriod", "http://www.opengis.net/gml/3.2");
            writer.WriteAttributeString("gml", "id", "http://www.opengis.net/gml/3.2", Guid.NewGuid().ToString());

            writer.WriteStartElement("gml", "beginPosition", "http://www.opengis.net/gml/3.2");
            writer.WriteString(StartDate.ToString("yyyy-MM-ddTHH:mm:ssZ"));
            writer.WriteEndElement();

            writer.WriteStartElement("gml", "endPosition", "http://www.opengis.net/gml/3.2");
            writer.WriteString(EndDate.ToString("yyyy-MM-ddTHH:mm:ssZ"));
            writer.WriteEndElement();

            writer.WriteEndElement();
            writer.WriteEndElement();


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
            //public DateTime StartDate { get; set; }
            if (attributes.ContainsKey($"{basePath}/StartDate"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/StartDate"], out DateTime startDate))
                {
                    StartDate = startDate;
                }
            }

            //public DateTime EndDate { get; set; }
            if (attributes.ContainsKey($"{basePath}/EndDate"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/EndDate"], out DateTime endDate))
                {
                    EndDate = endDate;
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            StartDate = DateTime.MinValue;
            EndDate = DateTime.MinValue;
        }
    }
}
