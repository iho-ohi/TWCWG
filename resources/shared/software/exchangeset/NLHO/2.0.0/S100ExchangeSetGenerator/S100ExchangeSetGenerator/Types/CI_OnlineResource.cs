using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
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

            var linkageNode = node.SelectSingleNode("Linkage", xmlNamespaceManager);
            if (linkageNode != null && !String.IsNullOrEmpty(Linkage))
            {
                linkageNode.InnerText = Linkage;
            }

            var protocolNode = node.SelectSingleNode("Protocol", xmlNamespaceManager);
            if (protocolNode != null && !String.IsNullOrEmpty(Protocol))
            {
                protocolNode.InnerText = Protocol;
            }

            var applicationProfileNode = node.SelectSingleNode("ApplicationProfile", xmlNamespaceManager);
            if (applicationProfileNode != null && !String.IsNullOrEmpty(ApplicationProfile))
            {
                applicationProfileNode.InnerText = ApplicationProfile;
            }

            var nameNode = node.SelectSingleNode("Name", xmlNamespaceManager);
            if (nameNode != null && !String.IsNullOrEmpty(Name))
            {
                nameNode.InnerText = Name;
            }

            var descriptionNode = node.SelectSingleNode("Description", xmlNamespaceManager);
            if (descriptionNode != null && !String.IsNullOrEmpty(Description))
            {
                descriptionNode.InnerText = Description;
            }

            var functionNode = node.SelectSingleNode("Function", xmlNamespaceManager);
            if (functionNode != null && Function != null) 
            {
                functionNode.InnerText = Function.ToString() ?? "";
            }

            var protocolRequestNode = node.SelectSingleNode("ProtocolRequest", xmlNamespaceManager);
            if (protocolRequestNode != null && !String.IsNullOrEmpty(ProtocolRequest))
            {
                protocolRequestNode.InnerText = ProtocolRequest;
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            //public string Linkage { get; set; }
            if (Linkage != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "linkage", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Linkage);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string Protocol { get; set; }
            if (Protocol != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "protocol", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Protocol);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string ApplicationProfile { get; set; }
            if (ApplicationProfile != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "applicationProfile", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(ApplicationProfile);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string Name { get; set; }
            if (Name != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "name", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Name);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string Description { get; set; }
            if (Description != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "description", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Description);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public CI_OnlineFunctionCodeEnum? Function { get; set; }
            if (Function != null)
            {
                writer.WriteStartElement(NamespacePrefix, "function", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Function.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public string ProtocolRequest { get; set; }
            if (ProtocolRequest != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "protocolRequest", NamespaceUri);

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
            if (attributes.ContainsKey($"{basePath}/Function") && !String.IsNullOrEmpty(attributes[$"{basePath}/Function"]))
            {
                Function = Enum.Parse<CI_OnlineFunctionCodeEnum>(attributes[$"{basePath}/Function"], true);
            }

            //public string ProtocolRequest { get; set; }
            if (attributes.ContainsKey($"{basePath}/ProtocolRequest"))
            {
                ProtocolRequest = attributes[$"{basePath}/ProtocolRequest"];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Linkage = string.Empty;
            Protocol = string.Empty;
            ApplicationProfile = string.Empty;
            Name = string.Empty;
            Description = string.Empty;
            Function = null;
            ProtocolRequest = string.Empty;
        }
    }
}