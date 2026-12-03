using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_AssociatedResource : XmlAssist, IMD_AssociatedResource
    {
        public CI_Citation Name { get; set; }
        public string AssociationType { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public MD_AssociatedResource()
        {
            Name = new CI_Citation();
            AssociationType= string.Empty;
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
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("MD_AssociatedResource", writer);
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

            writer.WriteStartElement(NamespacePrefix, "name", NamespaceUri);
            if (Name != null)
            {
                Name.NamespacePrefix = "cit";
                Name.NamespaceUri = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                Name.WriteXml(writer);
            }
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "assocationType", NamespaceUri);
            writer.WriteStartElement(NamespacePrefix, "DS_AssocationTypeCode", NamespaceUri);
            writer.WriteAttributeString("codeList", "http://standards.iso.org/iso/19115/-3/mri/1.0");
            writer.WriteAttributeString("codeListValue", AssociationType);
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
            //public CI_Citation Name { get; set; }
            if (Name.IsInitialized == false)
            {
                Dictionary<string, string>
                   nameAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Name/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (nameAttributes.Count() > 0)
                {
                    Name.Parse($"{basePath}/Name", nameAttributes);
                }
            }

            //public string AssociationType { get; set; }
            if (attributes.ContainsKey($"{basePath}/AssociationType"))
            {
                AssociationType = attributes[$"{basePath}/AssociationType"];
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Name = new CI_Citation();
            AssociationType = string.Empty;
        }
    }
}
