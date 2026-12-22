using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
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

        public override XmlSchema? GetSchema()
        {
            throw new NotImplementedException();
        }

        public override void ReadXml(XmlReader reader)
        {
            throw new NotImplementedException();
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            //public string Name { get; set; }
            writer.WriteStartElement(NamespacePrefix, "name", NamespaceUrl);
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
            writer.WriteStartElement(NamespacePrefix, "version", NamespaceUrl);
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
                writer.WriteStartElement(NamespacePrefix, "date", NamespaceUrl);
                writer.WriteString(Date.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();
            }

            // public string ProductIdentifier { get; set; }
            if (String.IsNullOrEmpty(ProductIdentifier) == false) 
            {
                writer.WriteStartElement(NamespacePrefix, "productIdentifier", NamespaceUrl);
                writer.WriteString(ProductIdentifier);
                writer.WriteEndElement();
            }

            //public int Number { get; set; }
            writer.WriteStartElement(NamespacePrefix, "number", NamespaceUrl);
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
                writer.WriteStartElement(NamespacePrefix, "compliancyCategory", NamespaceUrl);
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

            if (attributes.ContainsKey($"{basePath}/CompliancyCategory") && String.IsNullOrEmpty(attributes[$"{basePath}/CompliancyCategory"]) == false)
            {
                CompliancyCategory = Enum.Parse<S100_CompliancyCategoryEnum>(attributes[$"{basePath}/CompliancyCategory"], true);
            }

            IsInitialized = true;
        }
    }
}
