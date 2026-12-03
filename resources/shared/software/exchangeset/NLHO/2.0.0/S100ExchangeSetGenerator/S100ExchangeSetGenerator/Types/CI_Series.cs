using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class CI_Series : XmlAssist, ICI_Series
    {
        public string Name { get; set; }
        public string IssueIdentification { get; set; }
        public string Page { get; set; }

        public CI_Series()
        {
            Name = string.Empty;
            IssueIdentification = string.Empty;
            Page = string.Empty;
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
            WriteXml("CI_Series", writer);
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
            if (Name != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "name", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Name);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string IssueIdentification { get; set; }
            if (IssueIdentification != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "issueIdentification", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(IssueIdentification);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string Page { get; set; }
            if (Page != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "page", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Page);
                writer.WriteEndElement();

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
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string Name { get; set; }
            if (attributes.ContainsKey($"{basePath}/Name"))
            {
                Name = attributes[$"{basePath}/Name"];
            }

            //public string IssueIdentification { get; set; }
            if (attributes.ContainsKey($"{basePath}/IssueIdentification"))
            {
                IssueIdentification = attributes[$"{basePath}/IssueIdentification"];
            }

            //public string Page { get; set; }
            if (attributes.ContainsKey($"{basePath}/Page"))
            {
                Page = attributes[$"{basePath}/Page"];
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Name = string.Empty;
            IssueIdentification = string.Empty;
            Page = string.Empty;
        }
    }
}
