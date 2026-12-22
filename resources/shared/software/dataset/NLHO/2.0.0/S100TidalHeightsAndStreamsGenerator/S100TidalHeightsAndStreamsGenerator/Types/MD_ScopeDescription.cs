using S100TidalHeightsAndStreamsGenerator.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_ScopeDescription : XmlAssist, IMD_ScopeDescription
    {
        public string Attributes { get; set; }
        public string Features { get; set; }
        public string FeatureInstances { get; set; }
        public string AttributeInstances { get; set; }  
        public string Dataset { get; set; }
        public string Other { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_ScopeDescription()
        {
            Attributes = string.Empty;
            Features = string.Empty;
            FeatureInstances = string.Empty;
            AttributeInstances = string.Empty;
            Dataset = string.Empty;
            Other = string.Empty;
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
            WriteXml("MD_ScopeDescription", writer);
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

            //public string Attributes { get; set; }
            writer.WriteStartElement(NamespacePrefix, "attributes", NamespaceUrl);
            if (String.IsNullOrEmpty(Attributes) == false)
            {
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Attributes);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string Features { get; set; }
            writer.WriteStartElement(NamespacePrefix, "features", NamespaceUrl);
            if (String.IsNullOrEmpty(Features) == false)
            {
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Features);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string FeatureInstances { get; set; }
            writer.WriteStartElement(NamespacePrefix, "featureInstances", NamespaceUrl);
            if (String.IsNullOrEmpty(FeatureInstances) == false)
            {
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(FeatureInstances);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string AttributeInstances { get; set; }
            writer.WriteStartElement(NamespacePrefix, "attributeInstances", NamespaceUrl);
            if (String.IsNullOrEmpty(AttributeInstances) == false)
            {
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(AttributeInstances);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string Dataset { get; set; }
            writer.WriteStartElement(NamespacePrefix, "dataset", NamespaceUrl);
            if (String.IsNullOrEmpty(Dataset) == false)
            {
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Dataset);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string Other { get; set; }
            writer.WriteStartElement(NamespacePrefix, "other", NamespaceUrl);
            if (String.IsNullOrEmpty(Other) == false)
            {
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Other);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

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
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string Attributes { get; set; }
            if (attributes.ContainsKey($"{basePath}/Attributes"))
            {
                Attributes = attributes[$"{basePath}/Attributes"];
            }

            //public string Features { get; set; }
            if (attributes.ContainsKey($"{basePath}/Features"))
            {
                Features = attributes[$"{basePath}/Features"];
            }

            //public string FeatureInstances { get; set; }
            if (attributes.ContainsKey($"{basePath}/FeatureInstances"))
            {
                FeatureInstances = attributes[$"{basePath}/FeatureInstances"];
            }

            //public string AttributeInstances { get; set; }
            if (attributes.ContainsKey($"{basePath}/AttributeInstances"))
            {
                AttributeInstances = attributes[$"{basePath}/AttributeInstances"];
            }

            //public string Dataset { get; set; }
            if (attributes.ContainsKey($"{basePath}/Dataset"))
            {
                Dataset = attributes[$"{basePath}/Dataset"];
            }

            //public string Other { get; set; }
            if (attributes.ContainsKey($"{basePath}/Other"))
            {
                Other = attributes[$"{basePath}/Other"];
            }

            IsInitialized = true;
        }
    }
}
