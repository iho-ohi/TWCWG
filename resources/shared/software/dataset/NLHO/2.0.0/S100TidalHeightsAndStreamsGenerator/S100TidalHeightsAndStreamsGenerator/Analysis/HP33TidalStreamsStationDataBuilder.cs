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
    ///     This is a sample implementation for use with data stored in CarisHPD and HP33 data. The Caris HPD data is exported using the custom HSB API in use
    ///     at the NLHO. The internal format in this class represents that data. However it is possible by using an XML XSLT to transform the data into this
    ///     specific format. The XSLT is not part of this project and should be created by the user. The XML data is assumed to be in a specific format. There
    ///     is a sample XSLT that shows the expected format.
    ///     
    ///     Take note that this builder is completely different from the grid oriented Builders. It's oriented towards tidal stations and is only used to export
    ///     DCF1 or DCF8 type of datasets.
    /// 
    ///     Since this builder is agnostic towards either DCF1 or DCF8. One should specify which data coding format to use. Specify that before using Process()!!!
    /// </summary>
    public class HP33TidalStreamsStationDataBuilder : TidalStreamsStationDataBuilderBase
    {
        private StationDataContainer[] _internalDataStore = Array.Empty<StationDataContainer>();
        private DataCodingFormat _dataCodingFormat = DataCodingFormat.DCF1 | DataCodingFormat.DCF8;

        #region Properties

        /// <summary>
        /// 
        /// </summary>
        public override DataCodingFormat DataCodingFormat
        {
            get { return _dataCodingFormat; }
            set { _dataCodingFormat = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ProductType ProductType => ProductType.S111;

        /// <summary>
        /// 
        /// </summary>
        public override bool IsGrid => false;

        /// <summary>
        /// 
        /// </summary>
        public override bool IsRegular => false;

        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string, Geometry> TidalStationPoints { get; set; } = new();

        /// <summary>
        ///     True if XML data is valid
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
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

                        XmlNodeList? min6ValueNodes = _xmlDataList[0].SelectNodes(@"//gml:featureMember/nlho:Min6[CODE='Ts_Feb']", nsManager);
                        return min6ValueNodes != null && min6ValueNodes.Count > 0;
                    }
                    catch (Exception) 
                    {
                        // ignore error, just return false
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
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
            }
        }
                
        /// <summary>
        ///     Initializes the builder
        /// </summary>
        /// <param name="streamXmlName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string inputFileName, string xmlTemplateName)
        {
            if (!String.IsNullOrEmpty(XmlTransformFileName))
            {
                var transformedXml = TransformInputDocument(inputFileName);
                if (String.IsNullOrEmpty(transformedXml))
                {
                    throw new InvalidOperationException("Unable to transform the input XML file. Please check the transformation file and the input XML file.");
                }

                var newXmlDoc = new XmlDocument();
                newXmlDoc.LoadXml(transformedXml);
                if (_xmlDataList.Count == 0 || _xmlDataList.FirstOrDefault(q => q.BaseURI == newXmlDoc.BaseURI) == null)
                {
                    _xmlDataList.Add(newXmlDoc);
                }
            }
            else
            {
                var newXmlDoc = new XmlFileReader().Read(inputFileName);
                if (_xmlDataList.Count == 0 || _xmlDataList.FirstOrDefault(q => q.BaseURI == newXmlDoc.BaseURI) == null)
                {
                    _xmlDataList.Add(newXmlDoc);
                }
            }

            // future expansion should read available tidal stations from streams data in the Base layer. Currently this is however retrieved from a separate XML file!

            var positionsFullName = @$"{Hp33DataPath}\tidalstations_positions.xml";
            if (!File.Exists(positionsFullName))
            {
                positionsFullName = @$"{Hp33DataPath}\..\tidalstations_positions.xml";
            }

            if (File.Exists(positionsFullName))
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.Load(positionsFullName);

                var nsManager = new XmlNamespaceManager(_xmlDataList[0].NameTable);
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
                        if (positionNode != null && !TidalStationPoints.ContainsKey(name))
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

            if (!String.IsNullOrEmpty(xmlTemplateName))
            {
                _templateXmlDocument = new XmlDocument();
                if (xmlTemplateName.Contains(':'))
                {
                    _templateXmlDocument.Load(xmlTemplateName);
                }
                else
                {
                    _templateXmlDocument.Load($@"NetCDF_Config\{xmlTemplateName}");
                }
            }
        }

        /// <summary>
        ///     Analyzes the given stations by calling the individual station analyzer and returns the result
        /// </summary>
        /// <param name="instances"></param>
        public override StationDataContainer[] Analyze(StationDataContainer[] instances)
        {
            foreach(StationDataContainer station in instances)
            {
                station.Analyze();
            }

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

            foreach(StationDataContainer station in instances)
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
            if (_xmlDataList.Count == 0)
            {
                throw new NotImplementedException("XML data not initialized!");
            }

            _internalDataStore = Array.Empty<StationDataContainer>();

            /*
             * Based on the MIN6 values extract all unique positions and use them as being the main identifier for the stations collection
             */

            var nsManager = new XmlNamespaceManager(_xmlDataList[0].NameTable);
            nsManager.AddNamespace("nlho", "http://www.hydro.nl/gml");
            nsManager.AddNamespace("gml", "http://www.opengis.net/gml");

            XmlNodeList? min6ValueNodes = _xmlDataList[0].SelectNodes(@"//gml:featureMember/nlho:Min6[CODE='Ts_Feb']", nsManager);
            var probableStations = new List<StationDataContainer>();
            if (min6ValueNodes != null)
            {
                probableStations = GetStations(min6ValueNodes); // using the -6 hourly value and the FOID associated with it, generate a list of stations
            }

            var extremesAnalyzers = new Dictionary<string, TidalExtremesAnalyser>();
            var definitiveStationsList = new List<StationDataContainer>();
            foreach (StationDataContainer station in probableStations)
            {
                TidalExtremesAnalyser? extremesAnalyzer = null; // cache for performance reasons
                if (extremesAnalyzers.ContainsKey(station.NearestTidalStation))
                {
                    extremesAnalyzer = extremesAnalyzers[station.NearestTidalStation];
                }
                else
                {
                    if (Directory.Exists(Hp33DataPath))
                    {
                        // now load the high and low tides from the HP33D data
                        XmlDocument extremesXmlDocument = new();
                        string[] extremesFileName = Directory.GetFiles(Hp33DataPath, station.NearestTidalStation + "*");
                        if (extremesFileName != null && extremesFileName.Length > 0)
                        {
                            extremesXmlDocument.Load(extremesFileName[0]); // there should only be 1 file!

                            extremesAnalyzer = new TidalExtremesAnalyser();
                            extremesAnalyzer.Parse(extremesXmlDocument);
                            extremesAnalyzers.Add(station.NearestTidalStation, extremesAnalyzer);
                        }
                    }
                }

                if (extremesAnalyzer != null)
                {
                    var streamsAnalyzer = new HP33TidalStreamsAnalyzer();
                    TidalEntity[] tidalStreams = streamsAnalyzer.Parse(station, _xmlDataList[0]);

                    station.UseHighWater = extremesAnalyzer.UseHighWaterTimeStamp; // checks if time series must be calculated from the low or high water mark
                    station.TidalStreams = Array.ConvertAll<TidalEntity, TidalStream>(tidalStreams, t => t as TidalStream); // coming from the input XML
                    station.TidalExtremes = Array.ConvertAll<TidalEntity, TidalExtreme>(extremesAnalyzer.TidalExtremes, t => t as TidalExtreme); // coming from the HP33D XML data
                }

                if (station.TidalStreams.Length == 13) // input XML file should contain 13 (hourly) data values 
                {
                    definitiveStationsList.Add(station);
                }
                else // if not station is skipped and a warning is generated
                {
                    Console.WriteLine($"WARNING: insufficient data for FOID '{station.Foid}' ({station.TidalStreams.Length}/13) ..");
                }
            }

            _internalDataStore = definitiveStationsList.ToArray();

            return _internalDataStore;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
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
        ///     Since this builder is agnostic towards either DCF1 or DCF8 one should specify which data coding format to use. Specify that before using Process()!!!
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="userDecidedObjectName"></param>
        /// <param name="region"></param>
        /// <param name="producerCode"></param>
        /// <param name="agency"></param>
        /// <param name="comment"></param>
        /// <param name="metadataAttributes"></param>
        /// <returns></returns>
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
                ((S111_DCF1_MonthlyProductWriter) h5S111Product).Progress += delegate { Console.Write("#"); };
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
                        ExportFeatureCatalog = ExportFeatureCatalog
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
            _internalDataStore = Array.Empty<StationDataContainer>();

            if (nodeList == null)
            {
                throw new ArgumentNullException(nameof(nodeList));
            }

            if (_xmlDataList.Count == 0)
            {
                throw new ArgumentNullException("XML data not initialized!");
            }

            var stations = new List<StationDataContainer>();

            var nsManager = new XmlNamespaceManager(_xmlDataList[0].NameTable);
            nsManager.AddNamespace("nlho", "http://www.hydro.nl/gml");
            nsManager.AddNamespace("gml", "http://www.opengis.net/gml");

            var allTidalStationPoints = TidalStationPoints.AsEnumerable().Select(p => p.Value).ToArray();
            var tidalStationsCollection = new GeometryCollection(allTidalStationPoints);

            // start by using all -6 hourly node list and store each FOID as a station
            foreach (XmlNode node in nodeList)
            {
                if (node != null && node.Attributes != null)
                {
                    string foid = node.Attributes["foid"]?.Value.ToString() ?? string.Empty;
                    if (String.IsNullOrEmpty(foid)) // use either the attribute foid or fid to identify stations in the input XML
                    {
                        foid = node.Attributes["fid"]?.Value.ToString() ?? string.Empty;
                    }

                    if (foid != null && !stations.Exists(s => s.Foid == foid))
                    {
                        string objnam = string.Empty;
                        var objnamNode = node.SelectSingleNode("OBJNAM", nsManager);
                        if (objnamNode != null)
                        {
                            objnam = objnamNode.InnerText;
                        }

                        var newStation = new StationDataContainer
                        {
                            Foid = foid,
                            Name = objnam,
                            NearestTidalStation = objnam // OBJNAM has to match the name as it exists in the HP33D data. Default use the name in the input as its nearest tidal station
                        };

                        var positionNode = node.SelectSingleNode("GEOM/gml:Point/gml:pos", nsManager);
                        if (positionNode != null && positionNode.HasChildNodes)
                        {
                            newStation.Position = positionNode.FirstChild?.InnerText.ToString() ?? "";

                            string[] positionItems = newStation.Position.Split(new string[] { " ", "," }, StringSplitOptions.RemoveEmptyEntries);
                            if (double.TryParse(positionItems[0] ?? "", positionItems[0].Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), out double longitude))
                            {
                                newStation.Longitude = longitude;
                            }

                            if (double.TryParse(positionItems[1] ?? "", positionItems[1].Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), out double latitude))
                            {
                                newStation.Latitude = latitude;
                            }

                            // this part is only used when you want to use the nearest tidal station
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
            }

            string nearestTidalStationName = "";
            if (String.IsNullOrEmpty(CustomReferenceTidalStation) && UseCenterPoint && stations.Any())
            {
                Geometry? boundary = GetBoundingBox(stations.ToArray());
                if (boundary != null)
                {
                    NetTopologySuite.Geometries.Point centroid = boundary.Centroid;

                    // now look for nearest tidal station in TidalStation Points collection!
                    var distanceOp = new DistanceOp(centroid, tidalStationsCollection);
                    Coordinate[] nearestPoints = distanceOp.NearestPoints();

                    if (nearestPoints != null && nearestPoints.Length > 1)
                    {
                        // first item in array is self and second item is closest point to self
                        foreach (KeyValuePair<string, Geometry> tidalStationPoint in TidalStationPoints)
                        {
                            if (((NetTopologySuite.Geometries.Point)tidalStationPoint.Value).X.AboutEquals(nearestPoints[1].X) &&
                                ((NetTopologySuite.Geometries.Point)tidalStationPoint.Value).Y.AboutEquals(nearestPoints[1].Y))
                            {
                                nearestTidalStationName = tidalStationPoint.Key;
                                break;
                            }
                        }
                    }
                }
            }
            else if (!String.IsNullOrEmpty(CustomReferenceTidalStation) && !UseInternalTidalStation)
            {
                nearestTidalStationName = CustomReferenceTidalStation; // if custom referenced Tidal Station is specified, use that name
            }

            if (!String.IsNullOrEmpty(nearestTidalStationName))
            {
                foreach (var station in stations)
                {
                    station.NearestTidalStation = nearestTidalStationName;
                    station.Name = nearestTidalStationName;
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
