using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class S100_19115DatasetMetadata : XmlAssist, IS100_19115DatasetMetadata
    {
        /// <summary>
        ///     FileName
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        ///     FileURL
        /// </summary>
        public string FileUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public S100_19115DatasetMetadata()
        {
            FileName = string.Empty;
            FileUrl = string.Empty;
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
            WriteXml("S100_19115DatasetMetadata", writer);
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
            writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);

            writer.WriteStartElement("gcx", "FileName", @"http://standards.iso.org/iso/19115/-3/gcx/1.0");
            writer.WriteAttributeString("src", String.IsNullOrEmpty(FileUrl) ? FileName : FileUrl);
            writer.WriteString(FileName);
            writer.WriteEndElement();

            writer.WriteEndElement();
        }

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/S100_19115DatasetMetadata/FileName"))
            {
                FileName = attributes["/ExchangeCatalogue/DatasetDiscoveryMetadata/S100_19115DatasetMetadata/FileName"];
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/S100_19115DatasetMetadata/FileUrl"))
            {
                FileUrl = attributes["/ExchangeCatalogue/DatasetDiscoveryMetadata/S100_19115DatasetMetadata/FileUrl"];
            }

            IsInitialized= true;
        }
    }
}
