using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_ReferenceSystem : XmlAssist, IMD_ReferenceSystem
    {
        public MD_Identifier? ReferenceSystemIdentifer { get; set; }
        public MD_ReferenceSystemTypeCodeEnum? ReferenceSystemType { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public MD_ReferenceSystem()
        {
            ReferenceSystemIdentifer = null;
            ReferenceSystemType = null;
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
            WriteXml("MD_ReferenceSystem", writer);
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

            if (ReferenceSystemIdentifer != null)
            {
                writer.WriteStartElement(NamespacePrefix, "referenceSystemIdentifer", NamespaceUrl);
                ReferenceSystemIdentifer.NamespaceUrl= NamespaceUrl;
                ReferenceSystemIdentifer.NamespacePrefix= NamespacePrefix;
                ReferenceSystemIdentifer.WriteXml(writer);
                writer.WriteEndElement();
            }

            if (ReferenceSystemType != null)
            {
                writer.WriteStartElement(NamespacePrefix, "referenceSystemIdentifer", NamespaceUrl);
                writer.WriteString(ReferenceSystemType.ToString()?.LastPart(".").ToCamelCase());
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
            //public MD_Identifier? ReferenceSystemIdentifer { get; set; }
            if (ReferenceSystemIdentifer == null || ReferenceSystemIdentifer.IsInitialized == false)
            {
                Dictionary<string, string>
                    geographicElementAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ReferenceSystemIdentifer/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (geographicElementAttributes.Count() > 0)
                {
                    ReferenceSystemIdentifer = new MD_Identifier();
                    ReferenceSystemIdentifer.Parse($"{basePath}/ReferenceSystemIdentifer", geographicElementAttributes);
                }
            }

            //public MD_ReferenceSystemTypeCodeEnum? ReferenceSystemType { get; set; }
            if (attributes.ContainsKey($"{basePath}/ReferenceSystemType"))
            {
                ReferenceSystemType = Enum.Parse<MD_ReferenceSystemTypeCodeEnum>(attributes[$"{basePath}/ReferenceSystemType"], true);
            }
        }
    }
}
