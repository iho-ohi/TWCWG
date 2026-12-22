using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class CI_Telephone : XmlAssist, ICI_Telephone
    {
        public string Number { get; set; }
        public CI_TelephoneTypeEnum? NumberType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CI_Telephone()
        {
            Number = string.Empty;
            NumberType = null;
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

            var numberNode = node.SelectSingleNode("Number", xmlNamespaceManager);
            if (numberNode != null && !String.IsNullOrEmpty(Number))
            {
                numberNode.InnerText = Number;
            }

            var numberTypeNode = node.SelectSingleNode("NumberType", xmlNamespaceManager);
            if (numberTypeNode != null && NumberType != null)
            {
                numberTypeNode.InnerText = NumberType.ToString() ?? "";
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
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

                if (reader.NamespaceURI != "http://standards.iso.org/iso/19115/-3/cit/2.0")
                {
                    reader.Skip();
                    continue;
                }

                switch (reader.LocalName)
                {
                    case "number":
                        Number = GcoReader.ReadCharacterStringWrapper(reader) ?? string.Empty;
                        break;

                    case "numberType":
                        ReadNumberType(reader);
                        break;

                    default:
                        reader.Skip();
                        break;

                }
            }

            reader.ReadEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        private void ReadNumberType(XmlReader reader)
        {
            reader.ReadStartElement("numberType", "http://standards.iso.org/iso/19115/-3/cit/2.0");

            if (reader.NodeType == XmlNodeType.Element 
                && reader.LocalName == "CI_TelephoneTypeCode"
                && reader.NamespaceURI == "http://standards.iso.org/iso/19115/-3/cit/2.0")
            {
                var numberType = reader.ReadElementContentAsString();
                if (!String.IsNullOrEmpty(numberType))
                {
                    NumberType = Enum.Parse<CI_TelephoneTypeEnum>(numberType);
                }
            }
            else
            {
                reader.Skip();
            }

            reader.ReadEndElement();
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("CI_Telephone", writer);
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

            //public string Number { get; set; }
            if (Number != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "number", NamespaceUri);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Number);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public CI_TelephoneTypeEnum? NumberType { get; set; }
            if (NumberType != null)
            {
                writer.WriteStartElement(NamespacePrefix, "numberType", NamespaceUri);

                writer.WriteStartElement("cit", "CI_TelephoneTypeCode", "http://standards.iso.org/iso/19115/-3/cit/2.0");
                writer.WriteAttributeString("codeList", @"https://schemas.isotc211.org/19115/-3/cit/1.0#CI_TelephoneTypeCode");
                writer.WriteAttributeString("codeListValue", NumberType.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteString(NumberType.ToString()?.LastPart(".").ToCamelCase());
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
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string Number { get; set; }
            if (attributes.ContainsKey($"{basePath}/Number"))
            {
                Number = attributes[$"{basePath}/Number"];
            }

            //CI_TelephoneTypeEnum? NumberType { get; set; }
            if (attributes.ContainsKey($"{basePath}/NumberType") && !String.IsNullOrEmpty(attributes[$"{basePath}/NumberType"]))
            {
                NumberType = Enum.Parse<CI_TelephoneTypeEnum>(attributes[$"{basePath}/NumberType"], true);
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Number = string.Empty;
            NumberType = null;
        }
    }
}
