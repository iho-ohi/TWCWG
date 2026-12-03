using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_ApplicationSchemaInformation : XmlAssist, IMD_ApplicationSchemaInformation
    {
        public CI_Citation? Name { get; set; }
        public string SchemaLanguage { get; set; }
        public string ConstraintLanguage { get; set; }
        public string SchemaAscii { get; set; }
        public CI_OnlineResource? GraphicsFile { get; set; }
        public CI_OnlineResource? SoftwareDevelopmentFile { get; set; }
        public string SoftwareDevelopmentFileFormat { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_ApplicationSchemaInformation()
        {
            Name = null;
            SchemaLanguage = string.Empty;
            ConstraintLanguage = string.Empty;
            SchemaAscii = string.Empty;
            GraphicsFile = null;
            SoftwareDevelopmentFile = null;
            SoftwareDevelopmentFileFormat = string.Empty;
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

            var nameNode = node.SelectSingleNode("Name", xmlNamespaceManager);
            if (nameNode != null && Name != null)
            {
                Name.LoadDataIntoTemplateNode(ref nameNode, xmlNamespaceManager);
            }

            var schemaLanguageNode = node.SelectSingleNode("SchemaLanguage", xmlNamespaceManager);
            if (schemaLanguageNode != null && !String.IsNullOrEmpty(SchemaLanguage))
            {
                schemaLanguageNode.InnerText = SchemaLanguage;
            }

            var constraintLanguageNode = node.SelectSingleNode("ConstraintLanguage", xmlNamespaceManager);
            if (constraintLanguageNode != null && !String.IsNullOrEmpty(ConstraintLanguage))
            {
                constraintLanguageNode.InnerText = ConstraintLanguage;
            }

            var schemaAsciiNode = node.SelectSingleNode("SchemaAscii", xmlNamespaceManager);
            if (schemaAsciiNode != null && !String.IsNullOrEmpty(SchemaAscii))
            {
                schemaAsciiNode.InnerText = SchemaAscii;
            }

            var graphicsFileNode = node.SelectSingleNode("GraphicsFile", xmlNamespaceManager);
            if (graphicsFileNode != null && GraphicsFile != null)
            {
                GraphicsFile.LoadDataIntoTemplateNode(ref graphicsFileNode, xmlNamespaceManager);
            }

            var softwareDevelopmentFileNode = node.SelectSingleNode("SoftwareDevelopmentFile", xmlNamespaceManager);
            if (softwareDevelopmentFileNode != null && SoftwareDevelopmentFile != null)
            {
                SoftwareDevelopmentFile.LoadDataIntoTemplateNode(ref softwareDevelopmentFileNode, xmlNamespaceManager);
            }

            var softwareDevelopmentFileFormatNode = node.SelectSingleNode("SoftwareDevelopmentFileFormat", xmlNamespaceManager);
            if (softwareDevelopmentFileFormatNode != null && !String.IsNullOrEmpty(SoftwareDevelopmentFileFormat))
            {
                softwareDevelopmentFileFormatNode.InnerText = SoftwareDevelopmentFileFormat;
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
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("MD_ApplicationSchemaInformation", writer);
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

            //public CI_Citation? Name { get; set; }
            writer.WriteStartElement(NamespacePrefix, "name", NamespaceUri);
            if (Name != null)
            {
                Name.NamespaceUri = NamespaceUri;
                Name.NamespacePrefix = NamespacePrefix;
                Name.WriteXml(writer);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string SchemaLanguage { get; set; }
            writer.WriteStartElement(NamespacePrefix, "schemaLanguage", NamespaceUri);
            if (string.IsNullOrEmpty(SchemaLanguage))
            {
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(SchemaLanguage);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string ConstraintLanguage { get; set; }
            writer.WriteStartElement(NamespacePrefix, "constraintLanguage", NamespaceUri);
            if (string.IsNullOrEmpty(ConstraintLanguage))
            {
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(ConstraintLanguage);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string SchemaAscii { get; set; }
            if (string.IsNullOrEmpty(SchemaAscii))
            {
                writer.WriteStartElement(NamespacePrefix, "schemaAscii", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(SchemaAscii);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public CI_OnlineResource? GraphicsFile { get; set; }
            if (GraphicsFile != null)
            {
                writer.WriteStartElement(NamespacePrefix, "schemaAscii", NamespaceUri);

                GraphicsFile.NamespacePrefix = NamespacePrefix;
                GraphicsFile.NamespaceUri = NamespaceUri;
                GraphicsFile.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public CI_OnlineResource? SoftwareDevelopmentFile { get; set; }
            if (SoftwareDevelopmentFile != null)
            {
                writer.WriteStartElement(NamespacePrefix, "softwareDevelopmentFile", NamespaceUri);

                SoftwareDevelopmentFile.NamespacePrefix = NamespacePrefix;
                SoftwareDevelopmentFile.NamespaceUri = NamespaceUri;
                SoftwareDevelopmentFile.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public string SoftwareDevelopmentFileFormat { get; set; }
            if (string.IsNullOrEmpty(SoftwareDevelopmentFileFormat))
            {
                writer.WriteStartElement(NamespacePrefix, "softwareDevelopmentFileFormat", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(SoftwareDevelopmentFileFormat);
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
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public CI_Citation? Name { get; set; }
            if (Name == null || Name.IsInitialized == false)
            {
                Dictionary<string, string>
                    nameAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Name/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (nameAttributes.Count() > 0)
                {
                    Name = new CI_Citation();
                    Name.Parse($"{basePath}/Name", nameAttributes);
                }
            }

            //public string SchemaLanguage { get; set; }
            if (attributes.ContainsKey($"{basePath}/SchemaLanguage"))
            {
                SchemaLanguage = attributes[$"{basePath}/SchemaLanguage"];
            }

            //public string ConstraintLanguage { get; set; }
            if (attributes.ContainsKey($"{basePath}/ConstraintLanguage"))
            {
                ConstraintLanguage = attributes[$"{basePath}/ConstraintLanguage"];
            }

            //public string SchemaAscii { get; set; }
            if (attributes.ContainsKey($"{basePath}/SchemaAscii"))
            {
                SchemaAscii = attributes[$"{basePath}/SchemaAscii"];
            }

            //public CI_OnlineResource? GraphicsFile { get; set; }
            if (GraphicsFile == null || GraphicsFile.IsInitialized == false)
            {
                Dictionary<string, string>
                    graphicsFileAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/GraphicsFile/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (graphicsFileAttributes.Count() > 0)
                {
                    GraphicsFile = new CI_OnlineResource();
                    GraphicsFile.Parse($"{basePath}/GraphicsFile", graphicsFileAttributes);
                }
            }

            //public CI_OnlineResource? SoftwareDevelopmentFile { get; set; }
            if (SoftwareDevelopmentFile == null || SoftwareDevelopmentFile.IsInitialized == false)
            {
                Dictionary<string, string>
                    softwareDevelopmentFileAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SoftwareDevelopmentFile/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (softwareDevelopmentFileAttributes.Count() > 0)
                {
                    SoftwareDevelopmentFile = new CI_OnlineResource();
                    SoftwareDevelopmentFile.Parse($"{basePath}/SoftwareDevelopmentFile", softwareDevelopmentFileAttributes);
                }
            }

            //public string SoftwareDevelopmentFileFormat { get; set; }
            if (attributes.ContainsKey($"{basePath}/SoftwareDevelopmentFileFormat"))
            {
                SoftwareDevelopmentFileFormat = attributes[$"{basePath}/SoftwareDevelopmentFileFormat"];
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Name = null;
            SchemaLanguage = string.Empty;
            ConstraintLanguage = string.Empty;
            SchemaAscii = string.Empty;
            GraphicsFile = null;
            SoftwareDevelopmentFile = null;
            SoftwareDevelopmentFileFormat = string.Empty;
        }
    }
}