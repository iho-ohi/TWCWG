using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            //public string Number { get; set; }
            if (Number != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "number", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Number);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            //public CI_TelephoneTypeEnum? NumberType { get; set; }
            if (NumberType != null)
            {
                writer.WriteStartElement(NamespacePrefix, "numberType", NamespaceUrl);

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
            if (attributes.ContainsKey($"{basePath}/NumberType"))
            {
                NumberType = Enum.Parse<CI_TelephoneTypeEnum>(attributes[$"{basePath}/NumberType"], true);
            }

            IsInitialized = true;
        }
    }
}
