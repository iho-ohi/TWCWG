using S100ExchangeSetGenerator.Interface;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class EX_VerticalExtent : XmlAssist, IEX_VerticalExtent
    {
        public double MinimumValue { get; set; }
        public double MaximumValue { get; set; }
        public MD_ReferenceSystem? VerticalCRSId { get; set; }

        public EX_VerticalExtent()
        {
            MinimumValue = double.NaN;
            MaximumValue = double.NaN;
            VerticalCRSId = null;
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

            var minimumValueNode = node.SelectSingleNode("MinimumValue", xmlNamespaceManager);
            if (minimumValueNode != null && !double.IsNaN(MinimumValue))
            {
                minimumValueNode.InnerText = MinimumValue.ToString().Replace(",", ".");
            }

            var maximumValueNode = node.SelectSingleNode("MaximumValue", xmlNamespaceManager);
            if (maximumValueNode != null && !double.IsNaN(MaximumValue))
            {
                maximumValueNode.InnerText = MaximumValue.ToString().Replace(",", ".");
            }

            var verticalCRSIdNode = node.SelectSingleNode("VerticalCRSId", xmlNamespaceManager);
            if (verticalCRSIdNode != null && VerticalCRSId != null)
            {
                VerticalCRSId.LoadDataIntoTemplateNode(ref verticalCRSIdNode, xmlNamespaceManager);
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
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("EX_VerticalExtent", writer);
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="elementName"></param>
        /// <param name="writer"></param>
        /// <param name="createRootElement"></param>
        public override void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true)
        {
            if (createRootElement)
            {
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            writer.WriteStartElement(NamespacePrefix, "minimumValue", NamespaceUri);
            writer.WriteStartElement("gco", "Decimal", "http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(MinimumValue.ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "maximumValue", NamespaceUri);
            writer.WriteStartElement("gco", "Decimal", "http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(MaximumValue.ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();
            writer.WriteEndElement();

            if (VerticalCRSId != null)
            {
                writer.WriteStartElement(NamespacePrefix, "verticalCRSId", NamespaceUri);

                VerticalCRSId.NamespacePrefix = NamespacePrefix;
                VerticalCRSId.NamespaceUri= NamespaceUri;
                VerticalCRSId.WriteXml(writer);

                writer.WriteEndElement();
            }

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        ///     Parses the input dictionary
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public double MinimumValue { get; set; }    
            if (attributes.ContainsKey($"{basePath}/MinimumValue"))
            {
                if (double.TryParse(attributes[$"{basePath}/MinimumValue"],
                    attributes[$"{basePath}/MinimumValue"].ToString().Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"),
                    out double minimumValue))
                {
                    MinimumValue = minimumValue;
                }
            }

            //public double MaximumValue { get; set; }
            if (attributes.ContainsKey($"{basePath}/MaximumValue"))
            {
                if (double.TryParse(attributes[$"{basePath}/MaximumValue"],
                    attributes[$"{basePath}/MaximumValue"].ToString().Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"),
                    out double maximumValue))
                {
                    MaximumValue = maximumValue;
                }
            }

            //public MD_ReferenceSystem? VerticalCRSId { get; set; }
            if (VerticalCRSId == null || !VerticalCRSId.IsInitialized)
            {
                Dictionary<string, string>
                    verticalCRSIdAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/VerticalCRSId/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (verticalCRSIdAttributes.Count > 0)
                {
                    VerticalCRSId = new MD_ReferenceSystem();
                    VerticalCRSId.Parse($"{basePath}/VerticalCRSId", verticalCRSIdAttributes);
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            MinimumValue = double.NaN;
            MaximumValue = double.NaN;
            VerticalCRSId = null;
        }
    }
}
