using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class EX_Extent : XmlAssist, IEX_Extent
    {
        public string Description { get; set; }
        public EX_GeographicExtent? GeographicElement { get; set; }
        public EX_TemporalExtent? TemporalElement { get; set; }
        public EX_VerticalExtent? VerticalElement { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public EX_Extent()
        {
            Description = string.Empty;
            GeographicElement = null;
            TemporalElement = null;
            VerticalElement = null;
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            if (string.IsNullOrEmpty(Description) == false)
            {
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Description);
                writer.WriteEndElement();
            }

            if (GeographicElement != null)
            {
                writer.WriteStartElement(NamespacePrefix, "geographicElement", NamespaceUrl);

                GeographicElement.NamespacePrefix = NamespacePrefix;
                GeographicElement.NamespaceUrl = NamespaceUrl;
                GeographicElement.WriteXml(writer);

                writer.WriteEndElement();
            }

            if (TemporalElement != null)
            {
                writer.WriteStartElement(NamespacePrefix, "temporalElement", NamespaceUrl);

                TemporalElement.NamespacePrefix = NamespacePrefix;
                TemporalElement.NamespaceUrl = NamespaceUrl;
                TemporalElement.WriteXml(writer);

                writer.WriteEndElement();
            }

            if (VerticalElement != null)
            {
                writer.WriteStartElement(NamespacePrefix, "verticalExtent", NamespaceUrl);

                VerticalElement.NamespacePrefix = NamespacePrefix;
                VerticalElement.NamespaceUrl = NamespaceUrl;
                VerticalElement.WriteXml(writer);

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
            if (GeographicElement == null || GeographicElement.IsInitialized == false)
            {
                Dictionary<string, string>
                    geographicBoundingBox = attributes.Where(itm => itm.Key.Contains($"{basePath}/EX_GeographicBoundingBox/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (geographicBoundingBox.Count() > 0)
                {
                    if (GeographicElement == null)
                    {
                        GeographicElement = new EX_GeographicBoundingBox(); 
                    }

                    GeographicElement.Parse($"{basePath}/EX_GeographicBoundingBox", geographicBoundingBox);
                }

                Dictionary<string, string>
                    boundingPolygonAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/EX_BoundingPolygon/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (boundingPolygonAttributes.Count() > 0)
                {
                    if (GeographicElement == null)
                    {
                        GeographicElement = new EX_BoundingPolygon();
                    }

                    GeographicElement.Parse($"{basePath}/EX_BoundingPolygon", boundingPolygonAttributes);
                }

                Dictionary<string, string>
                   geographicDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/EX_GeographicDescription/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (geographicDescriptionAttributes.Count() > 0)
                {
                    if (GeographicElement == null)
                    {
                        GeographicElement = new EX_GeographicDescription();
                    }

                    GeographicElement.Parse($"{basePath}/EX_GeographicDescription", geographicDescriptionAttributes);
                }
            }

            //public EX_TemporalExtent TemporalElement { get; set; }
            if (TemporalElement == null || TemporalElement.IsInitialized == false)
            {
                Dictionary<string, string>
                    temporalElementAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/TemporalElement/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (temporalElementAttributes.Count() > 0)
                {
                    TemporalElement = new EX_TemporalExtent();
                    TemporalElement.Parse($"{basePath}/TemporalElement", temporalElementAttributes);
                }
            }

            //public EX_VerticalExtent? VerticalElement { get; set; }
            if (VerticalElement == null || VerticalElement.IsInitialized == false)
            {
                Dictionary<string, string>
                    verticalElementAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/VerticalElement/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (verticalElementAttributes.Count() > 0)
                {
                    VerticalElement = new EX_VerticalExtent();
                    VerticalElement.Parse($"{basePath}/TemporalElement", verticalElementAttributes);
                }
            }

            IsInitialized = true;
        }
    }
}
