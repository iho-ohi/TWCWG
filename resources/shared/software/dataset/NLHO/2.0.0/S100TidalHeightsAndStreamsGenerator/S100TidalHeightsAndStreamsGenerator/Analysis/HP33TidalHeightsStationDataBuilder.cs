using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Interface;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    /// <summary>
    ///     This is a sample implementation of a TidalHeightsStationDataBuilderBase class for use with HP33 data.
    /// </summary>
    public class HP33TidalHeightsStationDataBuilder : TidalHeightsStationDataBuilderBase
    {
        private DataCodingFormat _dataCodingFormat = DataCodingFormat.DCF1 | DataCodingFormat.DCF8;

        #region Properties

        public override DataCodingFormat DataCodingFormat
        {
            get { return _dataCodingFormat; }
            set { _dataCodingFormat = value; }
        }
        public override ProductType ProductType => ProductType.S104;
        public override bool IsGrid => false;
        public override bool IsRegular => false;
        public override float WaterLevelThreshHold { get; set; }

        /// <summary>
        ///     True if XML data is valid
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public override bool IsValidXml
        {
            get
            {
                return false;
            }
        }

        public override IConverterBase? CoordinateConverter { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        #endregion

        /// <summary>
        ///     Initializes the builder
        /// </summary>
        /// <param name="inputFileName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string xmlTemplateName)
        {
            if (!String.IsNullOrEmpty(xmlTemplateName))
            {
                _templateXmlDocument = new XmlDocument();
                if (xmlTemplateName.Contains(':'))
                {
                    _templateXmlDocument.Load(xmlTemplateName);
                }
                else
                {
                    _templateXmlDocument.Load($@"NetCDF_Config\{xmlTemplateName.Replace(".xml", "")}.xml");
                }
                base.Initialize(xmlTemplateName);
            }
        }

        /// <summary>
        ///     Initializes the builder
        /// </summary>
        /// <param name="inputFileName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string inputFileName, string xmlTemplateName)
        {
            Initialize(xmlTemplateName);
        }

        /// <summary>
        ///     Calculates trends
        /// </summary>
        /// <param name="instances"></param>
        /// <returns>Station[]</returns>
        public override StationDataContainer[] Analyze(StationDataContainer[] instances)
        {
            int totalDeltas = 0;
            double sumHeightDelta = 0.0;
            foreach (var station in instances)
            {
                for (int i = 0; i < station.TidalHeights.Length; i++)
                {
                    if (i > 0)
                    {
                        sumHeightDelta += Math.Abs(station.TidalHeights[i].Height - station.TidalHeights[i - 1].Height);
                        totalDeltas++;
                    }
                }
            }
            WaterLevelThreshHold = (float)(sumHeightDelta / totalDeltas) * 0.5f;

            foreach (var station in instances)
            {
                for (int i = 0; i < station.TidalHeights.Length; i++)
                {
                    if (i == 0)
                    {
                        station.TidalHeights[i].Trend = 0;
                    }
                    else
                    {
                        double delta = station.TidalHeights[i].Height - station.TidalHeights[i - 1].Height;
                        if (Math.Abs(delta) < WaterLevelThreshHold)
                        {
                            station.TidalHeights[i].Trend = 3;
                        }
                        else
                        {
                            if (delta < 0)
                            {
                                station.TidalHeights[i].Trend = 1;
                            }
                            else if (delta > 0)
                            {
                                station.TidalHeights[i].Trend = 2;
                            }
                            else
                            {
                                station.TidalHeights[i].Trend = 3;
                            }
                        }
                    }
                }
            }

            return instances;
        }

        /// <summary>
        ///     Retrieves the bounding box
        /// </summary>
        /// <param name="instances"></param>
        /// <returns>Geometry</returns>
        public override Geometry? GetBoundingBox(StationDataContainer[] instances)
        {
            List<NetTopologySuite.Geometries.Point> points = new();

            foreach (StationDataContainer station in instances)
            {
                var point = new NetTopologySuite.Geometries.Point(new Coordinate(station.Longitude, station.Latitude));
                points.Add(point);
            }

            var pointCollection = new GeometryCollection(points.ToArray());
            if (points.Count > 1)
            {
                return pointCollection.Envelope.Buffer(0.01).Boundary;
            }
            else if (points.Count == 1)
            {
                return points[0].Buffer(0.01).Envelope.Boundary;
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override StationDataContainer[] ParseData()
        {
            var stations = GetStations();

            foreach (var station in stations)
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.Load(station.FileName);

                var tidalHeightsAnalyser = new TidalHeightsAnalyser();
                station.TidalHeights = (TidalHeight[])tidalHeightsAnalyser.Parse(station, xmlDoc);
            }

            return stations.ToArray();
        }

        /// <summary>
        ///     Returns a array of strings detailing the various specifics of the builder
        /// </summary>
        /// <returns>array of requirements</returns>
        public override string[] Requirements()
        {
            var requiredVariables = new List<string>
            {
                "type:xml", // element 0 describes the type of data
                "input:",
                "output:station",
                "subtype:station_height"
            };

            return requiredVariables.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="userDecidedObjectName"></param>
        /// <param name="region"></param>
        /// <param name="producerCode"></param>
        /// <param name="agency"></param>
        /// <param name="comment"></param>
        /// <param name="metadataAttributes"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override bool Process(string basePath, string userDecidedObjectName, string region, string producerCode, string agency, string comment, Dictionary<string, string> metadataAttributes)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Dictionary<string, string> GetDefaultMetaDataAttributes()
        {
            throw new NotImplementedException();
        }

        #region Private Methods 

        /// <summary>
        ///     Retrieves all stations from the XML data
        /// </summary>
        /// <param name="nodeList"></param>
        /// <returns></returns>
        private List<StationDataContainer> GetStations()
        {
            var stations = new List<StationDataContainer>();

            var positionsFullName = @$"{Hp33DataPath}\..\tidalstations_positions.xml";
            if (File.Exists(positionsFullName) == true)
            {
                var nsManager = new XmlNamespaceManager(new NameTable());
                nsManager.AddNamespace("nlho", "http://www.hydro.nl/gml");
                nsManager.AddNamespace("gml", "http://www.opengis.net/gml");

                var xmlPositionsDoc = new XmlDocument();
                xmlPositionsDoc.Load(positionsFullName);

                // create stations from all filenames present in the HP33 data
                var files = Directory.GetFiles(Hp33DataPath);
                foreach (var file in files)
                {
                    var xmlDoc = new XmlDocument();
                    xmlDoc.Load(file);

                    var newStation = new StationDataContainer();
                    var nameNode = xmlDoc.SelectSingleNode("ewt/station/name");
                    if (nameNode != null)
                    {
                        newStation.FileName = file;
                        newStation.Name = nameNode.InnerText;
                        newStation.NearestTidalStation = nameNode.InnerText;

                        // check if station also has a position specified. Skip if false
                        var tidalStationsNode = xmlPositionsDoc.DocumentElement?.SelectSingleNode($"//TidalStation[Name='{newStation.Name}']", nsManager);
                        if (tidalStationsNode != null && tidalStationsNode.HasChildNodes)
                        {
                            stations.Add(newStation);
                        }
                    }
                }

                // now iterate over all valid stations and set position
                foreach (var station in stations)
                {
                    var tidalStationsNode = xmlPositionsDoc.DocumentElement?.SelectSingleNode($"//TidalStation[Name='{station.Name}']", nsManager);
                    if (tidalStationsNode != null && tidalStationsNode.HasChildNodes)
                    {
                        var currentCulture = Thread.CurrentThread.CurrentCulture;
                        var positionNode = tidalStationsNode.SelectSingleNode(@"gml:Point/gml:pos", nsManager);
                        if (positionNode != null)
                        {
                            var positionData = positionNode.InnerText.Split(new[] { " ", "\t" }, StringSplitOptions.RemoveEmptyEntries);
                            if (positionData != null && positionData.Length == 2)
                            {
                                double.TryParse(
                                    positionData[0].Replace(positionData[0].Contains('.') ? "." : ",", currentCulture.NumberFormat.NumberDecimalSeparator),
                                            out double longitudeValue);

                                double.TryParse(
                                    positionData[1].Replace(positionData[1].Contains('.') ? "." : ",", currentCulture.NumberFormat.NumberDecimalSeparator),
                                            out double latitudeValue);

                                station.Longitude = longitudeValue;
                                station.Latitude = latitudeValue;
                            }
                        }
                    }
                }
            }

            return stations;
        }

        #endregion
    }
}
