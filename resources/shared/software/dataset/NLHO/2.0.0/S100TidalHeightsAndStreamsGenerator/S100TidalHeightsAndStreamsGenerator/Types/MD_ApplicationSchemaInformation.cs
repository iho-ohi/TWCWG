using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            //public CI_Citation? Name { get; set; }
            writer.WriteStartElement(NamespacePrefix, "name", NamespaceUrl);
            if (Name != null)
            {
                Name.NamespaceUrl = NamespaceUrl;
                Name.NamespacePrefix = NamespacePrefix;
                Name.WriteXml(writer);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string SchemaLanguage { get; set; }
            writer.WriteStartElement(NamespacePrefix, "schemaLanguage", NamespaceUrl);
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
            writer.WriteStartElement(NamespacePrefix, "constraintLanguage", NamespaceUrl);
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
                writer.WriteStartElement(NamespacePrefix, "schemaAscii", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(SchemaAscii);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public CI_OnlineResource? GraphicsFile { get; set; }
            if (GraphicsFile != null)
            {
                writer.WriteStartElement(NamespacePrefix, "schemaAscii", NamespaceUrl);

                GraphicsFile.NamespacePrefix = NamespacePrefix;
                GraphicsFile.NamespaceUrl = NamespaceUrl;
                GraphicsFile.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public CI_OnlineResource? SoftwareDevelopmentFile { get; set; }
            if (SoftwareDevelopmentFile != null)
            {
                writer.WriteStartElement(NamespacePrefix, "softwareDevelopmentFile", NamespaceUrl);

                SoftwareDevelopmentFile.NamespacePrefix = NamespacePrefix;
                SoftwareDevelopmentFile.NamespaceUrl = NamespaceUrl;
                SoftwareDevelopmentFile.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public string SoftwareDevelopmentFileFormat { get; set; }
            if (string.IsNullOrEmpty(SoftwareDevelopmentFileFormat))
            {
                writer.WriteStartElement(NamespacePrefix, "softwareDevelopmentFileFormat", NamespaceUrl);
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
    }
}