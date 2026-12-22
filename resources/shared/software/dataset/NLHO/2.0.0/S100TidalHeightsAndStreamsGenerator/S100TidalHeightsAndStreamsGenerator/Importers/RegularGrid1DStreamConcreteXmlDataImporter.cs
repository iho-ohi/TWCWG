using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    /// <summary>
    ///     A streams importer that expects XLM file format and expects speeds and directions concretely stored in the file.
    /// </summary>
    public class RegularGrid1DStreamConcreteXmlDataImporter : XmlStreamImporterBase
    {
        /// <summary>
        /// 
        /// </summary>
        public override bool IsValidXml
        {
            get
            {
                if (_xmlDataList.Count > 0)
                {
                    try
                    {
                        var nsManager = new XmlNamespaceManager(_xmlDataList[0].NameTable);
                        nsManager.AddNamespace("nlho", "http://www.hydro.nl/gml");
                        nsManager.AddNamespace("gml", "http://www.opengis.net/gml");

                        XmlNodeList? valueNodes = _xmlDataList[0].SelectNodes(@"//Current/Value", nsManager);
                        return valueNodes != null && valueNodes.Count > 0;
                    }
                    catch (Exception)
                    {
                        // ignore errors
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override StreamDataContainer[] ParseData()
        {
            if (_xmlDataList.Count == 0)
            {
                throw new NotImplementedException("XML data is not initialized.");
            }

            var internalDataStore = Array.Empty<StreamDataContainer>();

            var nsManager = new XmlNamespaceManager(_xmlDataList[0].NameTable);
            nsManager.AddNamespace("nlho", "http://www.hydro.nl/gml");
            nsManager.AddNamespace("gml", "http://www.opengis.net/gml");
            var allTimeStampNodes = _xmlDataList[0].SelectNodes($"//Current/Value", nsManager);
            if (allTimeStampNodes != null && allTimeStampNodes.Count > 0)
            {
                var containers = new List<StreamDataContainer>();

                var tidalStreams = new List<TidalStream>();
                double minY = 91.0;
                double maxY = -91.0;
                double minX = 181.0;
                double maxX = -181.0;

                List<NetTopologySuite.Geometries.Point> points = new();

                // read in data and determine bounding box
                foreach (XmlNode timeStampNode in allTimeStampNodes)
                {
                    var valueLine = timeStampNode.InnerText;
                    var splittedValueLine = valueLine.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    if (splittedValueLine.Length == 5)
                    {
                        var timeStamp = DateTime.Parse(splittedValueLine[0].Replace(" ", ""));
                        var latitude = double.Parse(splittedValueLine[1].Replace("N", "").Replace("S", "").Replace(" ", ""), new CultureInfo("en-US"));
                        var longitude = double.Parse(splittedValueLine[2].Replace("E", "").Replace("W", "").Replace(" ", ""), new CultureInfo("en-US"));
                        var speed = float.Parse(splittedValueLine[3].Replace(" ", ""), new CultureInfo("en-US"));
                        var direction = float.Parse(splittedValueLine[4].Replace(" ", ""), new CultureInfo("en-US"));

                        if (latitude < minY)
                        {
                            minY = latitude;
                        }

                        if (latitude > maxY)
                        {
                            maxY = latitude;
                        }

                        if (longitude < minX)
                        {
                            minX = longitude;
                        }

                        if (longitude > maxX)
                        {
                            maxX = longitude;
                        }

                        var tidalStream = new TidalStream
                        {
                            Latitude = latitude,
                            Longitude = longitude,
                            TimeStamp = timeStamp,
                            Speed = speed,
                            Direction = direction,
                            HourlyOffsetInSeconds = 0,
                            NeapValue = 0f,
                            SpringValue = 0f
                        };

                        var point = new NetTopologySuite.Geometries.Point(new Coordinate(longitude, latitude));
                        points.Add(point);

                        tidalStreams.Add(tidalStream);
                    }
                }

                var pointCollection = new GeometryCollection(points.ToArray());
                if (tidalStreams.Count > 0)
                {
                    // make sure the list is sorted by timestamp
                    tidalStreams.Sort(delegate (TidalStream x, TidalStream y)
                    {
                        if (x.TimeStamp == y.TimeStamp)
                        {
                            if (x.Latitude == y.Latitude)
                            {
                                return x.Longitude.CompareTo(y.Longitude);
                            }

                            return x.Latitude.CompareTo(y.Latitude);
                        }

                        return x.TimeStamp.CompareTo(y.TimeStamp);
                    });

                    // make a grid now from the individual points

                    // first, based off of the first position find the nearest points to it and create the avg distance in lat/lon 
                    double sumLatDistance = 0;
                    double sumLonDistance = 0;
                    var oldTimeStamp = tidalStreams[0].TimeStamp;
                    for (int i = 0; i < tidalStreams.Count; i++)
                    {
                        if (oldTimeStamp != tidalStreams[i].TimeStamp)
                        {
                            break; // break out early if multiple timestamps are stored!
                        }

                        Coordinate? nearestPoint = GeometryExtensions.FindNearestPoint(pointCollection, new Coordinate(tidalStreams[i].Longitude, tidalStreams[i].Latitude));
                        if (nearestPoint != null)
                        {
                            sumLatDistance += Math.Abs(nearestPoint.CoordinateValue.X - tidalStreams[i].Longitude);
                            sumLonDistance += Math.Abs(nearestPoint.CoordinateValue.Y - tidalStreams[i].Latitude);
                        }
                    }

                    double stepY = (sumLatDistance / tidalStreams.Count) * Y_MULT_FACTOR;
                    double stepX = (sumLonDistance / tidalStreams.Count) * X_MULT_FACTOR;

                    // create a grid based on the step sizes
                    var sizeY = (int)Math.Floor((maxY - minY) / stepY) + 1;
                    var sizeX = (int)Math.Floor((maxX - minX) / stepX) + 1;

                    var grid = GridExtensions.CreateAndFillGrid<StreamDataItem>(sizeX, sizeY, minX, minY, stepX, stepY, tidalStreams[0].TimeStamp, NO_DATA, NO_DATA);

                    // fill the grid with the values
                    oldTimeStamp = tidalStreams[0].TimeStamp;
                    for (int i = 0; i <= tidalStreams.Count; i++)
                    {
                        if (i == tidalStreams.Count || oldTimeStamp != tidalStreams[i].TimeStamp)
                        {
                            containers.Add(new StreamDataContainer
                            {
                                Id = oldTimeStamp.Ticks,
                                Grid2DData = grid
                            });

                            if (i == tidalStreams.Count)
                            {
                                break;
                            }

                            grid = GridExtensions.CreateAndFillGrid<StreamDataItem>(sizeX, sizeY, minX, minY, stepX, stepY, tidalStreams[0].TimeStamp, NO_DATA, NO_DATA);
                            oldTimeStamp = tidalStreams[i].TimeStamp;
                        }

                        var indexes = GridExtensions.GetGridCell(tidalStreams[i].Latitude, tidalStreams[i].Longitude, minY, minX, maxY, maxX, stepY, stepX);
                        grid[indexes.y, indexes.x] = new StreamDataItem()
                        {
                            TimeStamp = tidalStreams[i].TimeStamp,
                            Direction = tidalStreams[i].Direction,
                            Longitude = tidalStreams[i].Longitude,
                            Latitude = tidalStreams[i].Latitude,
                            LonSpacing = sizeY,
                            LatSpacing = sizeX,
                            Speed = tidalStreams[i].Speed
                        };
                    }
                }

                internalDataStore = containers.ToArray();
                internalDataStore = CreatePointCloud(internalDataStore);
            }

            return internalDataStore;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        private static StreamDataContainer[] CreatePointCloud(StreamDataContainer[] instances)
        {
            if (instances.Length > 0)
            {
                foreach (var item in instances)
                {
                    var points = new List<(double Lat, double Lon)>();
                    for (int y = 0; y < item.Grid2DData.GetLength(0); y++) // latitudes
                    {
                        for (int x = 0; x < item.Grid2DData.GetLength(1); x++) // longitudes
                        {
                            if (item.Grid2DData[y, x] != null)
                            {
                                points.Add((item.Grid2DData[y, x].Latitude, item.Grid2DData[y, x].Longitude));
                            }
                        }
                    }

                    item.PointCloud = points;
                }
            }

            return instances;
        }
    }
}
