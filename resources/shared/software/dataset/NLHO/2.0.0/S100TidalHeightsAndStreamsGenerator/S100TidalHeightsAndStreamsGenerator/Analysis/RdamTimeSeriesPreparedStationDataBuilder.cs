using NetTopologySuite.Geometries;
using NetTopologySuite.Operation.Distance;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Interface;
using S100TidalHeightsAndStreamsGenerator.MetaData;
using S100TidalHeightsAndStreamsGenerator.Products;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    /// <summary>
    ///     This is a sample implementation of a TimeSeriesPreparedStationDataBuilderBase class for 
    ///     use with Rotterdam CSmart data
    /// </summary>
    public class RdamTimeSeriesPreparedStationDataBuilder : TimeSeriesPreparedStationDataBuilderBase
    {
        private StationDataContainer[] _internalDataStore = Array.Empty<StationDataContainer>();
        private DataCodingFormat _dataCodingFormat = DataCodingFormat.DCF1 | DataCodingFormat.DCF8;

        #region Properties

        public override DataCodingFormat DataCodingFormat
        {
            get { return _dataCodingFormat; }
            set { _dataCodingFormat = value; }
        }
        public override ProductType ProductType => ProductType.S111;
        public override bool IsGrid => false;
        public override bool IsRegular => false;
        public Dictionary<string, Geometry> TidalStationPoints => new();

        /// <summary>
        ///     True if XML data is valid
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
                        // ignore XML error and just return false
                    }
                }

                return false;
            }
        }

        public override IConverterBase? CoordinateConverter { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        #endregion

        /// <summary>
        ///     Analyzes the given stations and returns the result
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public override StationDataContainer[] Analyze(StationDataContainer[] instances)
        {
            _internalDataStore = instances.ToArray();
            return _internalDataStore;
        }

        /// <summary>
        ///     Retrieves the rectangular bounding box of the given stations
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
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
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string xmlTemplateName)
        {
            if (!String.IsNullOrEmpty(xmlTemplateName) &&
                (_templateXmlDocument == null || !_templateXmlDocument.BaseURI.Contains(xmlTemplateName)))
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
        /// 
        /// </summary>
        /// <param name="inputFileName"></param>
        /// <param name="xmlTemplateName"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public override void Initialize(string inputFileName, string xmlTemplateName)
        {
            if (!String.IsNullOrEmpty(XmlTransformFileName))
            {
                var transformedXml = TransformInputDocument(inputFileName);
                if (String.IsNullOrEmpty(transformedXml))
                {
                    throw new InvalidOperationException("Unable to transform the input XML file. Please check the transformation file and the input XML file.");
                }

                _xmlDataList.Add(new XmlDocument());
                _xmlDataList[^0].LoadXml(transformedXml);
            }
            else
            {
                _xmlDataList.Add(new XmlFileReader().Read(inputFileName));
            }

            if (!String.IsNullOrEmpty(Hp33DataPath))
            {
                var positionsFullName = @$"{Hp33DataPath}\tidalstations_positions.xml";
                if (File.Exists(positionsFullName))
                {
                    var xmlDoc = new XmlDocument();
                    xmlDoc.Load(positionsFullName);

                    var nsManager = new XmlNamespaceManager(_xmlDataList[^0].NameTable);
                    nsManager.AddNamespace("nlho", "http://www.hydro.nl/gml");
                    nsManager.AddNamespace("gml", "http://www.opengis.net/gml");

                    var tidalStationsNodes = xmlDoc.DocumentElement?.SelectNodes("//TidalStation", nsManager);
                    if (tidalStationsNodes != null && tidalStationsNodes.Count > 0)
                    {
                        var currentCulture = Thread.CurrentThread.CurrentCulture;
                        foreach (XmlNode tidalStationNode in tidalStationsNodes)
                        {
                            string name = tidalStationNode.FirstChild?.InnerText ?? string.Empty;
                            var positionNode = tidalStationNode.SelectSingleNode(@"gml:Point/gml:pos", nsManager);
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

                                    var point = new NetTopologySuite.Geometries.Point(new Coordinate(longitudeValue, latitudeValue));
                                    TidalStationPoints.Add(name, point);
                                }
                            }
                        }
                    }
                }
            }

            Initialize(xmlTemplateName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override StationDataContainer[] ParseData()
        {
            if (_xmlDataList.Count == 0)
            {
                throw new NotImplementedException("XML data not initialized!");
            }

            _internalDataStore = Array.Empty<StationDataContainer>();

            var nsManager = new XmlNamespaceManager(_xmlDataList[0].NameTable);
            nsManager.AddNamespace("nlho", "http://www.hydro.nl/gml");
            nsManager.AddNamespace("gml", "http://www.opengis.net/gml");
            XmlNodeList? allTimeStampNodes = _xmlDataList[0].SelectNodes($"//Current/Value", nsManager);

            string firstTimeStamp = string.Empty;
            if (allTimeStampNodes != null && allTimeStampNodes.Count > 0)
            {
                string firstLine = allTimeStampNodes[0].InnerText;
                var splittedValueLine = firstLine.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (splittedValueLine.Length == 5)
                {
                    firstTimeStamp = splittedValueLine[0].Trim();
                }
            }

            if (!String.IsNullOrEmpty(firstTimeStamp))
            {
                XmlNodeList? valueNodes = _xmlDataList[0].SelectNodes($"//Current/Value[starts-with(text(), '{firstTimeStamp}')]", nsManager);
                var stations = new List<StationDataContainer>();
                if (valueNodes != null)
                {
                    stations = GetStations(valueNodes); // using the 00:00:00 value parts to establish stations
                }

                if (stations.Count > 0)
                {
                    var streamsAnalyzer = new RdamLinearStreamsAnalyzer();
                    int datasetId = 0;
                    foreach (StationDataContainer station in stations)
                    {
                        var timeSeries = streamsAnalyzer.Parse(station, _xmlDataList[0]) as TidalStream[];
                        if (timeSeries != null && timeSeries.Length > 0)
                        {
                            station.TimeSeries.Add(datasetId++, timeSeries.ToList());
                        }
                    }

                    _internalDataStore = stations.ToArray();
                }
            }

            return _internalDataStore;
        }

        /// <summary>
        ///     General start of the Builder that analyses the data and outputs it to the specific product. Process describes a general workflow for analysing and writing the input data. 
        ///     It's certainly possible to use the seperate methods of the Builder and develop ones own workflow. 
        /// </summary>
        /// <param name="basePath">base path to write to</param>
        /// <param name="userDecidedObjectName">custom defined name for the dataset</param>
        /// <param name="region">general region of the dataset</param>
        /// <param name="producerCode">producer code to use</param>
        /// <param name="agency">agency that runs the method</param>
        /// <param name="comment">comments to include in the dataset</param>
        /// <param name="metadataAttributes"></param>
        /// <returns>true if succesful</returns>
        public override bool Process(string basePath, string userDecidedObjectName, string region, string producerCode, string agency, string comment, Dictionary<string, string> metadataAttributes)
        {
            if (_internalDataStore.Length == 0)
            {
                return false;
            }

            var issueDateTime = DateTime.Now;
            metadataAttributes = FinalizeMetaDataAttributes(userDecidedObjectName, String.Empty, issueDateTime, agency, comment, metadataAttributes);

            _internalDataStore = Analyze(_internalDataStore);
            Console.WriteLine($"Analyzed and generated {_internalDataStore.Length.ToString()} station{(_internalDataStore.Length == 1 ? "" : "s")} ..");

            var tidalStationNames = _internalDataStore.Select(n => n.Name).Distinct().Aggregate("", (current, next) => current + next + ",").StripRight(1);
            Console.WriteLine($"Referencing all stream data to tidal station{(tidalStationNames.Contains(",") ? "s" : "")} {tidalStationNames} using {(_internalDataStore[0].UseHighWater ? "high" : "low")} tide as 0-hour value ..");

            var dataContainer = new DataContainer<StationDataContainer>
            {
                Data = _internalDataStore,
                MetadataAttributes = metadataAttributes
            };

            Console.WriteLine("Generating HDF5 files from station data ..");

            ProductBase? h5S111Product = null;
            if (DataCodingFormat == DataCodingFormat.DCF1)
            {
                h5S111Product = new S111_DCF1_MonthlyProductWriter()
                {
                    DataContainer = dataContainer,
                    BasePath = basePath,
                    FileName = $@"[StandardCode][ProducerCode]_[UserDecidedName]_[Sequence].h5",
                    UserDecidedName = userDecidedObjectName.ToUpper(),
                    ProducerCode = producerCode,
                    Region = region,
                    DataBuilder = this,
                    ExportFeatureCatalog = ExportFeatureCatalog,
                    ExportMDMetadata = ExportMDMetadata
                };
                ((S111_DCF1_MonthlyProductWriter)h5S111Product).Progress += delegate { Console.Write("#"); };
            }
            else if (DataCodingFormat == DataCodingFormat.DCF8)
            {
                if (_internalDataStore.Length < 60)
                {
                    h5S111Product = new S111_DCF8_MonthlyProductWriter
                    {
                        DataContainer = dataContainer,
                        BasePath = basePath,
                        FileName = $@"[StandardCode][ProducerCode]_[UserDecidedName]_[Sequence].h5",
                        UserDecidedName = userDecidedObjectName.ToUpper(),
                        ProducerCode = producerCode,
                        Region = region,
                        DataBuilder = this,
                        ExportFeatureCatalog = ExportFeatureCatalog,
                        ExportMDMetadata = ExportMDMetadata
                    };
                    ((S111_DCF8_MonthlyProductWriter)h5S111Product).Progress += delegate { Console.Write("#"); };
                }
                else
                {
                    h5S111Product = new S111_DCF8_DailyProductWriter
                    {
                        DataContainer = dataContainer,
                        BasePath = basePath,
                        FileName = $@"[StandardCode][ProducerCode]_[UserDecidedName]_[Sequence].h5",
                        UserDecidedName = userDecidedObjectName.ToUpper(),
                        ProducerCode = "NL",
                        Region = "North Sea",
                        DataBuilder = this,
                        ExportFeatureCatalog = ExportFeatureCatalog,
                        ExportMDMetadata = ExportMDMetadata
                    };
                    ((S111_DCF8_DailyProductWriter)h5S111Product).Progress += delegate { Console.Write("#"); };
                }
            }

            try
            {
                if (h5S111Product != null)
                {
                    h5S111Product.CreateProductFromTemplate();
                    return true;
                }
            }
            finally
            {
                Console.WriteLine("\nReady.");
            }

            return false;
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
                "subtype:station_stream"
            };

            return requiredVariables.ToArray();
        }

        /// <summary>
        ///     Retrieves the default metadata attributes
        /// </summary>
        /// <returns></returns>
        public override Dictionary<string, string> GetDefaultMetaDataAttributes()
        {
            if (DataCodingFormat == DataCodingFormat.DCF1)
            {
                return new Dictionary<string, string>
                {
                    { "/MD_Metadata/Contact[0]/Role", "originator" },
                    { "/MD_Metadata/DateInfo[0]/Date", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")  },
                    { "/MD_Metadata/DateInfo[0]/DateType", "creation" },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Title", "Surface Current Data Product" },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Date/Date", DateTime.Now.ToString("yyyy-MM-dd") },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Date/DateType", "creation" },
                    { "/MD_Metadata/IdentificationInformation[0]/PointOfContact/Role", "owner" },
                    { "/MD_Metadata/IdentificationInformation[0]/TopicCategory[0]", "oceans" },
                    { "/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/AssociationType", "crossReference" },
                    { "/MD_Metadata/MetadataStandard[0]/Title", "ISO-19115-3: Geographic Information - Metadata - XML schema implementation for fundamental concepts" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/Purpose", "newDataset" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/Scope", "featureCatalogue" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/Identifier/Date", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss") },
                    { "/ExchangeCatalogue/Contact/Organization", "International Hydrographic Organization" },
                    { "/ExchangeCatalogue/Contact/Address/AdministrativeArea", "4 quai Antoine 1er" },
                    { "/ExchangeCatalogue/Contact/Address/PostalCode", "B.P.445" },
                    { "/ExchangeCatalogue/Contact/Address/Country", "MONACO CEDEX" },
                    { "/ExchangeCatalogue/Contact/Phone/Number", "+377 93 10 81 00" },
                    { "/ExchangeCatalogue/Contact/Phone/NumberType", "voice" },
                    { "/ExchangeCatalogue/ExchangeCatalogueComment", "A conformant dataset may contain features associated with surface currents. The specific content is defined by the Feature Catalogue and the Application Schema." },
                    { "/ExchangeCatalogue/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Classification", "unclassified" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment", "A conformant dataset may contain features associated with surface currents. The specific content is defined by the Feature Catalogue and the Application Schema." },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Copyright", "true" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/DataProtection", "false" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/HorizontalDatumReference", "EPSG" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/HorizontalDatumValue", "4326" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/MetadataPointOfContact/Role", "owner" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/MetadataDateStamp", DateTime.Now.ToString("yyyy-MM-dd") },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/MetadataLanguage[0]", "English" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/NotForNavigation", "true" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/ProducingAgency/Role", "owner" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Purpose", "newDataset" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/NavigationPurpose[0]", "transit" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/TypeOfCurrentData", "3" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/VerticalDatum", "meanLowerLowWater" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/RevisionStatus", "new" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/DataType", "XML" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Name", "ISO 19115-3" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Version", "1" },
                    { "/horizontalCRS", "4326" },
                    { "/datasetDeliveryInterval", new DatasetDeliveryInterval() {Years = 1}.ToString() },
                    { "/depthTypeIndex", "2" },
                    { "/verticalCoordinateBase", "2" },
                    { "/surfaceCurrentDepth", "5.0" },
                    { "/SurfaceCurrent/commonPointRule", "4" },
                    { "/SurfaceCurrent/SurfaceCurrent_x/dataDynamicity", "5" }
                };
            }
            else
            {
                return new Dictionary<string, string>
                {
                    { "/MD_Metadata/Contact[0]/Role", "originator" },
                    { "/MD_Metadata/DateInfo[0]/Date", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")  },
                    { "/MD_Metadata/DateInfo[0]/DateType", "creation" },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Title", "Surface Current Data Product" },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Date/Date", DateTime.Now.ToString("yyyy-MM-dd") },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Date/DateType", "creation" },
                    { "/MD_Metadata/IdentificationInformation[0]/PointOfContact/Role", "owner" },
                    { "/MD_Metadata/IdentificationInformation[0]/TopicCategory[0]", "oceans" },
                    { "/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/AssociationType", "crossReference" },
                    { "/MD_Metadata/MetadataStandard[0]/Title", "ISO-19115-3: Geographic Information - Metadata - XML schema implementation for fundamental concepts" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/Purpose", "newDataset" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/Scope", "featureCatalogue" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/Identifier/Date", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss") },
                    { "/ExchangeCatalogue/Contact/Organization", "International Hydrographic Organization" },
                    { "/ExchangeCatalogue/Contact/Address/AdministrativeArea", "4 quai Antoine 1er" },
                    { "/ExchangeCatalogue/Contact/Address/PostalCode", "B.P.445" },
                    { "/ExchangeCatalogue/Contact/Address/Country", "MONACO CEDEX" },
                    { "/ExchangeCatalogue/Contact/Phone/Number", "+377 93 10 81 00" },
                    { "/ExchangeCatalogue/Contact/Phone/NumberType", "voice" },
                    { "/ExchangeCatalogue/ExchangeCatalogueComment", "A conformant dataset may contain features associated with surface currents. The specific content is defined by the Feature Catalogue and the Application Schema." },
                    { "/ExchangeCatalogue/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Classification", "unclassified" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment", "A conformant dataset may contain features associated with surface currents. The specific content is defined by the Feature Catalogue and the Application Schema." },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Copyright", "true" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/DataProtection", "false" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/HorizontalDatumReference", "EPSG" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/HorizontalDatumValue", "4326" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/MetadataPointOfContact/Role", "owner" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/MetadataDateStamp", DateTime.Now.ToString("yyyy-MM-dd") },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/MetadataLanguage[0]", "English" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/NotForNavigation", "true" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/ProducingAgency/Role", "owner" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Purpose", "newDataset" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/NavigationPurpose[0]", "transit" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/TypeOfCurrentData", "3" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/VerticalDatum", "meanLowerLowWater" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/RevisionStatus", "new" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/DataType", "XML" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Name", "ISO 19115-3" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Version", "1" },
                    { "/horizontalCRS", "4326" },
                    { "/datasetDeliveryInterval", new DatasetDeliveryInterval() {Years = 1}.ToString() },
                    { "/depthTypeIndex", "2" },
                    { "/verticalCoordinateBase", "2" },
                    { "/surfaceCurrentDepth", "5.0" },
                    { "/SurfaceCurrent/commonPointRule", "4" },
                    { "/SurfaceCurrent/SurfaceCurrent_x/dataDynamicity", "5" },
                    { "/SurfaceCurrent/SurfaceCurrent_x/Group_x/timeIntervalIndex", "1" }
                };
            }
        }

        #region Private Methods

        /// <summary>
        ///     Retrieves all stations from the XML data
        /// </summary>
        /// <param name="nodeList"></param>
        /// <returns></returns>
        private List<StationDataContainer> GetStations(XmlNodeList? nodeList)
        {
            if (nodeList == null)
            {
                throw new ArgumentNullException("nodeList");
            }

            _internalDataStore = Array.Empty<StationDataContainer>();

            var allTidalStationPoints = TidalStationPoints.AsEnumerable().Select(p => p.Value).ToArray();
            var tidalStationsCollection = new GeometryCollection(allTidalStationPoints);
            var stations = new List<StationDataContainer>();

            foreach (XmlNode node in nodeList)
            {
                if (node != null)
                {
                    var valueLine = node.InnerText;
                    var splittedValueLine = valueLine.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    if (splittedValueLine.Length == 5)
                    {
                        var latitude = double.Parse(splittedValueLine[1].Replace("N", "").Replace("S", "").Replace(" ", ""), new CultureInfo("en-US"));
                        var longitude = double.Parse(splittedValueLine[2].Replace("E", "").Replace("W", "").Replace(" ", ""), new CultureInfo("en-US"));

                        var newStation = new StationDataContainer()
                        {
                            Foid = $"{splittedValueLine[1].Trim()} ,{splittedValueLine[2].Trim()}",
                            Latitude = latitude,
                            Longitude = longitude,
                            Position = $"{latitude.ToString(new CultureInfo("en-US"))},{longitude.ToString(new CultureInfo("en-US"))}",
                            Name = $"{splittedValueLine[1]}-{splittedValueLine[2]}"
                        };

                        if (!UseCenterPoint && UseNearestTidalStation)
                        {
                            // generate point geometry for use in NetTopologySuite
                            var point = new NetTopologySuite.Geometries.Point(new Coordinate(newStation.Longitude, newStation.Latitude));

                            // now look for nearest tidal station in TidalStationPoints collection!
                            var distanceOp = new DistanceOp(point, tidalStationsCollection);
                            Coordinate[] nearestPoints = distanceOp.NearestPoints();
                            if (nearestPoints != null && nearestPoints.Length > 1)
                            {
                                // first item in array is self and second item is closest point to self
                                foreach (KeyValuePair<string, Geometry> tidalStationPoint in TidalStationPoints)
                                {
                                    if (((NetTopologySuite.Geometries.Point)tidalStationPoint.Value).X.AboutEquals(nearestPoints[1].X) &&
                                        ((NetTopologySuite.Geometries.Point)tidalStationPoint.Value).Y.AboutEquals(nearestPoints[1].Y))
                                    {
                                        newStation.NearestTidalStation = tidalStationPoint.Key;
                                        break;
                                    }
                                }
                            }

                            newStation.Name = newStation.NearestTidalStation;
                        }

                        stations.Add(newStation);
                    }
                }
            }

            _internalDataStore = stations.ToArray();
            return stations;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userDecidedObjectName"></param>
        /// <param name="metaDataInfo"></param>
        /// <param name="issueDateTime"></param>
        /// <param name="agency"></param>
        /// <param name="comment"></param>
        /// <param name="metadataAttributes"></param>
        /// <returns></returns>
        private Dictionary<string, string> FinalizeMetaDataAttributes(string userDecidedObjectName, string metaDataInfo, DateTime issueDateTime, string agency, string comment, Dictionary<string, string> metadataAttributes)
        {
            if (!System.String.IsNullOrEmpty(userDecidedObjectName))
            {
                if (!metadataAttributes.ContainsKey("/MD_Metadata/MetadataIdentifier/Description"))
                {
                    metadataAttributes.Add("/MD_Metadata/MetadataIdentifier/Description", $"S-111 ISO Metadata {userDecidedObjectName} dataset");
                }

                if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/ExchangeCatalogueDescription"))
                {
                    metadataAttributes.Add("/ExchangeCatalogue/ExchangeCatalogueDescription", $"S-111 {userDecidedObjectName} dataset");
                }

                if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/Description"))
                {
                    metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/Description", userDecidedObjectName);
                }

                if (!metadataAttributes.ContainsKey("/geographicIdentifier"))
                {
                    metadataAttributes.Add("/geographicIdentifier", userDecidedObjectName);
                }
            }

            if (!System.String.IsNullOrEmpty(metaDataInfo))
            {
                if (!metadataAttributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Abstract"))
                {
                    metadataAttributes.Add("/MD_Metadata/IdentificationInformation[0]/Abstract", metaDataInfo);
                }

                if (!metadataAttributes.ContainsKey("/SurfaceCurrent/methodCurrentsProduct"))
                {
                    metadataAttributes.Add("/SurfaceCurrent/methodCurrentsProduct", metaDataInfo);
                }
            }

            if (issueDateTime != DateTime.MinValue)
            {
                if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/IssueDate"))
                {
                    metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/IssueDate", issueDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ"));
                }

                if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/IssueDate"))
                {
                    metadataAttributes.Add("/ExchangeCatalogue/SupportFileDiscoveryMetadata/IssueDate", issueDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ"));
                }

                if (!metadataAttributes.ContainsKey("/issueTime"))
                {
                    metadataAttributes.Add("/issueTime", issueDateTime.ToString("HH:mm:ssZ"));
                }

                if (!metadataAttributes.ContainsKey("/issueDate"))
                {
                    metadataAttributes.Add("/issueDate", issueDateTime.ToString("yyyy-MM-dd"));
                }
            }

            if (!System.String.IsNullOrEmpty(comment))
            {
                if (metadataAttributes.ContainsKey("/ExchangeCatalogue/ExchangeCatalogueComment"))
                {
                    metadataAttributes.Remove("/ExchangeCatalogue/ExchangeCatalogueComment");
                }
                metadataAttributes.Add("/ExchangeCatalogue/ExchangeCatalogueComment", comment);

                if (metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment"))
                {
                    metadataAttributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment");
                }
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment", comment);
            }

            return metadataAttributes;
        }

        #endregion
    }
}
