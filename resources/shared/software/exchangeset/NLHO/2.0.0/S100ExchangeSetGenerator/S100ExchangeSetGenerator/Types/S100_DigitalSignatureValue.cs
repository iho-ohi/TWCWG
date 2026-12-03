using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class S100_DigitalSignatureValue : XmlAssist, IS100_DigitalSignatureValue
    {
        public S100_SE_SignatureOnData? SignatureOnData { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public S100_DigitalSignatureValue()
        {
            SignatureOnData = null;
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

            var signatureOnDataNode = node.SelectSingleNode("SignatureOnData", xmlNamespaceManager);
            if (signatureOnDataNode != null && SignatureOnData != null)
            {
                SignatureOnData.LoadDataIntoTemplateNode(ref signatureOnDataNode, xmlNamespaceManager);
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
            if (reader.IsEmptyElement)
            {
                reader.Read();
                return;
            }

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    reader.Read();
                    continue;
                }

                switch (reader.LocalName)
                {
                    case "digitalSignatureValue":
                        SignatureOnData = new S100_SE_SignatureOnData
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        SignatureOnData.ReadXml(reader);
                        break;

                    default:
                        reader.Skip();
                        break;

                }
            }

            reader.ReadEndElement();
        }

        /// <summary>
        ///     Writes to Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_DigitalSignatureValue", writer);
        }

        /// <summary>
        ///     Writes to Xml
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

            if (SignatureOnData != null)
            {
                SignatureOnData.NamespacePrefix = "S100SE";
                SignatureOnData.NamespaceUri = "http://www.iho.int/s100/se/5.2";
                SignatureOnData.WriteXml(writer);
            }
            else
            {
                writer.WriteStartElement("S100SE", "S100_SE_SignatureOnData", "http://www.iho.int/s100/se/5.2");
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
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
            if (SignatureOnData == null || !SignatureOnData.IsInitialized)
            {
                Dictionary<string, string>
                    signatureOnDataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SignatureOnData/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (signatureOnDataAttributes.Count > 0)
                {
                    SignatureOnData = new S100_SE_SignatureOnData();
                    SignatureOnData.Parse($"{basePath}/SignatureOnData", signatureOnDataAttributes);
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            SignatureOnData = null;
        }
    }
}
