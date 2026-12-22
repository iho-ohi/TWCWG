using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class CI_Date : XmlAssist, ICI_Date
    {
        public DateTime Date { get; set; }
        public string DateType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CI_Date()
        {
            Date = DateTime.MinValue;
            DateType = string.Empty;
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

            var dateNode = node.SelectSingleNode("Date", xmlNamespaceManager);
            if (dateNode != null && Date != DateTime.MinValue)
            {
                dateNode.InnerText = Date.ToString("yyyy-MM-dd");
            }

            var dateType = node.SelectSingleNode("DateType", xmlNamespaceManager);
            if (dateType != null && !String.IsNullOrEmpty(DateType))
            {
                dateType.InnerText = DateType;
            }

            return true;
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
            WriteXml("CI_Date", writer);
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

            if (Date != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "date", NamespaceUri);
                writer.WriteStartElement("gco", "DateTime", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Date.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            if (String.IsNullOrEmpty(DateType) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "dateType", NamespaceUri);
                writer.WriteStartElement(NamespacePrefix, "CI_DateTypeCode", NamespaceUri);
                writer.WriteAttributeString("codeList", @"http://standards.iso.org/iso/19115/resources/CodeLists/cat/codelists.xml#MD_DateTypeCode");
                writer.WriteAttributeString("codeListValue", DateType);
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
            //public DateTime Date { get; set; }
            if (attributes.ContainsKey($"{basePath}/Date"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/Date"], out DateTime date))
                {
                    Date = date;
                }
            }

            //public string DateType { get; set; }
            if (attributes.ContainsKey($"{basePath}/DateType"))
            {
                DateType = attributes[$"{basePath}/DateType"];
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Date = DateTime.MinValue;
            DateType = string.Empty;
        }
    }
}
