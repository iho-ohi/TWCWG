using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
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

            node.InnerText = Value.ToString();

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public override void ReadXml(XmlReader reader)
        {
            if (reader.LocalName == "digitalSignatureReference")
            {
                var referenceValueString = reader.ReadElementContentAsString();
                referenceValueString = referenceValueString.Replace("-", "_");
                if (!String.IsNullOrEmpty(referenceValueString))
                {
                    Value = Enum.Parse<S100_SE_DigitalSignatureReferenceEnum>(referenceValueString);
                }
            }

            //bool isEmpty = reader.IsEmptyElement;
            //reader.ReadStartElement();

            //if (isEmpty) return;

            //while (reader.NodeType != XmlNodeType.EndElement)
            //{
            //    if (reader.NodeType != XmlNodeType.Element)
            //    {
            //        reader.Read();
            //        continue;
            //    }

            //    switch (reader.LocalName)
            //    {
            //        case "digitalSignatureReference":
                        
            //            break;

            //        default:
            //            reader.Skip();
            //            break;

            //    }
            //}

            //reader.ReadEndElement();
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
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
                if (!String.IsNullOrEmpty(dsrValue))
                {
                    Value = Enum.Parse<S100_SE_DigitalSignatureReferenceEnum>(dsrValue.Replace("-", "_"));
                }
            }
            else if (attributes.ContainsKey($"{basePath}"))
            {
                string dsrValue = attributes[$"{basePath}"];
                if (!String.IsNullOrEmpty(dsrValue))
                {
                    Value = Enum.Parse<S100_SE_DigitalSignatureReferenceEnum>(dsrValue.Replace("-", "_"));
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Value = S100_SE_DigitalSignatureReferenceEnum.ECDSA_384_SHA2;
        }
    }
}
