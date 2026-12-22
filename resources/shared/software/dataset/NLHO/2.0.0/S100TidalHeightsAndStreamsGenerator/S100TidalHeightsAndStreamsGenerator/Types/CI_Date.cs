using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            if (Date != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "date", NamespaceUrl);
                writer.WriteStartElement("gco", "DateTime", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Date.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            if (String.IsNullOrEmpty(DateType) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "dateType", NamespaceUrl);
                writer.WriteStartElement(NamespacePrefix, "CI_DateTypeCode", NamespaceUrl);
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
    }
}
