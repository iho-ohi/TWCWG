using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class EX_Extent : XmlAssist, IEX_Extent
    {
        public string Description { get; set; }
        public EX_GeographicExtent? GeographicExtent { get; set; }
        public EX_TemporalExtent? TemporalExtent { get; set; }
        public EX_VerticalExtent? VerticalExtent { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public EX_Extent()
        {
            Description = string.Empty;
            GeographicExtent = null;
            TemporalExtent = null;
            VerticalExtent = null;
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

            var descriptionNode = node.SelectSingleNode("Description", xmlNamespaceManager);
            if (descriptionNode != null && !String.IsNullOrEmpty(Description))
            {
                descriptionNode.InnerText = Description;
            }

            //var geographicExtentNode = node.SelectSingleNode("GeographicExtent", xmlNamespaceManager);
            //if (geographicExtentNode != null && GeographicExtent != null)
            //{
            //    GeographicExtent.LoadDataIntoTemplateNode(ref geographicExtentNode, xmlNamespaceManager);
            //}

            var temporalExtentNode = node.SelectSingleNode("TemporalExtent", xmlNamespaceManager);
            if (temporalExtentNode != null && TemporalExtent != null)
            {
                TemporalExtent.LoadDataIntoTemplateNode(ref temporalExtentNode, xmlNamespaceManager);
            }

            var verticalExtentNode = node.SelectSingleNode("VerticalExtent", xmlNamespaceManager);
            if (verticalExtentNode != null && VerticalExtent != null)
            {
                VerticalExtent.LoadDataIntoTemplateNode(ref verticalExtentNode, xmlNamespaceManager);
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
            WriteXml("EX_Extent", writer);
        }

        /// <summary>
        ///     Writes Xml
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

            if (string.IsNullOrEmpty(Description) == false)
            {
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Description);
                writer.WriteEndElement();
            }

            if (GeographicExtent != null)
            {
                writer.WriteStartElement(NamespacePrefix, "geographicElement", NamespaceUri);

                GeographicExtent.NamespacePrefix = NamespacePrefix;
                GeographicExtent.NamespaceUri = NamespaceUri;
                GeographicExtent.WriteXml(writer);

                writer.WriteEndElement();
            }

            if (TemporalExtent != null)
            {
                writer.WriteStartElement(NamespacePrefix, "temporalElement", NamespaceUri);

                TemporalExtent.NamespacePrefix = NamespacePrefix;
                TemporalExtent.NamespaceUri = NamespaceUri;
                TemporalExtent.WriteXml(writer);

                writer.WriteEndElement();
            }

            if (VerticalExtent != null)
            {
                writer.WriteStartElement(NamespacePrefix, "verticalExtent", NamespaceUri);

                VerticalExtent.NamespacePrefix = NamespacePrefix;
                VerticalExtent.NamespaceUri = NamespaceUri;
                VerticalExtent.WriteXml(writer);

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
            //public string Description { get; set; }
            if (attributes.ContainsKey($"{basePath}/Description"))
            {
                Description = attributes[$"{basePath}/Description"].ToString();
            }

            //public EX_GeographicExtent GeographicElement { get; set; }
            if (GeographicExtent == null || GeographicExtent.IsInitialized == false)
            {
                Dictionary<string, string>
                    geographicBoundingBox = attributes.Where(itm => itm.Key.Contains($"{basePath}/EX_GeographicBoundingBox/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (geographicBoundingBox.Count() > 0)
                {
                    if (GeographicExtent == null)
                    {
                        GeographicExtent = new EX_GeographicBoundingBox(); 
                    }

                    GeographicExtent.Parse($"{basePath}/EX_GeographicBoundingBox", geographicBoundingBox);
                }

                Dictionary<string, string>
                    boundingPolygonAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/EX_BoundingPolygon/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (boundingPolygonAttributes.Count() > 0)
                {
                    if (GeographicExtent == null)
                    {
                        GeographicExtent = new EX_BoundingPolygon();
                    }

                    GeographicExtent.Parse($"{basePath}/EX_BoundingPolygon", boundingPolygonAttributes);
                }

                Dictionary<string, string>
                   geographicDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/EX_GeographicDescription/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (geographicDescriptionAttributes.Count() > 0)
                {
                    if (GeographicExtent == null)
                    {
                        GeographicExtent = new EX_GeographicDescription();
                    }

                    GeographicExtent.Parse($"{basePath}/EX_GeographicDescription", geographicDescriptionAttributes);
                }
            }

            //public EX_TemporalExtent TemporalElement { get; set; }
            if (TemporalExtent == null || TemporalExtent.IsInitialized == false)
            {
                Dictionary<string, string>
                    temporalElementAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/TemporalElement/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (temporalElementAttributes.Count() > 0)
                {
                    TemporalExtent = new EX_TemporalExtent();
                    TemporalExtent.Parse($"{basePath}/TemporalElement", temporalElementAttributes);
                }
            }

            //public EX_VerticalExtent? VerticalElement { get; set; }
            if (VerticalExtent == null || VerticalExtent.IsInitialized == false)
            {
                Dictionary<string, string>
                    verticalElementAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/VerticalElement/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (verticalElementAttributes.Count() > 0)
                {
                    VerticalExtent = new EX_VerticalExtent();
                    VerticalExtent.Parse($"{basePath}/TemporalElement", verticalElementAttributes);
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Description = string.Empty;
            GeographicExtent = null;
            TemporalExtent = null;
            VerticalExtent = null;
        }
    }
}
