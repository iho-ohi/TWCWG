using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class S100_DigitalSignatureValue : XmlAssist, IS100_DigitalSignatureValue
    {
        public S100_SE_SignatureOnData? SignatureOnData { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public S100_DigitalSignatureValue()
        {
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
            WriteXml("S100_DigitalSignatureValue", writer);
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

            if (SignatureOnData != null)
            {
                SignatureOnData.NamespacePrefix = "S100SE";
                SignatureOnData.NamespaceUrl = "http://www.iho.int/s100/se/5.2";
                SignatureOnData.WriteXml(writer);
            }
            else
            {
                writer.WriteStartElement("S100SE", "S100_SE_SignatureOnData", "http://www.iho.int/s100/se/5.2");
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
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
            //public S100_SE_SignatureOnData? SignatureOnData { get; set; }
            if (SignatureOnData == null || SignatureOnData.IsInitialized == false)
            {
                Dictionary<string, string>
                    signatureOnDataAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/SignatureOnData/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (signatureOnDataAttributes.Count() > 0)
                {
                    SignatureOnData = new S100_SE_SignatureOnData();
                    SignatureOnData.Parse($"{basePath}/SignatureOnData", signatureOnDataAttributes);
                }
            }

            IsInitialized = true;
        }
    }
}
