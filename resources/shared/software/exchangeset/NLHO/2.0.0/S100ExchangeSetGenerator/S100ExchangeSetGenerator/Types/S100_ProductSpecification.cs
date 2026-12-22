using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class S100_ProductSpecification : XmlAssist, IS100_ProductSpecification
    {
        /// <summary>
        ///     The name of the product specification used to create datasets
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///     The version number of the product specification
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        ///     Tghe version date of the product specification
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        ///     Machine readable unique identifier of a product type
        /// </summary>
        public string ProductIdentifier { get; set; }

        /// <summary>
        ///     The number (register index) used to lookup the product in the Product Specification Register of the IHO GI registry
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        ///     The level of compliance of the Product Specification to S-100
        /// </summary>
        public S100_CompliancyCategoryEnum? CompliancyCategory { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public S100_ProductSpecification()
        {
            Name = string.Empty;
            Version = string.Empty;
            Date = DateTime.MinValue;
            ProductIdentifier = string.Empty;
            Number = int.MinValue;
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
            if (nameNode != null && !String.IsNullOrEmpty(Name))
            {
                nameNode.InnerText = Name;
            }

            var versionNode = node.SelectSingleNode("Version", xmlNamespaceManager);
            if (versionNode != null && !String.IsNullOrEmpty(Version))
            {
                versionNode.InnerText = Version;
            }

            var dateNode = node.SelectSingleNode("Date", xmlNamespaceManager);
            if (dateNode != null && Date != DateTime.MinValue)
            {
                dateNode.InnerText = Date.ToString("yyyy-MM-dd");
            }

            var productIdentifierNode = node.SelectSingleNode("ProductIdentifier", xmlNamespaceManager);
            if (productIdentifierNode != null && !String.IsNullOrEmpty(ProductIdentifier))
            {
                productIdentifierNode.InnerText = ProductIdentifier;
            }

            var numberNode = node.SelectSingleNode("Number", xmlNamespaceManager);
            if (numberNode != null && Number != int.MinValue)
            {
                numberNode.InnerText = Number.ToString();
            }

            var compliancyCategoryNode = node.SelectSingleNode("CompliancyCategory", xmlNamespaceManager);
            if (compliancyCategoryNode != null && !String.IsNullOrEmpty(CompliancyCategory.ToString()))
            {
                compliancyCategoryNode.InnerText = CompliancyCategory.ToString();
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
            if (reader.IsEmptyElement)
            {
                reader.Read();
                return;
            }

            reader.ReadStartElement();
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
                return;
            }

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    reader.Read();
                    continue;
                }

                switch (reader.LocalName)
                {
                    case "name":
                        Name = reader.ReadElementContentAsString();
                        break;

                    case "version":
                        Version = reader.ReadElementContentAsString();
                        break;

                    case "date":
                        var dateString = reader.ReadElementContentAsString();
                        Date = DateTime.ParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        break;

                    case "productIdentifier":
                        ProductIdentifier = reader.ReadElementContentAsString();
                        break;

                    case "number":
                        var numberString = reader.ReadElementContentAsString();    
                        Number = int.Parse(numberString);
                        break;

                    case "compliancyCategory":
                        var compliancyString = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(compliancyString))
                        {
                            CompliancyCategory = Enum.Parse<S100_CompliancyCategoryEnum>(compliancyString);
                        }
                        break;

                    default:
                        reader.Skip();
                        break;

                }
            }

            reader.ReadEndElement();
        }

        /// <summary>
        ///     Writes XML
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_ProductSpecification", writer);
        }

        /// <summary>
        ///     Writes XML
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

            //public string Name { get; set; }
            writer.WriteStartElement(NamespacePrefix, "name", NamespaceUri);
            if (String.IsNullOrEmpty(Name) == false)
            {
                writer.WriteString(Name);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string Version { get; set; }
            writer.WriteStartElement(NamespacePrefix, "version", NamespaceUri);
            if (String.IsNullOrEmpty(Version) == false)
            {
                writer.WriteString(Version);
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public DateTime Date { get; set; }
            if (Date != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "date", NamespaceUri);
                writer.WriteString(Date.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();
            }

            // public string ProductIdentifier { get; set; }
            if (String.IsNullOrEmpty(ProductIdentifier) == false) 
            {
                writer.WriteStartElement(NamespacePrefix, "productIdentifier", NamespaceUri);
                writer.WriteString(ProductIdentifier);
                writer.WriteEndElement();
            }

            //public int Number { get; set; }
            writer.WriteStartElement(NamespacePrefix, "number", NamespaceUri);
            if (Number != int.MinValue)
            {
                writer.WriteString(Number.ToString());
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public S100_CompliancyCategoryEnum? CompliancyCategory { get; set; }
            if (CompliancyCategory != null)
            {
                writer.WriteStartElement(NamespacePrefix, "compliancyCategory", NamespaceUri);
                writer.WriteString(CompliancyCategory.ToString()?.LastPart(".").ToCamelCase());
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
            if (attributes.ContainsKey($"{basePath}/Name"))
            {
                Name = attributes[$"{basePath}/Name"];
            }

            if (attributes.ContainsKey($"{basePath}/Version"))
            {
                Version = attributes[$"{basePath}/Version"];
            }

            if (attributes.ContainsKey($"{basePath}/Date"))
            {
                if (DateTime.TryParse(attributes[$"{basePath}/Date"], out DateTime date))
                {
                    Date = date;
                }
            }

            if (attributes.ContainsKey($"{basePath}/ProductIdentifier"))
            {
                ProductIdentifier = attributes[$"{basePath}/ProductIdentifier"];
            }

            if (attributes.ContainsKey($"{basePath}/Number"))
            {
                if (int.TryParse(attributes[$"{basePath}/Number"], out int number))
                {
                    Number = number;
                }
            }

            if (attributes.ContainsKey($"{basePath}/CompliancyCategory") && !String.IsNullOrEmpty(attributes[$"{basePath}/CompliancyCategory"]))
            {
                CompliancyCategory = Enum.Parse<S100_CompliancyCategoryEnum>(attributes[$"{basePath}/CompliancyCategory"], true);
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Name = string.Empty;
            Version = string.Empty;
            Date = DateTime.MinValue;
            ProductIdentifier = string.Empty;
            Number = int.MinValue;
        }
    }
}
