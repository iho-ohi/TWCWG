using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class TM_PeriodDuration : XmlAssist, ITM_PeriodDuration
    {
        public DatasetDeliveryInterval? DeliveryInterval { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public TM_PeriodDuration()
        {
            DeliveryInterval = null;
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

            var deliveryIntervalNode = node.SelectSingleNode("DeliveryInterval", xmlNamespaceManager);
            if (deliveryIntervalNode != null && DeliveryInterval != null)
            {
                deliveryIntervalNode.InnerText = DeliveryInterval.ToString();
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public override void ReadXml(XmlReader reader)
        {
            bool isEmpty = reader.IsEmptyElement;
            reader.ReadStartElement("userDefinedMaintenanceFrequency");

            if (isEmpty) return;

            var interval = reader.ReadElementContentAsString();
            DeliveryInterval = new DatasetDeliveryInterval(interval);
            reader.ReadEndElement();
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("TM_PeriodDuration", writer);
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

            var template = DeliveryInterval?.ToString();
            writer.WriteString(template);

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            if (attributes != null && attributes.Count > 0)
            {
                DeliveryInterval = new DatasetDeliveryInterval(attributes[$"{basePath}/UserDefinedMaintenanceFrequency"]);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            DeliveryInterval = null;
        }
    }
}
