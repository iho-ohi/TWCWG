using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class S100_SupportFileSpecification : XmlAssist, IS100_SupportFileSpecification
    {
        /// <summary>
        ///     The name of the specification used to create the support file
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///     The version number of the specification
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        ///     The version date of the specification
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public S100_SupportFileSpecification()
        {
            Name = string.Empty;
            Version = string.Empty;
            Date = DateTime.MinValue;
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

            var nameNode = node.SelectSingleNode("Name", xmlNamespaceManager);
            if (nameNode != null && !String.IsNullOrEmpty(Name))
            {
                nameNode.InnerText = Name;
            }

            var versionNode = node.SelectSingleNode("Version", xmlNamespaceManager);
            if (versionNode != null && !String.IsNullOrEmpty(Version))
            {
                versionNode.InnerText = Version;
            }

            var dateNode = node.SelectSingleNode("Date", xmlNamespaceManager);
            if (dateNode != null && Date != DateTime.MinValue)
            {
                dateNode.InnerText = Date.ToString("yyyy-MM-dd");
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
            WriteXml("S100_SupportFileSpecification", writer);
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

            //public string Name { get; set; }
            writer.WriteStartElement(NamespacePrefix, "name", NamespaceUri);
            if (String.IsNullOrEmpty(Name) == false)
            {
                writer.WriteString(Name);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string Version { get; set; }
            if (String.IsNullOrEmpty(Version) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "version", NamespaceUri);
                writer.WriteString(Version);
                writer.WriteEndElement();
            }

            //public DateTime Date { get; set; }
            if (Date != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "date", NamespaceUri);
                writer.WriteString(Date.ToString("yyyy-MM-dd"));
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
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string Name { get; set; }
            if (attributes.ContainsKey($"{basePath}/Name"))
            {
                Name = attributes[$"{basePath}/Name"];
            }

            //public string Version { get; set; }
            if (attributes.ContainsKey($"{basePath}/Version"))
            {
                Version = attributes[$"{basePath}/Version"];
            }

            //public DateTime Date { get; set; }
            if (attributes.ContainsKey($"{basePath}/Date"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/Date"], out DateTime date))
                {
                    Date = date;
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Name = string.Empty;
            Version = string.Empty;
            Date = DateTime.MinValue;
        }
    }
}
