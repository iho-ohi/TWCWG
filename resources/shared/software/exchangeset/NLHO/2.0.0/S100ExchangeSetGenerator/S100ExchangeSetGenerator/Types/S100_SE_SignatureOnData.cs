using System.Xml;
using System.Xml.Schema;
using S100ExchangeSetGenerator.Interface;

namespace S100ExchangeSetGenerator.Types
{
    public class S100_SE_SignatureOnData : XmlAssist, IS100_SE_SignatureOnData
    {
        public string Id { get; set; }
        public string CertificateRef { get; set; }
        public string DataStatus { get; set; }
        public string Certificate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public S100_SE_SignatureOnData()
        {
            Id = string.Empty;
            CertificateRef = string.Empty;
            DataStatus = string.Empty;
            Certificate = string.Empty;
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

            var idNode = node.SelectSingleNode("Id", xmlNamespaceManager);
            if (idNode != null && !String.IsNullOrEmpty(Id))
            {
                idNode.InnerText = Id;
            }

            var certificateRefNode = node.SelectSingleNode("CertificateRef", xmlNamespaceManager);
            if (certificateRefNode != null && !String.IsNullOrEmpty(CertificateRef))
            {
                certificateRefNode.InnerText = CertificateRef;
            }

            var dataStatusNode = node.SelectSingleNode("DataStatus", xmlNamespaceManager);
            if (dataStatusNode != null && !String.IsNullOrEmpty(DataStatus))
            {
                dataStatusNode.InnerText = DataStatus;
            }

            var certificateNode = node.SelectSingleNode("Certificate", xmlNamespaceManager);
            if (certificateNode != null && !String.IsNullOrEmpty(Certificate))
            {
                certificateNode.InnerText = Certificate;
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

            reader.ReadStartElement();
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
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
                    case "S100_SE_SignatureOnData":
                    case "S100_SE_DigitalSignature":
                        Id = reader.GetAttribute("id") ?? string.Empty;
                        CertificateRef = reader.GetAttribute("certificateRef") ?? string.Empty;
                        Certificate = reader.ReadElementContentAsString();
                        break;

                    default:
                        reader.Skip();
                        break;

                }
            }

            //reader.ReadEndElement();
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_SE_SignatureOnData", writer);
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

            if (!String.IsNullOrEmpty(Certificate))
            {
                if (String.IsNullOrEmpty(Id))
                {
                    Id = $"sig_" + Guid.NewGuid().ToString();
                }

                writer.WriteAttributeString("id", Id);
                writer.WriteAttributeString("certificateRef", CertificateRef);
                if (!String.IsNullOrEmpty(DataStatus))
                {
                    writer.WriteAttributeString("dataStatus", DataStatus);
                }

                writer.WriteString(Certificate);
            }

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string Id { get; set; }
            if (attributes.ContainsKey($"{basePath}/Id"))
            {
                Id = attributes[$"{basePath}/Id"];
            }

            //public string CertificateRef { get; set; }
            if (attributes.ContainsKey($"{basePath}/CertificateRef"))
            {
                CertificateRef = attributes[$"{basePath}/CertificateRef"];
            }

            //public string DataStatus { get; set; }
            if (attributes.ContainsKey($"{basePath}/DataStatus"))
            {
                DataStatus = attributes[$"{basePath}/DataStatus"];
            }

            //public string Certificate { get; set; }
            if (attributes.ContainsKey($"{basePath}/Certificate"))
            {
                Certificate = attributes[$"{basePath}/Certificate"];
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Id = string.Empty;
            CertificateRef = string.Empty;
            DataStatus = string.Empty;
            Certificate = string.Empty;
        }
    }
}
