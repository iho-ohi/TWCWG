using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class CI_Individual : CI_Party, ICI_Individual
    {
        public string PositionName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CI_Individual() : base()
        {
            Name = string.Empty;
            PositionName = string.Empty;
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
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("CI_Individual", writer);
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

            base.WriteXml(elementName, writer, false);

            if (string.IsNullOrEmpty(PositionName) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "positionName", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(PositionName);
                writer.WriteEndElement();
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
            base.Parse(basePath, attributes);

            if (attributes.ContainsKey($"{basePath}/PositionName"))
            {
                PositionName = attributes[$"{basePath}/PositionName"];
            }

            IsInitialized = true;
        }

    }
}
