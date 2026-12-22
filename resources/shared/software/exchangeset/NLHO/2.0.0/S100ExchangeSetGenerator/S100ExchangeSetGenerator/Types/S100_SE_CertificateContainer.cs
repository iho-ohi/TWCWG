using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class S100_SE_CertificateContainer : XmlAssist, IS100_SE_CertificateContainer
    {
        /// <summary>
        ///     The identity of the Scheme Administrator is container in the "id" attribute of the schemeAdministrator element. The scheme Administrator certificate is NOT included in the catalogue metadata as it is independently verified by the implementing system
        /// </summary>
        public string SchemeAdministrator { get; set; }

        /// <summary>
        ///     Conforms to the X.509 encoding. Contains a digitally signed identifier of an entity
        /// </summary>
        public S100_SE_Certificate[] Certificates { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public S100_SE_CertificateContainer()
        {
            SchemeAdministrator = string.Empty;
            Certificates = [];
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
            WriteXml("S100_SE_CertificateContainer", writer);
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

            if (!String.IsNullOrEmpty(SchemeAdministrator))
            {
                writer.WriteStartElement("S100SE", "schemeAdministrator", "http://www.iho.int/s100/se/5.2");
                writer.WriteAttributeString("id", SchemeAdministrator);
                writer.WriteEndElement();
            }

            if (Certificates != null && Certificates.Length > 0)
            {
                foreach(S100_SE_Certificate certificate in Certificates)
                {
                    certificate.NamespacePrefix = "S100SE";
                    certificate.NamespaceUri = "http://www.iho.int/s100/se/5.2";
                    certificate.WriteXml("", writer, false);
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "certificate", NamespaceUri);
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
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            if (attributes.ContainsKey($"{basePath}/SchemeAdministrator"))
            {
                SchemeAdministrator = attributes[$"{basePath}/SchemeAdministrator"];
            }

            Dictionary<string, string>
                certificatesAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Certificates[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (certificatesAttributes != null && certificatesAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    certificatesAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Certificates[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (certificatesAttributes != null && certificatesAttributes.Count > 0)
                    {
                        var certificate = new S100_SE_Certificate();
                        certificate.Parse($"{basePath}/Certificates[{i}]", certificatesAttributes);

                        var localCertificates = Certificates.ToList();
                        localCertificates.Add(certificate);
                        Certificates = localCertificates.ToArray();
                    }

                    i++;
                }
                while (certificatesAttributes != null && certificatesAttributes.Count > 0);
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            SchemeAdministrator = string.Empty;
            Certificates = [];
        }
    }
}
