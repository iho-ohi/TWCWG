using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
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
                GeographicIdentifier.NamespaceUrl = NamespaceUrl;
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
    }
}
