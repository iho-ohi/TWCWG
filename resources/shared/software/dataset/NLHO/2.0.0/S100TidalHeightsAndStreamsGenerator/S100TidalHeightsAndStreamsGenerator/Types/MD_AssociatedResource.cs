using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            writer.WriteStartElement(NamespacePrefix, "name", NamespaceUrl);
            if (Name != null)
            {
                Name.NamespacePrefix = "cit";
                Name.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                Name.WriteXml(writer);
            }
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "assocationType", NamespaceUrl);
            writer.WriteStartElement(NamespacePrefix, "DS_AssocationTypeCode", NamespaceUrl);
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
    }
}
