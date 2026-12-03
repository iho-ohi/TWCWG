using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Importers;
using S100TidalHeightsAndStreamsGenerator.MetaData;
using S100TidalHeightsAndStreamsGenerator.Products;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Base.Moon;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public class NonRegularToRegularGrid2DStreamDataBuilder : StreamGridDataBuilderBase
    {
        private StreamDataContainer[] _internalDataStore = Array.Empty<StreamDataContainer>();

        #region Properties

        public override DataCodingFormat DataCodingFormat { get; set; } = DataCodingFormat.DCF2;
        public override ProductType ProductType => ProductType.S111;
        public override bool IsGrid => true;
        public override bool IsRegular => false;
        public override float NO_DATA { get; set; } = -9999f;

        public override double X_MULT_FACTOR { get; set; } = 4.0; // for condensing the resulting grid at x dimension
        public override double Y_MULT_FACTOR { get; set; } = 4.0; // for condensing the resulting grid at y dimension
        public override int InterpolationRetries { get; set; } = 1; // just a retry because sometimes a value might get filled leaving other interpolation options open
        public override InterpolationType InterpolationMethod { get; set; } = InterpolationType.Discrete;
        public override short InterpolationDistance { get; set; } = 2;

        /// <summary>
        ///      If input data is XML based it returns true if the XML is valid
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
        ///     Analysis the input grid and recreates a grid off of the max and min coordinates. It tries to maintain resolution by retrieving the
        ///     min separation between grid points. It then assigns the old grid points to the new grid by looking for the smallest distance to the
        ///     new grid nodes. Grid points that can not be assigned gets send to NO_DATA.
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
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

            if (FilterBoundary != null) // optionally clip to a boundary
            {
                instances = CropToBoundary(instances, FilterBoundary);
            }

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

            var containerList = new List<StreamDataContainer>();

            if (instances[0].PointCloud.Count == 0)
            {
                return instances;
            }

            var averageDistance = SpacingCalculator.AverageNearestNeighborSpacingComponents(instances[0].PointCloud);
            double stepY = averageDistance.AverageLatDistance * Y_MULT_FACTOR;
            double stepX = averageDistance.AverageLonDistance * X_MULT_FACTOR;
            
            // create a grid based on the step sizes
            var sizeY = (int)Math.Floor((maxY - minY) / stepY) + 1;
            var sizeX = (int)Math.Floor((maxX - minX) / stepX) + 1;

            for (int i = 0; i < instances.Length; i++)
            {
                var container = new StreamDataContainer();
                var timestamp = new DateTime(instances[i].Id, DateTimeKind.Local);

                // now create new grid
                var regularGrid =
                    GridExtensions.CreateAndFillGrid<StreamDataItem>(sizeX, sizeY, minX, minY, stepX, stepY, timestamp, NO_DATA, NO_DATA, NO_DATA);

                for (int y = 0; y < instances[i].Grid2DData.GetLength(0); y++) // latitudes
                {
                    for (int x = 0; x < instances[i].Grid2DData.GetLength(1); x++) // longitudes
                    {
                        if (instances[i].Grid2DData[y, x] != null)
                        {
                            // get the position in the just created grid based off of the lat/lon position of the input data file
                            (int x, int y) indexes = GridExtensions.GetGridCell(instances[i].Grid2DData[y, x].Latitude, instances[i].Grid2DData[y, x].Longitude, minY, minX, maxY, maxX, stepY, stepX);

                            float newDirection = NO_DATA;
                            float newSpeed = NO_DATA;
                            if (instances[i].Grid2DData[y, x].Direction.AboutEquals(NO_DATA) &&
                                instances[i].Grid2DData[y, x].Speed.AboutEquals(NO_DATA) &&
                                !instances[i].Grid2DData[y, x].DirectionNeap.AboutEquals(NO_DATA) &&
                                !instances[i].Grid2DData[y, x].SpeedNeap.AboutEquals(NO_DATA) &&
                                !instances[i].Grid2DData[y, x].DirectionSpring.AboutEquals(NO_DATA) &&
                                !instances[i].Grid2DData[y, x].SpeedSpring.AboutEquals(NO_DATA))
                            {
                                (newDirection, newSpeed) = RecalculateBasedOnMoonPhase(instances[i].Grid2DData[y, x]);
                            }
                            else
                            {
                                newDirection = instances[i].Grid2DData[y, x].Direction;
                                newSpeed = instances[i].Grid2DData[y, x].Speed;
                            }                            

                            // if there's speed and direction assigned, average the values and use that value
                            if (!regularGrid[indexes.y, indexes.x].Speed.AboutEquals(NO_DATA) && !newSpeed.AboutEquals(NO_DATA))
                            {
                                newSpeed = (newSpeed + regularGrid[indexes.y, indexes.x].Speed) / 2f;
                            }

                            if (!regularGrid[indexes.y, indexes.x].Direction.AboutEquals(NO_DATA) && !newDirection.AboutEquals(NO_DATA))
                            {
                                newDirection = (newDirection + regularGrid[indexes.y, indexes.x].Direction) / 2f;
                            }

                            regularGrid[indexes.y, indexes.x] = new StreamDataItem()
                            {
                                Assigned = true,
                                Direction = newDirection,
                                Speed = newSpeed,
                                Latitude = minY + ((double)y * stepY),
                                Longitude = minX + ((double)x * stepX),
                                TimeStamp = new DateTime(instances[i].Id, DateTimeKind.Utc),
                                LatSpacing = sizeY,
                                LonSpacing = sizeX,
                                x = x,
                                y = y
                            };
                        }
                    }
                }

                container.Id = instances[i].Id;
                container.Grid2DData = regularGrid;
                container.PointCloud = instances[i].PointCloud;
                container.Grid2DataTempFilePath = instances[i].Grid2DataTempFilePath;
                container.LinearDataTempFilePath = instances[i].LinearDataTempFilePath;
                container.LinearData = instances[i].LinearData;
                container.TimeSeriesIsRelative = instances[i].TimeSeriesIsRelative;
                container.ReferenceTimePoints = instances[i].ReferenceTimePoints;
                container.EndDate = instances[i].EndDate;
                container.StartDate = instances[i].StartDate;

                containerList.Add(container);
            }

            _internalDataStore = containerList.ToArray();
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
            _internalDataStore = Array.Empty<StreamDataContainer>();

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
                DataImporter ??= new NonRegularGridStreamVectorsCdfDataImporter();
                ((CdfStreamImporterBase)DataImporter).CdfTemplateXmlDocument = _templateXmlDocument;
                ((CdfStreamImporterBase)DataImporter).AddFile(inputFileName);
            }
            
        }

        /// <summary>
        ///     General method for parsing the data 
        /// </summary>
        /// <returns></returns>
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
                "type:cdf", // element 0 describes the type of data
                "input:irregular",
                "output:regular",
                "subtype:streamgrid",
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

            Console.WriteLine("Analysing data ..");
            _internalDataStore = Analyze(_internalDataStore);
            
            if (Rounding)
            {
                Console.WriteLine("Rounding values ..");
                _internalDataStore = RoundValues(_internalDataStore);
            }

            Console.WriteLine($"Analyzed and generated {_internalDataStore.Length.ToString()} stream datapoint{(_internalDataStore.Length == 1 ? "" : "s")} ..");

            var dataContainer = new DataContainer<StreamDataContainer>
            {
                Data = _internalDataStore,
                MetadataAttributes = metadataAttributes
            };

            var h5S111Product = new S111_DCF2_ProductWriter()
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

        #region Private Methods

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        /// <returns></returns>
        private (float direction, float speed) RecalculateBasedOnMoonPhase(StreamDataItem instance)
        {
            Moon.PhaseResult moonPhase = Moon.Calculate(instance.TimeStamp);
            const int MAX_DAYS = 7; // on average there's 7 days between NM and FQ or FM and LQ

            int days = Moon.DaysInCurrentPhase(instance.TimeStamp);
            if (days == 0)
            {
                if (moonPhase.Name == Phase.NewMoon || moonPhase.Name == Phase.FullMoon)
                {
                    return (instance.DirectionSpring, instance.SpeedSpring);
                }
                else if (moonPhase.Name == Phase.FirstQuarter || moonPhase.Name == Phase.ThirdQuarter)
                {
                    return (instance.DirectionNeap, instance.SpeedNeap);
                }
            }
            else
            {
                double totalSpeedDifference = instance.SpeedSpring - instance.SpeedNeap;
                double totalDirectionDifference = instance.DirectionSpring - instance.DirectionNeap;

                days = days > MAX_DAYS ? MAX_DAYS : days;
                double partialSpeedDifference = totalSpeedDifference * ((double)days / MAX_DAYS);
                double partialDirectionDifference = totalDirectionDifference * ((double)days / MAX_DAYS);

                if (moonPhase.Name == Phase.NewMoon || moonPhase.Name == Phase.FullMoon)
                {
                    // if we're moving away from NM/FM, so we're moving away from spring value
                    var speed = (float)Math.Round((double)instance.SpeedSpring - partialSpeedDifference, 2);
                    var direction = (float)Math.Round((double)instance.DirectionSpring - partialDirectionDifference, 2);
                    return (direction, speed);
                }
                else if (moonPhase.Name == Phase.FirstQuarter || moonPhase.Name == Phase.ThirdQuarter)
                {
                    // we're moving away from FQ/LQ, so we're moving towards spring value
                    var speed = (float)Math.Round((double)instance.SpeedNeap + partialSpeedDifference, 2);
                    var direction = (float)Math.Round((double)instance.DirectionNeap + partialDirectionDifference, 2);
                    return (direction, speed);
                }
            }

            return (NO_DATA, NO_DATA);
        }

        #endregion
    }
}
