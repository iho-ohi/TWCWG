using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_ReferenceSystem : XmlAssist, IMD_ReferenceSystem
    {
        public MD_Identifier? ReferenceSystemIdentifier { get; set; }
        public MD_ReferenceSystemTypeCodeEnum? ReferenceSystemType { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public MD_ReferenceSystem()
        {
            ReferenceSystemIdentifier = null;
            ReferenceSystemType = null;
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

            var referenceSystemIdentifierNode = node.SelectSingleNode("ReferenceSystemIdentifier", xmlNamespaceManager);
            if (referenceSystemIdentifierNode != null && ReferenceSystemIdentifier != null)
            {
                ReferenceSystemIdentifier.LoadDataIntoTemplateNode(ref referenceSystemIdentifierNode, xmlNamespaceManager);
            }

            var referenceSystemTypeNode = node.SelectSingleNode("ReferenceSystemType", xmlNamespaceManager);
            if (referenceSystemTypeNode != null && ReferenceSystemType != null)
            {
                referenceSystemTypeNode.InnerText = ReferenceSystemType.ToString() ?? "";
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
            WriteXml("MD_ReferenceSystem", writer);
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

            if (ReferenceSystemIdentifier != null)
            {
                writer.WriteStartElement(NamespacePrefix, "referenceSystemIdentifer", NamespaceUri);
                ReferenceSystemIdentifier.NamespaceUri= NamespaceUri;
                ReferenceSystemIdentifier.NamespacePrefix= NamespacePrefix;
                ReferenceSystemIdentifier.WriteXml(writer);
                writer.WriteEndElement();
            }

            if (ReferenceSystemType != null)
            {
                writer.WriteStartElement(NamespacePrefix, "referenceSystemIdentifer", NamespaceUri);
                writer.WriteString(ReferenceSystemType.ToString()?.LastPart(".").ToCamelCase());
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
            //public MD_Identifier? ReferenceSystemIdentifer { get; set; }
            if (ReferenceSystemIdentifier == null || ReferenceSystemIdentifier.IsInitialized == false)
            {
                Dictionary<string, string>
                    geographicElementAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ReferenceSystemIdentifer/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (geographicElementAttributes.Count() > 0)
                {
                    ReferenceSystemIdentifier = new MD_Identifier();
                    ReferenceSystemIdentifier.Parse($"{basePath}/ReferenceSystemIdentifer", geographicElementAttributes);
                }
            }

            //public MD_ReferenceSystemTypeCodeEnum? ReferenceSystemType { get; set; }
            if (attributes.ContainsKey($"{basePath}/ReferenceSystemType") && !String.IsNullOrEmpty(attributes[$"{basePath}/ReferenceSystemType"]))
            {
                ReferenceSystemType = Enum.Parse<MD_ReferenceSystemTypeCodeEnum>(attributes[$"{basePath}/ReferenceSystemType"], true);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            ReferenceSystemIdentifier = null;
            ReferenceSystemType = null;
        }
    }
}
