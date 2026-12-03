using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Conversion;
using S100TidalHeightsAndStreamsGenerator.Importers;
using S100TidalHeightsAndStreamsGenerator.MetaData;
using S100TidalHeightsAndStreamsGenerator.Products;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    /// <summary>
    ///     1D is an indication of the amount of data dimensions, not of the total number of dimensions. The total number of dimensions in this case is 2, i.e. time and separation value (height)
    /// </summary>
    public class RegularGrid1DWaterLevelDataBuilder : WaterLevelGridDataBuilderBase
    {
        private WaterLevelDataContainer[] _internalDataStore = Array.Empty<WaterLevelDataContainer>();
        private DataCodingFormat _dataCodingFormat = DataCodingFormat.DCF2;

        #region Properties

        public override DataCodingFormat DataCodingFormat
        {
            get { return _dataCodingFormat; }
            set { _dataCodingFormat = value; }
        }
        public override ProductType ProductType => ProductType.S104;
        public override bool IsGrid => true;
        public override bool IsRegular => true;
        public override float NO_DATA { get; set; } = -9999f;
        public override float WaterLevelThreshold { get; set; }
        public override double X_MULT_FACTOR { get; set; } = 2.0; // for condensing the resulting grid at x dimension
        public override double Y_MULT_FACTOR { get; set; } = 2.0; // for condensing the resulting grid at y dimension
        public override int InterpolationRetries { get; set; } = 1;
        public override InterpolationType InterpolationMethod { get; set; }
        public override short InterpolationDistance { get; set; } = 2;
        public override int VerticalCS { get; set; } = 6499;

        /// <summary>
        ///     True if XML data is valid
        /// </summary>
        /// <param name="doc"></param>
        /// <returns></returns>
        public override bool IsValidXml => false; // not implemented

        #endregion

        /// <summary>
        ///     Analyzes the water level data and assigns trends
        /// </summary>
        /// <param name="instances"></param>
        /// <returns>WaterLevelDataContainer[]</returns>
        public override WaterLevelDataContainer[] Analyze(WaterLevelDataContainer[] instances)
        {
            Geometry? boundingBox = GetBoundingBox(instances);
            if (boundingBox == null || boundingBox.Coordinates == null || boundingBox.Coordinates.Length == 0)
            {
                return instances;
            }

            var minX = boundingBox.Coordinates.Min().X;
            var minY = boundingBox.Coordinates.Min().Y;
            var maxX = boundingBox.Coordinates.Max().X;
            var maxY = boundingBox.Coordinates.Max().Y;

            var points = new List<Point>();
            for (int i = 0; i < instances[0].LinearData.Count; i++)
            {
                var point = new NetTopologySuite.Geometries.Point(new Coordinate(instances[0].LinearData[i].Longitude, instances[0].LinearData[i].Latitude));
                points.Add(point);
            }
            points.Sort(delegate (Point p1, Point p2)
            {
                if (p1 == null || p2 == null) return 0;

                if (p1.X.AboutEquals(p2.X))
                {
                    return p1.Y.CompareTo(p2.Y);
                }

                return p1.X.CompareTo(p2.X);
            });

            if (instances[0].LinearData.Count > 0)
            {
                // first, based off of the first position find the nearest points to it and create the avg distance in lat/lon 
                double sumLatDistance = 0;
                double sumLonDistance = 0;
                var previousRow = new List<double>();
                int newRowPos = -1;
                for (int i = 1; i < points.Count; i++)
                {
                    if (points[i].Y >= points[i - 1].Y)
                    {
                        sumLatDistance += Math.Abs(points[i].Y) - Math.Abs(points[i - 1].Y);
                        previousRow.Add(points[i].X);
                    }
                    else
                    {
                        newRowPos = i;
                        break;
                    }
                }

                for (int i = 0; i < previousRow.Count; i++)
                {
                    sumLonDistance += Math.Abs(previousRow[i]) - Math.Abs(points[newRowPos + i].X);
                }
                points.Clear(); // clear the points list as we don't need it anymore

                double stepY = (sumLatDistance / previousRow.Count) * Y_MULT_FACTOR;
                double stepX = (sumLonDistance / previousRow.Count) * X_MULT_FACTOR;

                // create a grid based on the step sizes
                var sizeY = (int)Math.Floor((maxY - minY) / stepY) + 1;
                var sizeX = (int)Math.Floor((maxX - minX) / stepX) + 1;

                var mslConverter = new MSLConverter() { NO_DATA = NO_DATA };
                float[,] latConversionMatrix = mslConverter.GetConversionMatrix(sizeX, sizeY, minX, minY, maxX, maxY, stepX, stepY);

                var containers = new List<WaterLevelDataContainer>();
                foreach (List<WaterLevelDataItem>? waterLevelDataItems in instances.Select(ti => ti.LinearData))
                {
                    if (waterLevelDataItems != null && waterLevelDataItems.Count > 0)
                    {
                        WaterLevelDataItem[,] grid = 
                            GridExtensions.CreateAndFillGrid<WaterLevelDataItem>(sizeX, sizeY, minX, minY, stepX, stepY, waterLevelDataItems[0].TimeStamp, NO_DATA, NO_DATA, NO_DATA);

                        // fill the grid with the values
                        for (int i = 0; i < waterLevelDataItems.Count; i++)
                        {
                            var indexes = GridExtensions.GetGridCell(waterLevelDataItems[i].Latitude, waterLevelDataItems[i].Longitude, minY, minX, maxY, maxX, stepY, stepX);
                            grid[indexes.y, indexes.x] = new WaterLevelDataItem()
                            {
                                TimeStamp = waterLevelDataItems[i].TimeStamp,
                                Longitude = waterLevelDataItems[i].Longitude,
                                Latitude = waterLevelDataItems[i].Latitude,
                                LonSpacing = stepX,
                                LatSpacing = stepY,
                                Height = IsMSL 
                                    ? latConversionMatrix[indexes.y, indexes.x].AboutEquals(NO_DATA) || waterLevelDataItems[i].Height.AboutEquals(NO_DATA) 
                                        ? NO_DATA                                        
                                        : waterLevelDataItems[i].Height - latConversionMatrix[indexes.y, indexes.x]
                                    : waterLevelDataItems[i].Height
                            };
                        }

                        containers.Add(new WaterLevelDataContainer
                        {
                            Id = waterLevelDataItems[0].TimeStamp.Ticks,
                            Grid2DData = grid
                        });
                    }
                }
                instances = containers.ToArray();

                if (FilterBoundary == null && IsMSL && mslConverter.Boundary != null) // if MSL and no custom boundary is set, clip to the MSL boundary
                {
                    instances = CropToBoundary(instances, mslConverter.Boundary);
                }
                else if (FilterBoundary != null) // optionally clip to a custom boundary
                {
                    instances = CropToBoundary(instances, FilterBoundary);
                }

                int totalDeltas = 0;
                double sumHeightDelta = 0.0;
                for (int timeInstanceId = 1; timeInstanceId < instances.Length; timeInstanceId++)
                {
                    for (int y = 0; y < instances[timeInstanceId].Grid2DData.GetLength(0); y++) // latitudes
                    {
                        for (int x = 0; x < instances[timeInstanceId].Grid2DData.GetLength(1); x++) // longitudes
                        {
                            if (!instances[timeInstanceId].Grid2DData[y, x].Height.AboutEquals(NO_DATA) &&
                                !instances[timeInstanceId - 1].Grid2DData[y, x].Height.AboutEquals(NO_DATA))
                            {
                                double delta = Math.Abs(instances[timeInstanceId].Grid2DData[y, x].Height - instances[timeInstanceId - 1].Grid2DData[y, x].Height);

                                sumHeightDelta += delta;
                                totalDeltas++;
                            }
                        }
                    }
                }

                WaterLevelThreshold = (float)(sumHeightDelta / totalDeltas) * 0.5f;

                for (int timeInstanceId = 1; timeInstanceId < instances.Length; timeInstanceId++)
                {
                    for (int y = 0; y < instances[timeInstanceId].Grid2DData.GetLength(0); y++) // latitudes
                    {
                        for (int x = 0; x < instances[timeInstanceId].Grid2DData.GetLength(1); x++) // longitudes
                        {
                            if (instances[timeInstanceId].Grid2DData[y, x].Height.AboutEquals(NO_DATA) ||
                                instances[timeInstanceId - 1].Grid2DData[y, x].Height.AboutEquals(NO_DATA))
                            {
                                instances[timeInstanceId].Grid2DData[y, x].Trend = 0; // missing value
                            }
                            else
                            {
                                double delta = instances[timeInstanceId].Grid2DData[y, x].Height - instances[timeInstanceId - 1].Grid2DData[y, x].Height;

                                if (Math.Abs(delta) < WaterLevelThreshold)
                                {
                                    instances[timeInstanceId].Grid2DData[y, x].Trend = WaterLevelTrend.steady;
                                }
                                else
                                {
                                    if (delta < 0)
                                    {
                                        instances[timeInstanceId].Grid2DData[y, x].Trend = WaterLevelTrend.decreasing; // decreasing
                                    }
                                    else if (delta > 0)
                                    {
                                        instances[timeInstanceId].Grid2DData[y, x].Trend = WaterLevelTrend.increasing; // increasing
                                    }
                                    else
                                    {
                                        instances[timeInstanceId].Grid2DData[y, x].Trend = WaterLevelTrend.steady; // steady
                                    }
                                }
                            }
                        }
                    }
                }

                _internalDataStore = instances;
            }

            return _internalDataStore;
        }

        /// <summary>
        ///     Method regrids the input datagrids based on a target-x and -y size and interpolation type
        /// </summary>
        /// <param name="instances"></param>
        /// <param name="sizeX"></param>
        /// <param name="sizeY"></param>
        /// <param name="interpolationType"></param>
        /// <returns></returns>
        public override WaterLevelDataContainer[] ReGrid(WaterLevelDataContainer[] instances, int sizeX, int sizeY, double lowerX, double lowerY, double upperX, double upperY, InterpolationType interpolationType)
        {
            return instances; // no implementation yet
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public override WaterLevelDataContainer[] RoundValues(WaterLevelDataContainer[] instances)
        {
            foreach (WaterLevelDataContainer timeInstance in instances)
            {
                if (timeInstance.Grid2DData != null && timeInstance.Grid2DData.Length > 0)
                {
                    foreach (WaterLevelDataItem gridItem in timeInstance.Grid2DData)
                    {
                        gridItem.Height = (float)Math.Round(gridItem.Height, 2);
                    }
                }

                if (timeInstance.LinearData != null && timeInstance.LinearData.Count > 0)
                {
                    foreach (WaterLevelDataItem dataItem in timeInstance.LinearData)
                    {
                        dataItem.Height = (float)Math.Round(dataItem.Height, 2);
                    }
                }
            }

            _internalDataStore = instances;
            return _internalDataStore;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override Geometry? GetBoundingBox()
        {
            return GetBoundingBox(_internalDataStore, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public override Geometry? GetBoundingBox(WaterLevelDataContainer[] instances, bool noBuffer = false)
        {
            List<NetTopologySuite.Geometries.Point> points = new();

            if (instances.Length == 0)
            {
                return null;
            }

            int timeInstance = 0;
            if (instances[timeInstance].Grid2DData != null && instances[timeInstance].Grid2DData.Length > 0)
            {
                int i = 0;
                for (int y = 0; y < instances[i].Grid2DData.GetLength(0); y++) // latitudes
                {
                    for (int x = 0; x < instances[i].Grid2DData.GetLength(1); x++) // longitudes
                    {
                        if (instances[i].Grid2DData[y, x] != null)
                        {
                            var point = new NetTopologySuite.Geometries.Point(new Coordinate(instances[i].Grid2DData[y, x].Longitude, instances[i].Grid2DData[y, x].Latitude));
                            points.Add(point);
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < instances[timeInstance].LinearData.Count; i++) // linear data
                {
                    if (instances[timeInstance].LinearData[i] != null)
                    {
                        var point = new NetTopologySuite.Geometries.Point(new Coordinate(instances[timeInstance].LinearData[i].Longitude, instances[timeInstance].LinearData[i].Latitude));
                        points.Add(point);
                    }
                }
            }

            var pointCollection = new GeometryCollection(points.ToArray());
            if (points.Count > 1)
            {
                if (noBuffer)
                {
                    return pointCollection.Envelope.Boundary;
                }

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
        /// <param name="instances"></param>
        /// <returns></returns>
        public override Geometry? GetBoundingBox(Dictionary<long, WaterLevelDataItem[,]> instances)
        {
            List<NetTopologySuite.Geometries.Point> points = new();

            if (instances.Count == 0)
            {
                return null;
            }

            foreach (WaterLevelDataItem[,]? timeInstanceValue in instances.Select(ti => ti.Value))
            {
                for (int y = 0; y < timeInstanceValue.GetLength(0); y++)
                {
                    for (int x = 0; x < timeInstanceValue.GetLength(1); x++)
                    {
                        if (timeInstanceValue[y, x] != null)
                        {
                            var point = new NetTopologySuite.Geometries.Point(new Coordinate(timeInstanceValue[y, x].Longitude, timeInstanceValue[y, x].Latitude));
                            points.Add(point);
                        }
                    }
                }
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
        ///     Initializes the builder
        /// </summary>
        /// <param name="inputFileName"></param>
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
        ///     Initializes the builder
        /// </summary>
        /// <param name="inputFileName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string inputFileName, string xmlTemplateName)
        {
            Initialize(xmlTemplateName);

            if (inputFileName.ToUpper().Contains(".NC"))
            {
                DataImporter ??= new RegularGrid1DWaterLevelCdfDataImporter();
                ((CdfWaterLevelImporterBase)DataImporter).CdfTemplateXmlDocument = _templateXmlDocument;
                ((CdfWaterLevelImporterBase)DataImporter).AddFile(inputFileName);
            }
        }

        /// <summary>
        ///     General method for parsing the data 
        /// </summary>
        /// <returns></returns>
        public override WaterLevelDataContainer[] ParseData()
        {
            if (DataImporter != null)
            {
                DataImporter.NO_DATA = NO_DATA;
                DataImporter.CoordinateConverter = CoordinateConverter;
                DataImporter.MetaDataValues = MetaDataValues;
                //DataImporter.Hp33DataPath = Hp33DataPath;
                //DataImporter.InputIsRelativeTimeSeries = InputIsRelativeTimeSeries;
                //DataImporter.IsFlowSpeedInKnots = IsFlowSpeedInKnots;
                DataImporter.StartTimeDataSeries = StartTimeDataSeries;
                DataImporter.EndTimeDataSeries = EndTimeDataSeries;
                DataImporter.WriteDebugGMLFile = WriteDebugGMLFile;
                _internalDataStore = DataImporter.ParseData();
                return _internalDataStore;
            }

            return Array.Empty<WaterLevelDataContainer>();  
        }

        /// <summary>
        ///     Returns a array of strings detailing the various specifics of the builder
        /// </summary>
        /// <returns>array of requirements</returns>
        public override string[] Requirements()
        {
            var requiredVariables = new List<string>
            {
                "type:cdf", // element 0 describes the type of data
                "input:linear",
                "output:regular",
                "subtype:waterlevelgrid",
                "timeseries:absolute"
            };

            requiredVariables.AddRange(base.Requirements());
            return requiredVariables.ToArray();
        }

        /// <summary>
        ///     General start of the Builder that analyses the data and outputs it to the specific product. Process describes a general workflow for analysing and writing the input data. 
        ///     It's certainly possible to use the seperate methods of the Builder and develop ones own workflow. For example a workflow where you start to analyse the data and then 
        ///     incrementally use regridding to create the final output grid. This is not covered by this Process() method but certainly could be developed from the underlying methods.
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

            var metaDataInfo = System.String.Empty;
            if (MetaDataValues.Count > 0)
            {
                metaDataInfo = MetaDataValues.Aggregate("", (current, item) => current + ("[" + item.Key + ", " + item.Value + "] "));
            }

            var issueDateTime = DateTime.Now;
            metadataAttributes = FinalizeMetaDataAttributes(userDecidedObjectName, metaDataInfo, issueDateTime, agency, comment, metadataAttributes);
            if (FilterBoundary != null)
            {
                metadataAttributes = InjectBoundingBoxInMetaDataAttributes(metadataAttributes, FilterBoundary);
            }

            _internalDataStore = Analyze(_internalDataStore);
            Console.WriteLine($"Analyzed and generated {_internalDataStore.Length.ToString()} stream datapoint{(_internalDataStore.Length == 1 ? "" : "s")} ..");

            if (Rounding)
            {
                Console.WriteLine($"Rounding values ..");
                _internalDataStore = RoundValues(_internalDataStore);
            }

            Console.WriteLine($"Analyzed and generated {_internalDataStore.Length.ToString()} waterlevel datapoint{(_internalDataStore.Length == 1 ? "" : "s")} ..");
            
            var dataContainer = new DataContainer<WaterLevelDataContainer>
            {
                Data = _internalDataStore,
                MetadataAttributes = metadataAttributes
            };

            var h5S104Product = new S104_DCF2_ProductWriter()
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
            h5S104Product.Progress += delegate { Console.Write("#"); };

            try
            {
                h5S104Product.CreateProductFromTemplate();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Console.WriteLine("\nReady.");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override Dictionary<string, string> GetDefaultMetaDataAttributes()
        {
            return new Dictionary<string, string>()
                {
                    { "/MD_Metadata/Contact[0]/Role", "originator" },
                    { "/MD_Metadata/DateInfo[0]/Date", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")  },
                    { "/MD_Metadata/DateInfo[0]/DateType", "creation" },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Title", "Water Level Heights Product" },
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
                    { "/ExchangeCatalogue/ExchangeCatalogueComment", "A conformant dataset may contain features associated with water levels. The specific content is defined by the Feature Catalogue and the Application Schema." },
                    { "/ExchangeCatalogue/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Classification", "unclassified" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment", "A conformant dataset may contain features associated with water levels. The specific content is defined by the Feature Catalogue and the Application Schema." },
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
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/RevisionStatus", "new" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/DataType", "XML" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Name", "ISO 19115-3" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Version", "1" },
                    { "/horizontalCRS", "4326" },
                    { "/datasetDeliveryInterval", new DatasetDeliveryInterval() {Years = 1}.ToString() },
                    { "/verticalCS", VerticalCS.ToString() },
                    { "/verticalCoordinateBase", "2" },
                    { "/verticalDatumReference", "1" },
                    { "/verticalDatum", "23"},
                    { "/WaterLevel/commonPointRule", "4" },
                    { "/WaterLevel/sequencingRule.type", "1" },
                    { "/WaterLevel/sequencingRule.scanDirection", "longitude,latitude" },
                    { "/WaterLevel/interpolationType", "1" },
                    { "/WaterLevel/WaterLevel_x/dataDynamicity", "5" }
                };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userDecidedObjectName"></param>
        /// <param name="metaDataInfo"></param>
        /// <param name="issueDateTime"></param>
        /// <param name="metadataAttributes"></param>
        /// <returns></returns>
        private Dictionary<string, string> FinalizeMetaDataAttributes(string userDecidedObjectName, string metaDataInfo, DateTime issueDateTime, string agency, string comment, Dictionary<string, string> metadataAttributes)
        {
            if (!System.String.IsNullOrEmpty(userDecidedObjectName))
            {
                if (!metadataAttributes.ContainsKey("/MD_Metadata/MetadataIdentifier/Description"))
                {
                    metadataAttributes.Add("/MD_Metadata/MetadataIdentifier/Description", $"S-104 ISO Metadata {userDecidedObjectName} dataset");
                }

                if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/ExchangeCatalogueDescription"))
                {
                    metadataAttributes.Add("/ExchangeCatalogue/ExchangeCatalogueDescription", $"S-104 {userDecidedObjectName} dataset");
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

                if (!metadataAttributes.ContainsKey("/WaterLevel/methodWaterLevelProduct"))
                {
                    metadataAttributes.Add("/WaterLevel/methodWaterLevelProduct", metaDataInfo);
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
    }
}
