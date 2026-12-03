using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class EX_GeographicDescription : EX_GeographicExtent, IEX_GeographicDescription
    {
        /// <summary>
        ///     GeographicIdentifier
        /// </summary>
        public MD_Identifier? GeographicIdentifier { get; set; }

        public EX_GeographicDescription()
        {
            GeographicIdentifier = null;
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
            WriteXml("EX_GeographicDescription", writer);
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

            if (ExtentTypeCode != null)
            {
                writer.WriteStartElement("gex", "extentTypeCode", "http://standards.iso.org/iso/19115/-3/gex/1.0");
                writer.WriteString(ExtentTypeCode == true ? "true" : "false");
                writer.WriteEndElement();
            }

            if (GeographicIdentifier != null)
            {
                GeographicIdentifier.NamespacePrefix = NamespacePrefix;
                GeographicIdentifier.NamespaceUri = NamespaceUri;
                GeographicIdentifier.WriteXml(writer);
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
        /// <param name="attributes"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            // public MD_Identifier? GeographicIdentifier { get; set; }
            if (GeographicIdentifier == null || GeographicIdentifier.IsInitialized == false)
            {
                Dictionary<string, string>
                    geographicIdentifierAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/GeographicIdentifier/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (geographicIdentifierAttributes.Count() > 0)
                {
                    GeographicIdentifier = new MD_Identifier();
                    GeographicIdentifier.Parse($"{basePath}/GeographicIdentifier", geographicIdentifierAttributes);
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            GeographicIdentifier = null;
        }
    }
}
