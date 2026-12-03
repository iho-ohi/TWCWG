using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class S100_DigitalSignatureReference : XmlAssist, IS100_DigitalSignature
    {
        public S100_SE_DigitalSignatureReferenceEnum Value { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public S100_DigitalSignatureReference()
        {
            Value = S100_SE_DigitalSignatureReferenceEnum.ECDSA_384_SHA2;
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
        ///     Writes to Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_DigitalSignature", writer);
        }

        /// <summary>
        ///     Writes to Xml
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

            writer.WriteString(Value.ToString().LastPart(".").Replace("_", "-"));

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
            //public string Value { get; set; }
            if (attributes.ContainsKey($"{basePath}/Value"))
            {
                string dsrValue = attributes[$"{basePath}/Value"];
                Value = Enum.Parse<S100_SE_DigitalSignatureReferenceEnum>(dsrValue.Replace("-", "_"));
            }

            IsInitialized = true;
        }
    }
}
