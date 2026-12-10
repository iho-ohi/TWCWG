using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class EX_BoundingPolygon : EX_GeographicExtent, IEX_BoundingPolygon
    {
        public string Id { get; set; }
        public double[] Latitude { get; set; }
        public double[] Longitude { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public EX_BoundingPolygon()
        {
            Id = $"P_{Guid.NewGuid()}";
            Latitude = [];
            Longitude = [];
        }

        /// <summary>
        ///     To facilitate easier processing of bounding boxes
        /// </summary>
        /// <param name="lowerLat"></param>
        /// <param name="lowerLon"></param>
        /// <param name="upperLat"></param>
        /// <param name="upperLon"></param>
        public EX_BoundingPolygon(double lowerLat, double lowerLon, double upperLat, double upperLon)
        {
            Id = $"BB_{Guid.NewGuid()}";
            Latitude = [lowerLat, upperLat, upperLat, lowerLat, lowerLat];
            Longitude = [lowerLon, lowerLon, upperLon, upperLon, lowerLon];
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

            var posListNode = node.SelectSingleNode("PosList", xmlNamespaceManager);
            if (posListNode != null)
            {
                var sb = new StringBuilder();
                for (int i = 0; i < Latitude.Length; i++)
                {
                    sb.Append($"{Latitude[i].ToString().Replace(",", ".")} {Longitude[i].ToString().Replace(",", ".")} ");
                }
                posListNode.InnerText = sb.ToString();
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

                switch (reader.LocalName)
                {
                    case "polygon":
                        ReadPolygon(reader);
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
        private void ReadPolygon(XmlReader reader)
        {
            reader.ReadStartElement("polygon", "http://standards.iso.org/iso/19115/-3/gex/1.0");
            Id = reader.GetAttribute("id", "http://www.opengis.net/gml/3.2") ?? string.Empty;
            reader.ReadStartElement("Polygon", "http://www.opengis.net/gml/3.2");

            reader.ReadStartElement("exterior", "http://www.opengis.net/gml/3.2");
            reader.ReadStartElement("LinearRing", "http://www.opengis.net/gml/3.2");

            if (reader.NodeType == XmlNodeType.Element
                && reader.LocalName == "posList"
                && reader.NamespaceURI == "http://www.opengis.net/gml/3.2")
            {
                var coordinates = reader.ReadElementContentAsString();
                if (!String.IsNullOrEmpty(coordinates))
                {
                    var splittedCoordinates = coordinates.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (splittedCoordinates.Length > 0)
                    {
                        var latitudes = new List<double>();
                        var longitudes = new List<double>();
                        for (int i = 0; i < splittedCoordinates.Length; i += 2)
                        {
                            latitudes.Add(splittedCoordinates[i].ToDouble());
                            longitudes.Add(splittedCoordinates[i + 1].ToDouble());
                        }

                        Latitude = [.. latitudes];
                        Longitude = [.. longitudes];
                    }
                }
            }
            else
            {
                reader.Skip();
            }

            reader.ReadEndElement(); // LinearRing
            reader.ReadEndElement(); // exterior
            reader.ReadEndElement(); // Polygon
            reader.ReadEndElement(); // polygon
        }


        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("EX_BoundingPolygon", writer);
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

            writer.WriteStartElement("gml", "Polygon", "http://www.opengis.net/gml/3.2");
            writer.WriteAttributeString("gml", "id", "http://www.opengis.net/gml/3.2", Id);
            writer.WriteAttributeString("srsName", "urn:ogc:def:crs:EPSG::4326");

            if (ExtentTypeCode != null)
            {
                writer.WriteStartElement("gex", "extentTypeCode", "http://standards.iso.org/iso/19115/-3/gex/1.0");
                writer.WriteString(ExtentTypeCode == true ? "true" : "false");
                writer.WriteEndElement();
            }

            // no interior

            // exterior
            writer.WriteStartElement("gml", "exterior", "http://www.opengis.net/gml/3.2");

            if (Longitude != null && Latitude != null && Longitude.Length == Latitude.Length)
            {
                writer.WriteStartElement("gml", "LinearRing", "http://www.opengis.net/gml/3.2");
                writer.WriteStartElement("gml", "posList", "http://www.opengis.net/gml/3.2");

                for (int i = 0; i < Latitude.Length; i++)
                {
                    writer.WriteString(Latitude[i].ToString("0.0#", new CultureInfo("en-US")) + " " + Longitude[i].ToString("0.0#", new CultureInfo("en-US")));

                    if (i < Latitude.Length - 1)
                    {
                        writer.WriteString(" ");
                    }
                }

                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            writer.WriteEndElement();

            writer.WriteEndElement();

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            if (attributes.ContainsKey($"{basePath}/PosList"))
            {
                var posList = attributes[$"{basePath}/PosList"].ToString();
                var spittedPosList = posList.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                if (spittedPosList.Length > 0)
                {
                    var latitudes = new List<double>();
                    var longitudes = new List<double>();
                    for (int i = 0; i < spittedPosList.Length; i += 2)
                    {
                        latitudes.Add(double.Parse(spittedPosList[i].Replace(",", "."), NumberStyles.Float, new CultureInfo("en-US")));
                        longitudes.Add(double.Parse(spittedPosList[i + 1].Replace(",", "."), NumberStyles.Float, new CultureInfo("en-US")));
                    }

                    Latitude = latitudes.ToArray(); 
                    Longitude = longitudes.ToArray();
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Latitude = [];
            Longitude = [];
        }
    }
}
