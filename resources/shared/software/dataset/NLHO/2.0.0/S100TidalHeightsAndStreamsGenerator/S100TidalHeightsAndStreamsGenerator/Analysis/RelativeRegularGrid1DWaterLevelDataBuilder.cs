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
    public class RelativeRegularGrid1DWaterLevelDataBuilder : WaterLevelGridDataBuilderBase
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

            var lowerX = boundingBox.Coordinates.Min()?.X ?? -1f;
            var lowerY = boundingBox.Coordinates.Min()?.Y ?? -1f;
            var upperX = boundingBox.Coordinates.Max()?.X ?? -1f;
            var upperY = boundingBox.Coordinates.Max()?.Y ?? -1f;

            if (lowerX.AboutEquals(-1f) || lowerY.AboutEquals(-1f) || upperX.AboutEquals(-1f) || upperY.AboutEquals(-1f))
            {
                return instances;
            }

            if (instances[0].PointCloud.Count == 0)
            {
                return instances;
            }

            var averageDistance = SpacingCalculator.AverageNearestNeighborSpacingComponents(instances[0].PointCloud);
            double stepY = averageDistance.AverageLatDistance * Y_MULT_FACTOR;
            double stepX = averageDistance.AverageLonDistance * X_MULT_FACTOR;

            // create a grid based on the step sizes
            var sizeY = (int)Math.Floor((upperY - lowerY) / stepY) + 1;
            var sizeX = (int)Math.Floor((upperX - lowerX) / stepX) + 1;

            var mslConverter = new MSLConverter() { NO_DATA = NO_DATA };
            float[,] latConversionMatrix = mslConverter.GetConversionMatrix(sizeX, sizeY, lowerX, lowerY, upperX, upperY, stepX, stepY);

            var containers = new List<WaterLevelDataContainer>();
            bool firstContainerSet = true;
            foreach (WaterLevelDataContainer timeInstance in instances)
            {
                var waterLevelDataItems = timeInstance.LinearData;
                if (waterLevelDataItems != null && waterLevelDataItems.Count > 0)
                {
                    WaterLevelDataItem[,] grid =
                        GridExtensions.CreateAndFillGrid<WaterLevelDataItem>(sizeX, sizeY, lowerX, lowerY, stepX, stepY, waterLevelDataItems[0].TimeStamp, NO_DATA, NO_DATA, NO_DATA);

                    // fill the grid with the values
                    for (int i = 0; i < waterLevelDataItems.Count; i++)
                    {
                        var indexes = GridExtensions.GetGridCell(waterLevelDataItems[i].Latitude, waterLevelDataItems[i].Longitude, lowerY, lowerX, upperY, upperX, stepY, stepX);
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

                    WaterLevelDataContainer container = new()
                    {
                        Id = waterLevelDataItems[0].TimeStamp.Ticks,
                        Grid2DData = grid,
                        Grid2DataTempFilePath = timeInstance.Grid2DataTempFilePath,
                        TimeSeriesIsRelative = timeInstance.TimeSeriesIsRelative,
                        ReferenceTimePoints = timeInstance.ReferenceTimePoints,
                        StartDate = timeInstance.StartDate,
                        EndDate = timeInstance.EndDate,
                        PointCloud = timeInstance.PointCloud
                    };

                    containers.Add(container);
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

            // do a spread based on a custom interpolation method if an interpolation method of BiLinear 
            // has been chosen. No other interpolation currently exists.
            if (InterpolationMethod == InterpolationType.BiLinear)
            {
                for (int i = 0; i < instances.Length; i++)
                {
                    instances[i] = BilinearInterpolate(instances[i], sizeX, sizeY);
                }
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
            return _internalDataStore;
        }

        /// <summary>
        ///     Method regrids the input datagrids based on a target-x and -y size and interpolation type
        /// </summary>
        /// <param name="instances">data containers to regrid from</param>
        /// <param name="sizeX">target grid size-x</param>
        /// <param name="sizeY">target grid size-y</param>
        /// <param name="lowerX">lower lon</param>
        /// <param name="lowerY">lower lat</param>
        /// <param name="upperX">upper lon</param>
        /// <param name="upperY">upper lat</param>
        /// <param name="interpolationType">type of interpolation (not yet used)</param>
        /// <returns>regridded containers</returns>
        public override WaterLevelDataContainer[] ReGrid(WaterLevelDataContainer[] instances, int sizeX, int sizeY, double lowerX, double lowerY, double upperX, double upperY, InterpolationType interpolationType)
        {
            if (instances == null || instances.Length == 0)
            {
                return Array.Empty<WaterLevelDataContainer>();
            }

            if (instances[0].Grid2DData == null || instances[0].Grid2DData.GetLength(0) == 0 || instances[0].Grid2DData.GetLength(1) == 0)
            {
                return Array.Empty<WaterLevelDataContainer>(); // regridding currently only works for grids not for a grid expressed as linear data!
            }

            var stepY = (upperY - lowerY) / (sizeY - 1);
            var stepX = (upperX - lowerX) / (sizeX - 1);

            foreach (WaterLevelDataContainer instance in instances)
            {
                WaterLevelDataItem[,] newGrid =
                    GridExtensions.CreateAndFillGrid<WaterLevelDataItem>(sizeX, sizeY, lowerX, lowerY, stepX, stepY, instance.Grid2DData[0, 0].TimeStamp, NO_DATA, NO_DATA, NO_DATA);

                int xDim = instance.Grid2DData.GetLength(1);
                int yDim = instance.Grid2DData.GetLength(0);

                for (int y = 0; y < yDim; y++) // latitudes
                {
                    for (int x = 0; x < xDim; x++) // longitudes
                    {
                        var indexes =
                            GridExtensions.GetGridCell(instance.Grid2DData[y, x].Latitude, instance.Grid2DData[y, x].Longitude, lowerY, lowerX, upperY, upperX, stepY, stepX);

                        if (newGrid[indexes.y, indexes.x].Assigned)
                        {
                            if (newGrid[indexes.y, indexes.x].Height != NO_DATA && instance.Grid2DData[y, x].Height != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].Height = newGrid[indexes.y, indexes.x].Height + instance.Grid2DData[y, x].Height / 2f;
                            }
                            else if (newGrid[indexes.y, indexes.x].Height == NO_DATA && instance.Grid2DData[y, x].Height != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].Height = instance.Grid2DData[y, x].Height;
                            }
                        } 
                        else
                        {
                            newGrid[indexes.y, indexes.x].Height = instance.Grid2DData[y, x].Height;
                            newGrid[indexes.y, indexes.x].Assigned = true;
                        }
                    }
                }

                instance.Grid2DData = newGrid;
            }

            return instances;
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
                DataImporter.X_MULT_FACTOR = X_MULT_FACTOR;
                DataImporter.Y_MULT_FACTOR = Y_MULT_FACTOR;
                DataImporter.NO_DATA = NO_DATA;
                DataImporter.CoordinateConverter = CoordinateConverter;
                DataImporter.MetaDataValues = MetaDataValues;
                DataImporter.InputIsRelativeTimeSeries = InputIsRelativeTimeSeries;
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
                "timeseries:relative"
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

            var h5S104Product = new S104_DCF2_RelativeDailyProductWriter()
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

        #region Private methods

        /// <summary>
        ///     Not the most elegant structure but this is a function to do a bilear interpolation on the specified
        ///     grid. In the future interpolation needs to be expressed as an architecture instead of a separate
        ///     function.
        /// </summary>
        /// <param name="timeInstance"></param>
        /// <param name="sizeX"></param>
        /// <param name="sizeY"></param>
        /// <returns></returns>
        private WaterLevelDataContainer BilinearInterpolate(WaterLevelDataContainer timeInstance, int sizeX, int sizeY)
        {
            // method uses a bilinear interpolation to determine a NO_DATA cell value that is created because of upscaling of the input data. 
            for (int r = 0; r < InterpolationRetries; r++) // repeated interpolation spreads out the value effectively working as a kind of distance function
            {
                // doing interpolation over the x axis
                for (int y = 0; y < sizeY - 1; y++)
                {
                    for (int x = 1; x < sizeX - 1; x++)
                    {
                        if (timeInstance.Grid2DData[y, x].Height.AboutEquals(NO_DATA))
                        {
                            (var firstLonHeight, var secondLonHeight) = GetValidLonHeightValues(timeInstance, y, x, -1f, InterpolationDistance);
                            if (!firstLonHeight.AboutEquals(-1f) && !secondLonHeight.AboutEquals(-1f))
                            {
                                var avgLonHeight = (firstLonHeight + secondLonHeight) / 2f;
                                (var firstLatHeight, var secondLatHeight) = GetValidLatHeightValues(timeInstance, y, x, avgLonHeight);  // use lonAvg as default value. This to avoid the lon values to influence the lat average if not found (-1 returned)                                
                                var avgLatHeight = (firstLatHeight + secondLatHeight) / 2f;

                                timeInstance.Grid2DData[y, x].Height = (avgLonHeight + avgLatHeight) / 2f;
                            }
                        }
                    }
                }

                // doing interpolation over the y axis
                for (int x = 0; x < sizeX - 1; x++)
                {
                    for (int y = 1; y < sizeY - 1; y++)
                    {
                        if (timeInstance.Grid2DData[y, x].Height.AboutEquals(NO_DATA))
                        {
                            (var firstLatHeight, var secondLatHeight) = GetValidLatHeightValues(timeInstance, y, x, -1f, InterpolationDistance);
                            if (!firstLatHeight.AboutEquals(-1f) && !secondLatHeight.AboutEquals(-1f))
                            {
                                var avgLatHeight = (firstLatHeight + secondLatHeight) / 2f;
                                (var firstLonHeight, var secondLonHeight) = GetValidLonHeightValues(timeInstance, y, x, avgLatHeight); // use latAvg as default value. This to avoid the lat values to influence the lon average if not found (-1 returned)
                                var avgLonHeight = (firstLonHeight + secondLonHeight) / 2f;

                                timeInstance.Grid2DData[y, x].Height = (avgLonHeight + avgLatHeight) / 2f;
                            }
                        }
                    }
                }
            }

            return timeInstance;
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

        #endregion
    }
}
