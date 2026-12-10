using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class CI_Organisation : CI_Party, ICI_Organisation
    {
        public string Logo { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public CI_Organisation() : base()
        {
            Logo = string.Empty;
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

            if (!base.LoadDataIntoTemplateNode(ref node, xmlNamespaceManager))
            { 
                return false; 
            }

            var logoNode = node.SelectSingleNode("Logo", xmlNamespaceManager);
            if (logoNode != null && !String.IsNullOrEmpty(Logo))
            {
                logoNode.InnerText = Logo;
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public override void ReadXml(XmlReader reader)
        {
            if (reader.IsEmptyElement)
            {
                reader.Read();
                return;
            }

            reader.ReadStartElement(); //<cit:party>
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
                return;
            }

            reader.ReadStartElement(); //<cit:CI_Organisation>

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    reader.Read();
                    continue;
                }
                switch (reader.LocalName)
                {
                    case "logo":
                        Logo = reader.ReadElementContentAsString();
                        break;

                    case "name":
                        Name = GcoReader.ReadCharacterStringWrapper(reader) ?? string.Empty;
                        break;

                    // skipping ContactInfo and PartyIdentifier

                    default:
                        reader.Skip();
                        break;

                }
            }

            reader.ReadEndElement();
            reader.ReadEndElement();
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("CI_Organisation", writer);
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

            base.WriteXml(elementName, writer, false);
         
            if (!string.IsNullOrEmpty(Logo))
            {
                // TBD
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
            base.Parse(basePath, attributes);

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Logo = string.Empty;
        }
    }
}
