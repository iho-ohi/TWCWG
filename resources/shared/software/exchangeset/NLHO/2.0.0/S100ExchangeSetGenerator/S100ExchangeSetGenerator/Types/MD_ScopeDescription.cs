using S100ExchangeSetGenerator.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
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

            var attributesNode = node.SelectSingleNode("Attributes", xmlNamespaceManager);
            if (attributesNode != null && !String.IsNullOrEmpty(Attributes))
            {
                attributesNode.InnerText = Attributes;
            }

            var featuresNode = node.SelectSingleNode("Features", xmlNamespaceManager);
            if (featuresNode != null && !String.IsNullOrEmpty(Features))
            {
                featuresNode.InnerText = Features;
            }

            var featureInstancesNode = node.SelectSingleNode("FeatureInstances", xmlNamespaceManager);
            if (featureInstancesNode != null && !String.IsNullOrEmpty(FeatureInstances))
            {
                featureInstancesNode.InnerText = FeatureInstances;
            }

            var attributeInstancesNode = node.SelectSingleNode("AttributeInstances", xmlNamespaceManager);
            if (attributeInstancesNode != null && !String.IsNullOrEmpty(AttributeInstances))
            {
                attributeInstancesNode.InnerText = AttributeInstances;
            }

            var datasetNode = node.SelectSingleNode("Dataset", xmlNamespaceManager);
            if (datasetNode != null && !String.IsNullOrEmpty(Dataset))
            {
                datasetNode.InnerText = Dataset;
            }

            var otherNode = node.SelectSingleNode("Other", xmlNamespaceManager);
            if (otherNode != null && !String.IsNullOrEmpty(Other))
            {
                otherNode.InnerText = Other;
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            //public string Attributes { get; set; }
            writer.WriteStartElement(NamespacePrefix, "attributes", NamespaceUri);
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
            writer.WriteStartElement(NamespacePrefix, "features", NamespaceUri);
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
            writer.WriteStartElement(NamespacePrefix, "featureInstances", NamespaceUri);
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
            writer.WriteStartElement(NamespacePrefix, "attributeInstances", NamespaceUri);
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
            writer.WriteStartElement(NamespacePrefix, "dataset", NamespaceUri);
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
            writer.WriteStartElement(NamespacePrefix, "other", NamespaceUri);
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

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Attributes = string.Empty;
            Features = string.Empty;
            FeatureInstances = string.Empty;
            AttributeInstances = string.Empty;
            Dataset = string.Empty;
            Other = string.Empty;
        }
    }
}
