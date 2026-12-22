using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Importers;
using S100TidalHeightsAndStreamsGenerator.MetaData;
using S100TidalHeightsAndStreamsGenerator.Products;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    /// <summary>
    ///     1D in this class refers to the number of data dimensions next to time. In the velocity arrays you will always see a 2D representation where time is one of th dimensionss
    /// </summary>
    public class RelativeRegularGrid1DStreamDataBuilder : StreamGridDataBuilderBase
    {
        private StreamDataContainer[] _internalDataStore = Array.Empty<StreamDataContainer>();

        #region Properties

        public override DataCodingFormat DataCodingFormat { get; set; } = DataCodingFormat.DCF2;
        public override ProductType ProductType => ProductType.S111;
        public override bool IsGrid => true;
        public override bool IsRegular => true;
        public override float NO_DATA { get; set; } = -9999f;
        public override double X_MULT_FACTOR { get; set; } = 1.0; // for condensing the resulting grid at x dimension
        public override double Y_MULT_FACTOR { get; set; } = 1.0; // for condensing the resulting grid at y dimension
        public override int InterpolationRetries { get; set; } = 1; // just a retry because sometimes a value might get filled leaving other interpolation options open
        public override InterpolationType InterpolationMethod { get; set; } = InterpolationType.Discrete;
        public override short InterpolationDistance { get; set; } = 2;
        /// <summary>
        ///     If input data is XML based it returns true if the XML is valid
        /// </summary>
        /// <returns></returns>
        public override bool IsValidXml
        {
            get
            {
                if (DataImporter is XmlStreamImporterBase @base)
                {
                    return @base.IsValidXml;
                }
                return false;
            }
        }

        #endregion

        /// <summary>
        ///     Analysis of input data
        /// </summary>
        /// <param name="instances"></param>
        /// <returns>StreamDataContainer[]</returns>
        public override StreamDataContainer[] Analyze(StreamDataContainer[] instances)
        {
            if (instances is null)
            {
                throw new ArgumentNullException(nameof(instances));
            }

            if (instances.Length == 0)
            {
                throw new ArgumentException("Not enough values in timeInstances");
            }

            // first convert the linear data to a grid
            Geometry? boundingBox = GetBoundingBox(instances);
            if (boundingBox == null || boundingBox.Coordinates == null || boundingBox.Coordinates.Length == 0)
            {
                return instances;
            }

            var minX = boundingBox.Coordinates.Min()?.X ?? -1f;
            var minY = boundingBox.Coordinates.Min()?.Y ?? -1f;
            var maxX = boundingBox.Coordinates.Max()?.X ?? -1f;
            var maxY = boundingBox.Coordinates.Max()?.Y ?? -1f;

            if (minX.AboutEquals(-1f) || minY.AboutEquals(-1f) || maxX.AboutEquals(-1f) || maxY.AboutEquals(-1f))
            {
                return instances;
            }

            if (instances[0].PointCloud.Count > 0)
            {
                var averageDistance = SpacingCalculator.AverageNearestNeighborSpacingComponents(instances[0].PointCloud);
                double stepY = averageDistance.AverageLatDistance * Y_MULT_FACTOR;
                double stepX = averageDistance.AverageLonDistance * X_MULT_FACTOR;

                // create a grid based on the step sizes
                var sizeY = (int)Math.Floor((maxY - minY) / stepY) + 1;
                var sizeX = (int)Math.Floor((maxX - minX) / stepX) + 1;

                var containers = new List<StreamDataContainer>();
                bool firstContainerSet = true;
                foreach (StreamDataContainer timeInstance in instances)
                {
                    var streamDataItems = timeInstance.LinearData;
                    if (streamDataItems != null && streamDataItems.Count > 0)
                    {
                        StreamDataItem[,] regularGrid =
                            GridExtensions.CreateAndFillGrid<StreamDataItem>(sizeX, sizeY, minX, minY, stepX, stepY, streamDataItems[0].TimeStamp, NO_DATA, NO_DATA, NO_DATA);

                        // fill the grid with the values
                        for (int i = 0; i < streamDataItems.Count; i++)
                        {
                            (int x, int y) indexes = GridExtensions.GetGridCell(streamDataItems[i].Latitude, streamDataItems[i].Longitude, minY, minX, maxY, maxX, stepY, stepX);

                            float newDirection = streamDataItems[i].Direction;
                            float newSpeed = streamDataItems[i].Speed;

                            // if there's speed and direction assigned, average the values and use that value
                            if (!newDirection.AboutEquals(NO_DATA) &&
                                !newSpeed.AboutEquals(NO_DATA) &&
                                !regularGrid[indexes.y, indexes.x].Direction.AboutEquals(NO_DATA) &&
                                !regularGrid[indexes.y, indexes.x].Speed.AboutEquals(NO_DATA))
                            {
                                newDirection = (newDirection + regularGrid[indexes.y, indexes.x].Direction) / 2f;
                                newSpeed = (newSpeed + regularGrid[indexes.y, indexes.x].Speed) / 2f;
                            }

                            var newDirectionSpring = streamDataItems[i].DirectionSpring;
                            var newSpeedSpring = streamDataItems[i].SpeedSpring;

                            // if there's speed and direction assigned, average the values and use that value
                            if (!newDirectionSpring.AboutEquals(NO_DATA) &&
                                !newSpeedSpring.AboutEquals(NO_DATA) &&
                                !regularGrid[indexes.y, indexes.x].Direction.AboutEquals(NO_DATA) &&
                                !regularGrid[indexes.y, indexes.x].Speed.AboutEquals(NO_DATA))
                            {
                                newDirectionSpring = (newDirection + regularGrid[indexes.y, indexes.x].DirectionSpring) / 2f;
                                newSpeedSpring = (newSpeed + regularGrid[indexes.y, indexes.x].SpeedSpring) / 2f;
                            }

                            var newDirectionNeap = streamDataItems[i].DirectionNeap;
                            var newSpeedNeap = streamDataItems[i].SpeedNeap;

                            // if there's speed and direction assigned, average the values and use that value
                            if (!newDirectionNeap.AboutEquals(NO_DATA) &&
                               !newSpeedNeap.AboutEquals(NO_DATA) &&
                               !regularGrid[indexes.y, indexes.x].Direction.AboutEquals(NO_DATA) &&
                               !regularGrid[indexes.y, indexes.x].Speed.AboutEquals(NO_DATA))
                            {
                                newDirectionNeap = (newDirection + regularGrid[indexes.y, indexes.x].DirectionNeap) / 2f;
                                newSpeedNeap = (newSpeed + regularGrid[indexes.y, indexes.x].SpeedNeap) / 2f;
                            }

                            regularGrid[indexes.y, indexes.x] = new StreamDataItem()
                            {
                                Assigned = true,
                                TimeStamp = streamDataItems[i].TimeStamp,
                                Direction = newDirection,
                                DirectionSpring = newDirectionSpring,
                                DirectionNeap = newDirectionNeap,
                                Speed = newSpeed,
                                SpeedSpring = newSpeedSpring,
                                SpeedNeap = newSpeedNeap,
                                Longitude = streamDataItems[i].Longitude,
                                Latitude = streamDataItems[i].Latitude,
                                LonSpacing = stepX,
                                LatSpacing = stepY
                            };
                        }

                        StreamDataContainer container = new()
                        {
                            Id = streamDataItems[0].TimeStamp.Ticks,
                            Grid2DData = regularGrid,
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

                _internalDataStore = containers.ToArray();

                if (FilterBoundary != null) // optionally clip to a boundary
                {
                    _internalDataStore = CropToBoundary(_internalDataStore, FilterBoundary);
                }
            }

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
        public override StreamDataContainer[] ReGrid(StreamDataContainer[] instances, int sizeX, int sizeY, double lowerX, double lowerY, double upperX, double upperY, InterpolationType interpolationType)
        {
            if (instances == null || instances.Length == 0)
            {
                return Array.Empty<StreamDataContainer>();
            }

            if (instances[0].Grid2DData == null || instances[0].Grid2DData.GetLength(0) == 0 || instances[0].Grid2DData.GetLength(1) == 0)
            {
                return Array.Empty<StreamDataContainer>(); // regridding currently only works for grids not for a grid expressed as linear data!
            }

            var stepY = (upperY - lowerY) / (sizeY - 1);
            var stepX = (upperX - lowerX) / (sizeX - 1);

            foreach (StreamDataContainer instance in instances)
            {
                StreamDataItem[,] newGrid =
                    GridExtensions.CreateAndFillGrid<StreamDataItem>(sizeX, sizeY, lowerX, lowerY, stepX, stepY, instance.Grid2DData[0, 0].TimeStamp, NO_DATA, NO_DATA, NO_DATA);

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
                            if (newGrid[indexes.y, indexes.x].Direction != NO_DATA && instance.Grid2DData[y, x].Direction != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].Direction = newGrid[indexes.y, indexes.x].Direction + instance.Grid2DData[y, x].Direction / 2f;
                            }
                            else if (newGrid[indexes.y, indexes.x].Direction == NO_DATA && instance.Grid2DData[y, x].Direction != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].Direction = instance.Grid2DData[y, x].Direction;
                            }

                            if (newGrid[indexes.y, indexes.x].DirectionNeap != NO_DATA && instance.Grid2DData[y, x].DirectionNeap != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].DirectionNeap = newGrid[indexes.y, indexes.x].DirectionNeap + instance.Grid2DData[y, x].DirectionNeap / 2f;
                            }
                            else if (newGrid[indexes.y, indexes.x].DirectionNeap == NO_DATA && instance.Grid2DData[y, x].DirectionNeap != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].DirectionNeap = instance.Grid2DData[y, x].DirectionNeap;
                            }

                            if (newGrid[indexes.y, indexes.x].DirectionSpring != NO_DATA && instance.Grid2DData[y, x].DirectionSpring != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].DirectionSpring = newGrid[indexes.y, indexes.x].DirectionSpring + instance.Grid2DData[y, x].DirectionSpring / 2f;
                            }
                            else if (newGrid[indexes.y, indexes.x].DirectionSpring == NO_DATA && instance.Grid2DData[y, x].DirectionSpring != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].DirectionSpring = instance.Grid2DData[y, x].DirectionSpring;
                            }

                            if (newGrid[indexes.y, indexes.x].Speed != NO_DATA && instance.Grid2DData[y, x].Speed != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].Speed = newGrid[indexes.y, indexes.x].Speed + instance.Grid2DData[y, x].Speed / 2f;
                            }
                            else if (newGrid[indexes.y, indexes.x].Speed == NO_DATA && instance.Grid2DData[y, x].Speed != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].Speed = instance.Grid2DData[y, x].Speed;
                            }

                            if (newGrid[indexes.y, indexes.x].SpeedNeap != NO_DATA && instance.Grid2DData[y, x].SpeedNeap != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].SpeedNeap = newGrid[indexes.y, indexes.x].SpeedNeap + instance.Grid2DData[y, x].SpeedNeap / 2f;
                            }
                            else if (newGrid[indexes.y, indexes.x].SpeedNeap == NO_DATA && instance.Grid2DData[y, x].SpeedNeap != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].SpeedNeap = instance.Grid2DData[y, x].SpeedNeap;
                            }

                            if (newGrid[indexes.y, indexes.x].SpeedSpring != NO_DATA && instance.Grid2DData[y, x].DirectionSpring != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].SpeedSpring = newGrid[indexes.y, indexes.x].SpeedSpring + instance.Grid2DData[y, x].SpeedSpring / 2f;
                            }
                            else if (newGrid[indexes.y, indexes.x].SpeedSpring == NO_DATA && instance.Grid2DData[y, x].SpeedSpring != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].SpeedSpring = instance.Grid2DData[y, x].SpeedSpring;
                            }
                        }
                        else
                        {
                            newGrid[indexes.y, indexes.x].Direction = instance.Grid2DData[y, x].Direction;
                            newGrid[indexes.y, indexes.x].Speed = instance.Grid2DData[y, x].Speed;
                            newGrid[indexes.y, indexes.x].DirectionSpring = instance.Grid2DData[y, x].DirectionSpring;
                            newGrid[indexes.y, indexes.x].SpeedSpring = instance.Grid2DData[y, x].SpeedSpring;
                            newGrid[indexes.y, indexes.x].DirectionNeap = instance.Grid2DData[y, x].DirectionNeap;
                            newGrid[indexes.y, indexes.x].SpeedNeap = instance.Grid2DData[y, x].SpeedNeap;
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
        public override StreamDataContainer[] RoundValues(StreamDataContainer[] instances)
        {
            foreach (StreamDataContainer station in instances)
            {
                if (station.Grid2DData?.Length > 0)
                {
                    foreach (var gridItem in station.Grid2DData)
                    {
                        gridItem.Direction = (float)Math.Round(gridItem.Direction, 1);
                        gridItem.Speed = (float)Math.Round(gridItem.Speed, 2);
                    }
                }

                if (station.LinearData?.Count > 0)
                {
                    foreach (var dataItem in station.LinearData)
                    {
                        dataItem.Direction = (float)Math.Round(dataItem.Direction, 1);
                        dataItem.Speed = (float)Math.Round(dataItem.Speed, 2);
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
            return GetBoundingBox(_internalDataStore);
        }

        /// <summary>
        ///     Retrieves the bounding box
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public override Geometry? GetBoundingBox(StreamDataContainer[] instances)
        {
            List<NetTopologySuite.Geometries.Point> points = new();

            if (instances.Length == 0)
            {
                return null;
            }

            int timeInstance = 0;
            if (instances[timeInstance].Grid2DData != null && instances[timeInstance].Grid2DData.Length > 0)
            {
                for (int y = 0; y < instances[timeInstance].Grid2DData.GetLength(0); y++) // latitudes
                {
                    for (int x = 0; x < instances[timeInstance].Grid2DData.GetLength(1); x++) // longitudes
                    {
                        if (instances[timeInstance].Grid2DData[y, x] != null)
                        {
                            var point = new NetTopologySuite.Geometries.Point(new Coordinate(instances[timeInstance].Grid2DData[y, x].Longitude, instances[timeInstance].Grid2DData[y, x].Latitude));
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
                return pointCollection.Envelope.Buffer(0.01).Boundary;
            }
            else if (points.Count == 1)
            {
                return points[0].Buffer(0.01).Envelope.Boundary;
            }

            return null;
        }

        /// <summary>
        ///     Retrieves the bounding box
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public override Geometry? GetBoundingBox(Dictionary<long, StreamDataItem[,]> instances)
        {
            List<NetTopologySuite.Geometries.Point> points = new();

            if (instances.Count == 0)
            {
                return null;
            }

            foreach (StreamDataItem[,]? timeInstanceValue in instances.Select(ti => ti.Value))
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

            if (inputFileName.ToUpper().Contains(".XML"))
            {
                DataImporter = null; // does not exists, yet!
            }
            else if (inputFileName.ToUpper().Contains(".NC"))
            {
                DataImporter ??= new BelgianTidalStreamAtlasCdfDataImporter();
                ((CdfStreamImporterBase)DataImporter).CdfTemplateXmlDocument = _templateXmlDocument;
                ((CdfStreamImporterBase)DataImporter).AddFile(inputFileName);
            }
            else if (inputFileName.ToUpper().Contains(".TXT") || inputFileName.ToUpper().Contains(".CSV"))
            {
                DataImporter ??= new BelgianTidalStreamAtlasCsvDataImporter();
                ((CsvStreamImporterBase)DataImporter).CsvTemplateXmlDocument = _templateXmlDocument;
                ((CsvStreamImporterBase)DataImporter).AddFile(inputFileName);
            }
        }

        /// <summary>
        ///     General method for parsing the data 
        /// </summary>
        /// <returns>array of StreamDataContainer</returns>
        public override StreamDataContainer[] ParseData()
        {
            if (DataImporter != null)
            {
                DataImporter.X_MULT_FACTOR = X_MULT_FACTOR;
                DataImporter.Y_MULT_FACTOR = Y_MULT_FACTOR;
                DataImporter.NO_DATA = NO_DATA; 
                DataImporter.CoordinateConverter = CoordinateConverter;
                DataImporter.MetaDataValues = MetaDataValues;
                DataImporter.Hp33DataPath = Hp33DataPath;
                DataImporter.InputIsRelativeTimeSeries = InputIsRelativeTimeSeries;
                DataImporter.IsFlowSpeedInKnots = IsFlowSpeedInKnots;
                DataImporter.ReferenceTidalStation = ReferenceTidalStation;
                DataImporter.StartTimeDataSeries = StartTimeDataSeries;
                DataImporter.EndTimeDataSeries = EndTimeDataSeries;
                DataImporter.WriteDebugGMLFile = WriteDebugGMLFile;
                _internalDataStore = DataImporter.ParseData();

                return _internalDataStore;
            }
 
            return Array.Empty<StreamDataContainer>();
        }

        /// <summary>
        ///     Returns a array of strings detailing the various specifics of the builder
        /// </summary>
        /// <returns>array of requirements</returns>
        public override string[] Requirements()
        {
            var requiredVariables = new List<string>
            {
                "type:csv,cdf", // element 0 describes the type of data
                "input:linear",
                "output:regular",
                "subtype:streamgrid",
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

            if (_internalDataStore.Any() && _internalDataStore[0].Grid2DData.GetLength(0) == 0 && _internalDataStore[0].Grid2DData.GetLength(1) == 0)
            {
                _internalDataStore = Analyze(_internalDataStore);
            }
            Console.WriteLine($"Analyzed and generated {_internalDataStore.Length.ToString()} stream datapoint{(_internalDataStore.Length == 1 ? "" : "s")} ..");

            if (Rounding)
            {
                Console.WriteLine("Rounding values ..");
                _internalDataStore = RoundValues(_internalDataStore);
            }

            var dataContainer = new DataContainer<StreamDataContainer>
            {
                Data = _internalDataStore,
                MetadataAttributes = metadataAttributes
            };

            var h5S111Product = new S111_DCF2_RelativeDailyProductWriter()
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
            h5S111Product.Progress += delegate { Console.Write("#"); };

            try
            {
                h5S111Product.CreateProductFromTemplate();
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
                    { "/SurfaceCurrent/sequencingRule.type", "1" },
                    { "/SurfaceCurrent/interpolationType", ((int) InterpolationMethod).ToString() },
                    { "/SurfaceCurrent/SurfaceCurrent_x/dataDynamicity", "4" }
                };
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
        private static Dictionary<string, string> FinalizeMetaDataAttributes(string userDecidedObjectName, string metaDataInfo, DateTime issueDateTime, string agency, string comment, Dictionary<string, string> metadataAttributes)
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

    }
}
