using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
            Latitude = new double[0];
            Longitude = new double[0];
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
            Latitude = new double[] { lowerLat, upperLat, upperLat, lowerLat, lowerLat };
            Longitude = new double[] { lowerLon, lowerLon, upperLon, upperLon, lowerLon };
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
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true)
        {
            if (createRootElement)
            {
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            writer.WriteStartElement("gml", "Polygon", "http://www.opengis.net/gml/3.2");
            writer.WriteAttributeString("gml", "id", "http://www.opengis.net/gml/3.2", Id);
            writer.WriteAttributeString("srsName", "urn:ogc:def:crs:EPSG::4326");
            writer.WriteAttributeString("srsDimension", "2");

            if (ExtentTypeCode != null)
            {
                writer.WriteStartElement("gex", "extentTypeCode", "http://standards.iso.org/iso/19115/-3/gex/1.0");
                writer.WriteString(ExtentTypeCode == true ? "true" : "false");
                writer.WriteEndElement();
            }

            // no interior

            // exterior
            writer.WriteStartElement("gml", "exterior", "http://www.opengis.net/gml/3.2");

            if (Longitude != null && Latitude != null)
            {
                if (Longitude.Length == Latitude.Length)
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
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            // public double[] Latitude { get; set; }
            Dictionary<string, string>
               latitudeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Latitude[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (latitudeAttributes != null && latitudeAttributes.Count() > 0)
            {
                short i = 0;
                string latitudeString = string.Empty;
                do
                {
                    if (latitudeAttributes.ContainsKey($"{basePath}/Latitude[{i}]"))
                    {
                        latitudeString =
                            latitudeAttributes.Where(itm => itm.Key.Contains($"{basePath}/Latitude[{i}]"))?.First().Value ?? "";

                        if (String.IsNullOrEmpty(latitudeString) == false)
                        {
                            if (double.TryParse(latitudeString, new CultureInfo("en-US"), out double latitude))
                            {
                                var localLatitude = Latitude.ToList();
                                localLatitude.Add(latitude);
                                Latitude = localLatitude.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (latitudeAttributes.ContainsKey($"{basePath}/Latitude[{i}]"));
            }

            // public double[] Longitude { get; set; }
            Dictionary<string, string>
               longitudeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Longitude[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (longitudeAttributes != null && longitudeAttributes.Count() > 0)
            {
                short i = 0;
                string longitudeString = string.Empty;
                do
                {
                    if (longitudeAttributes.ContainsKey($"{basePath}/Longitude[{i}]"))
                    {
                        longitudeString =
                            longitudeAttributes.Where(itm => itm.Key.Contains($"{basePath}/Longitude[{i}]"))?.First().Value ?? "";

                        if (String.IsNullOrEmpty(longitudeString) == false)
                        {
                            if (double.TryParse(longitudeString, new CultureInfo("en-US"), out double longitude))
                            {
                                var localLongitude = Longitude.ToList();
                                localLongitude.Add(longitude);
                                Longitude = localLongitude.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (longitudeAttributes.ContainsKey($"{basePath}/Longitude[{i}]"));
            }

            IsInitialized = true;
        }
    }
}
