using NetTopologySuite.Geometries;
using S100ExchangeSetGenerator.Exceptions;
using System.Globalization;
using System.Xml;

namespace S100ExchangeSetGenerator.Base
{
    public class GmlProductParser
    {

        /// <summary>
        ///     Returns true if the file can be loaded
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static bool IsLoadableFile(string fileName)
        {
            try
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.Load(fileName);
                return xmlDoc != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        ///     Method retrieves the boundingbox from the specified GML file.
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="nameSpace"></param>
        /// <returns></returns>
        public static (double minLat, double maxLat, double minLon, double maxLon) GetBoundingBoxFromFile(string fileName, string nameSpace)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(fileName);

            if (xmlDoc.DocumentElement != null)
            {
                var nsMgr = new XmlNamespaceManager(xmlDoc.NameTable);
                if (xmlDoc.DocumentElement != null)
                {
                    foreach (XmlAttribute attr in xmlDoc.DocumentElement.Attributes)
                    {
                        if (attr.Name == "xmlns")
                        {
                            // default namespace - only useful if you also use it explicitly in XPath
                            nsMgr.AddNamespace("", attr.Value); // note: XPath 1.0 can't use "" prefix directly in SelectNodes queries reliably
                        }
                        else if (attr.Name.StartsWith("xmlns:"))
                        {
                            var prefix = attr.LocalName; // e.g. "S122" instead of "xmlns:S122"
                            nsMgr.AddNamespace(prefix, attr.Value);
                        }
                    }
                }

                var srsNameNode = xmlDoc.SelectSingleNode("//@srsName", nsMgr);
                var srsNameString = srsNameNode?.InnerText ?? string.Empty;

                var dataCoverageGeometryNode = xmlDoc.SelectSingleNode($"//{nameSpace}:DataCoverage/geometry", nsMgr);
                if (dataCoverageGeometryNode != null && dataCoverageGeometryNode.FirstChild != null)
                {
                    var coordsString = dataCoverageGeometryNode.FirstChild
                        .SelectSingleNode(".//gml:posList", nsMgr)!
                        .InnerText;

                    var splittedCoords = coordsString.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                    var coordsList = new List<double>();
                    foreach(var coord in splittedCoords)
                    {
                        coordsList.Add(double.Parse(coord.Replace(",", "."), new CultureInfo("en-US")));    
                    }
                    var coords = coordsList.ToArray();
                    var coordinates = new List<Coordinate>();
                    for (int i = 0; i + 1 < coords.Length; i += 2)
                    {
                        coordinates.Add(new Coordinate(coords[i], coords[i + 1])); // lat, lon order for NTS
                    }

                    var factory = new GeometryFactory();
                    var ring = factory.CreateLinearRing([.. coordinates]);
                    var polygon = factory.CreatePolygon(ring);
                    var envelope = polygon.EnvelopeInternal;

                    if (srsNameString == "EPSG:4326")
                    {
                        return (envelope.MinY, envelope.MaxY, envelope.MinX, envelope.MaxX);
                    }
                    return (envelope.MinX, envelope.MaxX, envelope.MinY, envelope.MaxY);
                }
                else
                {
                    var boundedByNode = xmlDoc.SelectSingleNode($"/{nameSpace}:Dataset/gml:boundedBy/gml:Envelope", nsMgr);
                    if (boundedByNode != null)
                    {
                        var lowerCornerNode = boundedByNode.SelectSingleNode("gml:lowerCorner", nsMgr);
                        var upperCornerNode = boundedByNode.SelectSingleNode("gml:upperCorner", nsMgr);

                        if (lowerCornerNode != null && upperCornerNode != null) 
                        {
                            var lowerCornerString = lowerCornerNode.InnerText;
                            var upperCornerString = upperCornerNode.InnerText;

                            var lowerPair = lowerCornerString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            var upperPair = upperCornerString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            if (lowerPair.Length == 2 && upperPair.Length == 2)
                            {
                                var coordinates = new List<Coordinate>
                                {
                                    new(double.Parse(lowerPair[0].Replace(",", "."), new CultureInfo("en-US")), double.Parse(lowerPair[1].Replace(",", "."), new CultureInfo("en-US"))),
                                    new(double.Parse(upperPair[0].Replace(",", "."), new CultureInfo("en-US")), double.Parse(upperPair[1].Replace(",", "."), new CultureInfo("en-US"))),
                                    new(double.Parse(lowerPair[0].Replace(",", "."), new CultureInfo("en-US")), double.Parse(lowerPair[1].Replace(",", "."), new CultureInfo("en-US"))),
                                };

                                var factory = new GeometryFactory();
                                var ring = factory.CreateLinearRing([.. coordinates]);
                                var polygon = factory.CreatePolygon(ring);
                                var envelope = polygon.EnvelopeInternal;

                                if (srsNameString == "EPSG:4326")
                                {
                                    return (envelope.MinY, envelope.MaxY, envelope.MinX, envelope.MaxX);
                                }
                                return (envelope.MinX, envelope.MaxX, envelope.MinY, envelope.MaxY);
                            }
                        }
                    }
                }
            }

            throw new NoCoordinatesException($"Can't retrieve a geometry from file '{fileName}'!");
        }

        /// <summary>
        ///     Retrieve the creation date from the GML file which is retrieved from the datasetReferenceDate field. 
        ///     Always returns a datetime. Failure mode is current date!!
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static DateTime GetCreationDateTimeFromFile(string fileName)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(fileName);

            if (xmlDoc.DocumentElement != null)
            {
                var nsMgr = new XmlNamespaceManager(xmlDoc.NameTable);
                if (xmlDoc.DocumentElement != null)
                {
                    foreach (XmlAttribute attr in xmlDoc.DocumentElement.Attributes)
                    {
                        if (attr.Name == "xmlns")
                        {
                            // default namespace - only useful if you also use it explicitly in XPath
                            nsMgr.AddNamespace("", attr.Value); // note: XPath 1.0 can't use "" prefix directly in SelectNodes queries reliably
                        }
                        else if (attr.Name.StartsWith("xmlns:"))
                        {
                            var prefix = attr.LocalName; // e.g. "S122" instead of "xmlns:S122"
                            nsMgr.AddNamespace(prefix, attr.Value);
                        }
                    }
                }

                var referenceData = xmlDoc.SelectSingleNode("//DatasetIdentificationInformation/S100:datasetReferenceDate", nsMgr);
                if (referenceData != null)
                {
                    var innerText = referenceData.InnerText;
                    if (!String.IsNullOrEmpty(innerText) && DateTime.TryParse(innerText, CultureInfo.InvariantCulture, out var parsedDate))
                    {
                        return parsedDate;
                    }
                }
            }

            return DateTime.Now; // always returns a datetime. Failure mode is current date!!
        }
    }
}
