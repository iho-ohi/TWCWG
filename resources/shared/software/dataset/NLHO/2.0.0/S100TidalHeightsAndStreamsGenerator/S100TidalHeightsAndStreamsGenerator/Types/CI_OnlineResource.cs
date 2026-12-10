using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class CI_OnlineResource : XmlAssist, ICI_OnlineResource
    {
        public string Linkage { get; set; }
        public string Protocol { get; set; }
        public string ApplicationProfile { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public CI_OnlineFunctionCodeEnum? Function { get; set; }
        public string ProtocolRequest { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public CI_OnlineResource()
        {
            Linkage = string.Empty;
            Protocol = string.Empty;
            ApplicationProfile = string.Empty;
            Name = string.Empty;
            Description = string.Empty;
            Function = null;
            ProtocolRequest = string.Empty;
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
            WriteXml("CI_OnlineResource", writer);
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

            //public string Linkage { get; set; }
            if (Linkage != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "linkage", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Linkage);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string Protocol { get; set; }
            if (Protocol != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "protocol", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Protocol);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string ApplicationProfile { get; set; }
            if (ApplicationProfile != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "applicationProfile", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(ApplicationProfile);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string Name { get; set; }
            if (Name != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "name", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Name);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string Description { get; set; }
            if (Description != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "description", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Description);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public CI_OnlineFunctionCodeEnum? Function { get; set; }
            if (Function != null)
            {
                writer.WriteStartElement(NamespacePrefix, "function", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Function.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string ProtocolRequest { get; set; }
            if (ProtocolRequest != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "protocolRequest", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(ProtocolRequest);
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
            //public string Linkage { get; set; }
            if (attributes.ContainsKey($"{basePath}/Linkage"))
            {
                Linkage = attributes[$"{basePath}/Linkage"];
            }

            //public string Protocol { get; set; }
            if (attributes.ContainsKey($"{basePath}/Protocol"))
            {
                Protocol = attributes[$"{basePath}/Protocol"];
            }

            //public string ApplicationProfile { get; set; }
            if (attributes.ContainsKey($"{basePath}/ApplicationProfile"))
            {
                ApplicationProfile = attributes[$"{basePath}/ApplicationProfile"];
            }

            //public string Name { get; set; }
            if (attributes.ContainsKey($"{basePath}/Name"))
            {
                Name = attributes[$"{basePath}/Name"];
            }

            //public string Description { get; set; }
            if (attributes.ContainsKey($"{basePath}/Description"))
            {
                Description = attributes[$"{basePath}/Description"];
            }

            //public CI_OnlineFunctionCodeEnum? Function { get; set; }
            if (attributes.ContainsKey($"{basePath}/Function"))
            {
                Function = Enum.Parse<CI_OnlineFunctionCodeEnum>(attributes[$"{basePath}/Function"], true);
            }

            //public string ProtocolRequest { get; set; }
            if (attributes.ContainsKey($"{basePath}/ProtocolRequest"))
            {
                ProtocolRequest = attributes[$"{basePath}/ProtocolRequest"];
            }
        }
    }
}