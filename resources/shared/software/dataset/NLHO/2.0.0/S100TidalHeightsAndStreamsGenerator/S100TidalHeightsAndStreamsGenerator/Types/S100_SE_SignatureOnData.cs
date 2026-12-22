using System.Xml;
using System.Xml.Schema;
using S100TidalHeightsAndStreamsGenerator.Interface;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            if (String.IsNullOrEmpty(Certificate) == false)
            {
                if (String.IsNullOrEmpty(Id))
                {
                    Id = $"sig_" + Guid.NewGuid().ToString();
                }

                writer.WriteAttributeString("id", Id);
                writer.WriteAttributeString("certificateRef", CertificateRef);
                if (String.IsNullOrEmpty(DataStatus) == false)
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
    }
}
