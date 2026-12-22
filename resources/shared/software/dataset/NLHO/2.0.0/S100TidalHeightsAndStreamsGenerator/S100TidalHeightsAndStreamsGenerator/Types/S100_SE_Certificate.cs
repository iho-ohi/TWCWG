using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class S100_SE_Certificate : XmlAssist, IS100_SE_Certificate
    {
        public string Id { get; set; }
        public string Issuer { get; set; }
        public string Certificate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public S100_SE_Certificate()
        {
            Id = string.Empty;
            Issuer = string.Empty;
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
            WriteXml("S100_SE_Certificate", writer);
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

            if (!String.IsNullOrEmpty(Certificate))
            {
                writer.WriteStartElement(NamespacePrefix, "certificate", NamespaceUrl);
                writer.WriteAttributeString("id", Id);
                writer.WriteAttributeString("issuer", Issuer);
                writer.WriteString(Certificate);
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
            //public string Id { get; set; }
            if (attributes.ContainsKey($"{basePath}/Id"))
            {
                Id = attributes[$"{basePath}/Id"];
            }

            //public string Issuer { get; set; }
            if (attributes.ContainsKey($"{basePath}/Issuer"))
            {
                Issuer = attributes[$"{basePath}/Issuer"];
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
