using PureHDF;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Groups;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.MetaData;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Products
{
    public class S104_DCF2_RelativeDailyProductWriter : ProductBase
    {
        private short _numInstances;

        /// <summary>
        ///     DataContainer to use for data storage and metadata attributes
        /// </summary>
        public DataContainer<WaterLevelDataContainer> DataContainer { get; set; }

        /// <summary>
        ///     DataCodingFormat to use in the S-104 product. Each DCF has a different handling.
        /// </summary>
        public Enumerations.DataCodingFormatEnum? DataCodingFormat { get; set; }

        public delegate void ProgressFunction();
        public event ProgressFunction? Progress;

        public S104_DCF2_RelativeDailyProductWriter()
        {
            XmlNamespaces = new Dictionary<string, string>()
            {
                { "cit http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/cit/2.0"},
                { "gco http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gco/1.0"},
                { "gcx http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gcx/1.0"},
                { "gmd http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gmd/1.0"},
                { "mcc http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mcc/1.0"},
                { "mco http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mco/1.0"},
                { "mdb http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mdb/2.0"},
                { "mds http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mds/2.0"},
                { "mri http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mri/1.0"},
                { "gex http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gex/1.0"},
                { "lan http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/lan/1.0"},
                { "dqm http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/dqm/1.0"},
                { "mdq http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mdq/1.0"},
                { "mmi http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mmi/1.0"},
                { "XC http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/xc/5.2" },
                { "S100XC http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/xc/5.2" },
                { "S100SE http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/se/5.2" },
                { "gml http://www.w3.org/2000/xmlns/", "http://www.opengis.net/gml/3.2" },
                { "xlink http://www.w3.org/2000/xmlns/", "http://www.w3.org/1999/xlink" },
                { "xsi http://www.w3.org/2000/xmlns/", "http://www.w3.org/2001/XMLSchema-instance" }
            };

            Name = "Water Level Information for Surface Navigation";
            Standard = "S-104";
            Version = "2.0.0";
            VersionDate = DateTime.ParseExact("2024-12-27", "yyyy-MM-dd", new CultureInfo("en-US"));
            Number = "209";

            FileName = string.Empty;
            BasePath = Path.GetTempPath();
            DataContainer = new DataContainer<WaterLevelDataContainer>();
            Root = new List<H5_ItemBase>();
            ValidFeatureTypes = new[] { "WaterLevel" };
            DataCodingFormat = Enumerations.DataCodingFormatEnum.regularGrid;
            TemplateName = @$"H5_Templates\H5_S104_DCF{(int)DataCodingFormat}_Template.xml";

            MetadataBuilder = new ExchangesetMetadataBuilder()
            {
                BasePath = BasePath,
                RootFolderName = "S100_ROOT",
                SubFolderName = Standard,
                ProducerCode = string.Empty,
                Standard = Standard,
                StandardName = Name,
                ExportFeatureCatalog = ExportFeatureCatalog,
                ExchangeCatalogue = new S104_ExchangeCatalogue(),
                WriteMetaDataFiles = ExportMDMetadata
            };

            DataBuilder = null;
        }

        #region Private methods

        /// <summary>
        ///     Creates station data relevant attributes
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="segmentedStreamData">segmented station data</param>
        /// <returns>Dictionary<string, string></returns>
        private Dictionary<string, string> InsertWaterLevelDataAttributes(Dictionary<string, string> attributes, List<WaterLevelDataContainer>? segmentedStreamData = null)
        {
            if (attributes is null)
            {
                throw new ArgumentNullException(nameof(attributes));
            }

            if (DataContainer == null || DataContainer.Data == null)
            {
                throw new PropertyNullException(nameof(DataContainer));
            }

            if (MetadataBuilder == null)
            {
                throw new PropertyNullException(nameof(MetadataBuilder));
            }

            List<WaterLevelDataContainer> streamsData;
            if (segmentedStreamData == null)
            {
                streamsData = DataContainer.Data.ToList();
            }
            else
            {
                streamsData = segmentedStreamData;
            }

            if (MetadataBuilder.WriteMetaDataFiles)
            {
                if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/StartDate"))
                {
                    attributes.Remove("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/StartDate");
                }
                attributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/StartDate", streamsData[0].Grid2DData[0, 0].TimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));

                if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/EndDate"))
                {
                    attributes.Remove("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/EndDate");
                }
                attributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/EndDate", streamsData[^1].Grid2DData[0, 0].TimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantBegin"))
            {
                attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantBegin");
            }
            attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantBegin", streamsData[0].Grid2DData[0, 0].TimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));

            if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantEnd"))
            {
                attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantEnd");
            }
            attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantEnd", streamsData[^1].Grid2DData[0, 0].TimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));

            return attributes;
        }

        /// <summary>
        ///     Insert filename specific product attributes
        /// </summary>
        /// <param name="attributesDictionary"></param>
        /// <param name="refreshOnlyDatasetDictionaryMetadata"></param>
        /// <returns>Dictionary<string, string></returns>
        protected override Dictionary<string, string> InsertProductSpecificAttributes(Dictionary<string, string> attributesDictionary, bool refreshOnlyDatasetDictionaryMetadata = false)
        {
            if (attributesDictionary is null)
            {
                throw new ArgumentNullException(nameof(attributesDictionary));
            }

            if (DataBuilder is null)
            {
                throw new PropertyNullException(nameof(DataBuilder));
            }

            if (DataContainer.MetadataAttributes == null)
            {
                throw new PropertyNullException(nameof(DataContainer.MetadataAttributes));
            }

            if (DataContainer == null || DataContainer.Data == null)
            {
                throw new PropertyNullException(nameof(DataContainer));
            }

            if (MetadataBuilder == null)
            {
                throw new PropertyNullException(nameof(MetadataBuilder));
            }

            attributesDictionary = base.InsertProductSpecificAttributes(attributesDictionary, refreshOnlyDatasetDictionaryMetadata);

            NetTopologySuite.Geometries.Geometry? boundingBox = ((WaterLevelGridDataBuilderBase)DataBuilder).GetBoundingBox(DataContainer.Data);
            if (boundingBox != null)
            {
                double minLon = Math.Round(boundingBox.Coordinates.Min(p => p.X), 2);
                double maxLon = Math.Round(boundingBox.Coordinates.Max(p => p.X), 2);
                double minLat = Math.Round(boundingBox.Coordinates.Min(p => p.Y), 2);
                double maxLat = Math.Round(boundingBox.Coordinates.Max(p => p.Y), 2);

                if (MetadataBuilder.WriteMetaDataFiles)
                {
                    if (!attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/WestBoundLongitude"))
                    {
                        attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/WestBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
                    }

                    if (!attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/EastBoundLongitude"))
                    {
                        attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/EastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
                    }

                    if (!attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/SouthBoundLatitude"))
                    {
                        attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/SouthBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
                    }

                    if (!attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/NorthBoundLatitude"))
                    {
                        attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/NorthBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
                    }

                    if (attributesDictionary.ContainsKey("/metadata"))
                    {
                        attributesDictionary.Remove("/metadata");
                    }
                    attributesDictionary.Add("/metadata", $"MD_{FileName.Replace(".HDF5", "").Replace(".H5", "")}.XML");

                    if (attributesDictionary.ContainsKey("/MD_Metadata/MetadataIdentifier/Code"))
                    {
                        attributesDictionary.Remove("/MD_Metadata/MetadataIdentifier/Code");
                    }
                    attributesDictionary.Add("/MD_Metadata/MetadataIdentifier/Code", $"{FileName.Replace(".HDF5", "").Replace(".H5", "")}");

                    if (attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/FileName"))
                    {
                        attributesDictionary.Remove("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/FileName");
                    }
                    attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/FileName", FileName);

                    if (attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/Title"))
                    {
                        attributesDictionary.Remove("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/Title");
                    }
                    attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/Title", FileName);

                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/SupportFileDiscoveryMetadata[0]/FileName"))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/SupportFileDiscoveryMetadata[0]/FileName");
                    }
                    attributesDictionary.Add($"/ExchangeCatalogue/SupportFileDiscoveryMetadata[0]/FileName", $"file:/{MetadataBuilder.Standard}/{MetadataBuilder.SupportFolderName}/{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}/MD_{FileName.Replace(".HDF5", "").Replace(".H5", "")}.XML");
                }
                else
                {
                    if (attributesDictionary.ContainsKey("/metadata"))
                    {
                        attributesDictionary.Remove("/metadata");
                    }
                    attributesDictionary.Add("/metadata", "");
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/SouthBoundLatitude"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/SouthBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/NorthBoundLatitude"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/NorthBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/WestBoundLongitude"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/WestBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/EastBoundLongitude"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/EastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[0]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[0]", minLat.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[1]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[1]", maxLat.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[2]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[2]", maxLat.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[3]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[3]", minLat.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[4]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[4]", minLat.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[0]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[0]", minLon.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[1]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[1]", minLon.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[2]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[2]", maxLon.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[3]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[3]", maxLon.ToString(new CultureInfo("en-US")));
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[4]"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[4]", minLon.ToString(new CultureInfo("en-US")));
                }

                // ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification
                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name");
                }
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name", Name);

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version");
                }
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version", Version + ".0");

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date");
                }
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier");
                }
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier", Standard);

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Number"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Number");
                }
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Number", Number);

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/FileName"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/FileName");
                }
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/FileName", $"file:/{MetadataBuilder.Standard}/{MetadataBuilder.DataFolderName}/{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}/{FileName}");

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/FilePath"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/FilePath");
                }
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/FilePath", @$"{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}");

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DatasetID"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/DatasetID");
                }

                var version = Version.Replace(".", ":");
                if (version.Split(":", StringSplitOptions.RemoveEmptyEntries).Length == 2)
                {
                    version += ":0";
                }
                var datasetId = $"urn:mrn:iho:{Standard.Replace("-", "").ToLower()}:{version}:{ProducerCode.PadRight(4, char.Parse("0"))}:{Region.ToLower().Replace(" ", "_")}:" + DateTime.Now.ToString("yyyyMMddTHHmmssZ");
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DatasetID", datasetId);

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProducerCode"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProducerCode", ProducerCode.PadRight(4, char.Parse("0")));
                }

                if (!refreshOnlyDatasetDictionaryMetadata)
                {
                    if (!attributesDictionary.ContainsKey("/westBoundLongitude"))
                    {
                        attributesDictionary.Add("/westBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
                    }

                    if (!attributesDictionary.ContainsKey("/eastBoundLongitude"))
                    {
                        attributesDictionary.Add("/eastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
                    }

                    if (!attributesDictionary.ContainsKey("/southBoundLatitude"))
                    {
                        attributesDictionary.Add("/southBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
                    }

                    if (!attributesDictionary.ContainsKey("/northBoundLatitude"))
                    {
                        attributesDictionary.Add("/northBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
                    }

                    if (!attributesDictionary.ContainsKey("/trendInterval") && DataContainer.Data.Length > 1)
                    {
                        TimeSpan diff = DataContainer.Data[1].Grid2DData[0, 0].TimeStamp - DataContainer.Data[0].Grid2DData[0, 0].TimeStamp;
                        attributesDictionary.Add("/trendInterval", diff.TotalMinutes.ToString());
                    }

                    if (attributesDictionary.ContainsKey("/productSpecification"))
                    {
                        attributesDictionary.Remove("/productSpecification");
                    }
                    attributesDictionary.Add("/productSpecification", $"INT.IHO.{Standard}.{Version}");

                    if (DataCodingFormat != null)
                    {
                        if (attributesDictionary.ContainsKey("/WaterLevel/dataCodingFormat"))
                        {
                            attributesDictionary.Remove("/WaterLevel/dataCodingFormat");
                        }
                        attributesDictionary.Add("/WaterLevel/dataCodingFormat", ((int)DataCodingFormat).ToString());
                    }

                    if (attributesDictionary.ContainsKey("/waterLevelTrendThreshold"))
                    {
                        attributesDictionary.Remove("/waterLevelTrendThreshold");
                    }

                    if (DataBuilder is RegularToRegularGrid2DWaterLevelDataBuilder regularGrid2DWaterLevelDataBuilder)
                    {
                        attributesDictionary.Add("/waterLevelTrendThreshold", regularGrid2DWaterLevelDataBuilder.WaterLevelThreshold.ToString(new CultureInfo("en-US")));
                    }
                    else if (DataBuilder is NonRegularToRegularGrid2DWaterLevelDataBuilder nonRegularGrid3DWaterLevelDataBuilder)
                    {
                        attributesDictionary.Add("/waterLevelTrendThreshold", nonRegularGrid3DWaterLevelDataBuilder.WaterLevelThreshold.ToString(new CultureInfo("en-US")));
                    }
                    else if (DataBuilder is RegularGrid1DWaterLevelDataBuilder regularGrid1DWaterLevelDataBuilder)
                    {
                        attributesDictionary.Add("/waterLevelTrendThreshold", regularGrid1DWaterLevelDataBuilder.WaterLevelThreshold.ToString(new CultureInfo("en-US")));
                    }
                    
                    if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/Identifier/Identifier"))
                    {
                        if (_numInstances == 1)
                        {
                            attributesDictionary.Add("/ExchangeCatalogue/Identifier/Identifier", $"{FileName.Replace(".HDF5", "").Replace(".H5", "")}");
                        }
                        else
                        {
                            attributesDictionary.Add("/ExchangeCatalogue/Identifier/Identifier", $"{FileName.Replace(".HDF5", "").Replace(".H5", "")}+{(_numInstances - 1).ToString("00")}");
                        }
                    }

                    // ExchangeCatalogue/ProductSpecification
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Name"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/Name");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Name", Name);

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Version"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/Version");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Version", Version + ".0");

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Date"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/Date");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/ProductIdentifier"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/ProductIdentifier");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/ProductIdentifier", Standard);

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Number"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/Number");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Number", Number);

                    // ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name");
                    }
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/Name"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/Name");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name", Name);

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version");
                    }
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/Version"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/Version");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version", Version + ".0");

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date");
                    }
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/Date"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/Date");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier");
                    }
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/ProductIdentifier"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/ProductIdentifier");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier", Standard);

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number");
                    }
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/Number"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata[0]/ProductSpecification/Number");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number", Number);
                }               
            }

            return attributesDictionary;
        }

        #endregion

        /// <summary>
        ///     Main entry in the converter. Starts the conversion given a template based on the standard and DCF.
        ///     Method relies on data being present in DataContainer generated by a BuilderParser specialized object.
        /// </summary>
        /// <returns>the product</returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public override ProductBase CreateProductFromTemplate()
        {
            if (DataContainer == null || DataContainer.Data == null || DataContainer.MetadataAttributes == null)
            {
                throw new PropertyNullException(nameof(DataContainer));
            }

            if (DataContainer.DataContainerType != typeof(WaterLevelDataContainer))
            {
                throw new ArgumentException("DataContainer type should be of type WaterLevelDataContainer!");
            }

            if (MetadataBuilder == null)
            {
                throw new PropertyNullException(nameof(MetadataBuilder));
            }

            if (ValidFeatureTypes == null)
            {
                throw new PropertyNullException(nameof(ValidFeatureTypes));
            }

            if (String.IsNullOrEmpty(FileName))
            {
                return new S104_DCF2_ProductWriter();
            }

            if (DataContainer.Data.Length == 0 || (DataContainer.Data[0].Grid2DData.GetLength(0) == 0 && DataContainer.Data[0].Grid2DData.GetLength(1) == 0))
            {
                return new S104_DCF2_ProductWriter();
            }

            _numInstances = 1;
            DateTime validTimeStamp = DateTime.MinValue;
            for (int x = 0; x < DataContainer.Data[0].Grid2DData.GetLength(0); x++)
            {
                for (int y = 0; y < DataContainer.Data[0].Grid2DData.GetLength(1); y++)
                {
                    if (DataContainer.Data[0].Grid2DData[y, x] != null)
                    {
                        validTimeStamp = DataContainer.Data[0].Grid2DData[y, x].TimeStamp;
                        break;
                    }
                }

                if (validTimeStamp != DateTime.MinValue)
                {
                    break;
                }
            }

            // 64 chars is the max length S104 states that is allowable. Part 0 is 7 chars long. Part 2 is 8 chars. 
            // Part 3 is 4 chars. The extension is '.H5' which has 3 chars. There are 3 underscores present. 
            // That makes, 64 - 7 - 8 - 4 - 5 - 3 = 37. Part 1 therefor may be 39 chars long
            FileName =
                FileName.Replace("[StandardCode]", Standard.Replace("S", "").Replace("-", ""))
                        .Replace("[UserDecidedName]", UserDecidedName.ToUpper().Substring(0, UserDecidedName.Length > 39 ? 39 : UserDecidedName.Length))
                        .Replace("[ProducerCode]", ProducerCode.PadRight(4, char.Parse("0")))
                        .Replace("[Sequence]", $"{validTimeStamp.ToString("yyyyMMdd_HHmm")}");

            DataContainer.MetadataAttributes = InsertProductSpecificAttributes(DataContainer.MetadataAttributes);
            DataContainer.MetadataAttributes = MetadataBuilder.AddFeatureCatalogueAttributes(DataContainer.MetadataAttributes);

            Progress?.Invoke();

            // create necessary folders
            CreateFolderStructure();

            // add necessary support file attributes
            DataContainer.MetadataAttributes = MetadataBuilder.AddSupportFileAttributes(DataContainer.MetadataAttributes);

            var fullFileName =
                @$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}\{FileName}";

            var xmlDoc = new XmlDocument();
            xmlDoc.Load(TemplateName);
            var root = new H5File();

            var s104ProductNode = xmlDoc.SelectSingleNode("S104Product");
            if (s104ProductNode != null && s104ProductNode.HasChildNodes)
            {
                ValidateAttributeValues(s104ProductNode, DataContainer.MetadataAttributes);
                Dictionary<string, H5Attribute> mainAttributes = ParseXMLTemplate(s104ProductNode, DataContainer.MetadataAttributes, "/");
                foreach(KeyValuePair<string, H5Attribute> attribute in mainAttributes)
                {
                    root.Attributes.Add(attribute.Key, attribute.Value);
                }

                var groupNodes = s104ProductNode.SelectNodes(@"Group");
                if (groupNodes != null && groupNodes.Count > 0)
                {
                    foreach (XmlNode groupNode in groupNodes)
                    {
                        var isFeature = GetXMLTemplateAttributeValue(groupNode, "feature");
                        if (isFeature.ToUpper().Equals("TRUE"))
                        {
                            // Group contains a feature. Determine feature type.Group name contains feature type
                            string featureType = GetXMLTemplateAttributeValue(groupNode, "name");

                            if (!String.IsNullOrEmpty(featureType) && ValidFeatureTypes.Contains(featureType))
                            {
                                var factory = new GroupFactory("DCF2");
                                var waterLevelFeature = factory.Create(featureType);
                                if (waterLevelFeature != null)
                                {
                                    // now set data container and start HDF5 write
                                    waterLevelFeature.Data = DataContainer.Data;
                                    DataContainer.MetadataAttributes = waterLevelFeature.CreateAttributeValues(groupNode, DataContainer.MetadataAttributes);
                                    (var names, var groups, DataContainer.MetadataAttributes) = waterLevelFeature.Write<WaterLevelInstance>(groupNode, DataContainer.MetadataAttributes);
                                    for (int i = 0; i < names.Length; i++)
                                    {
                                        root.Add(names[i], groups[i]);
                                    }

                                    DataContainer.MetadataAttributes = InsertWaterLevelDataAttributes(DataContainer.MetadataAttributes, DataContainer.Data.ToList());
                                    MetadataBuilder.ParseAttributes(DataContainer.MetadataAttributes);
                                }
                            }
                        }
                        else
                        {
                            var h5GroupWriter = new H5_GroupWriter();
                            (var name, var nonFeatureGroup) = h5GroupWriter.Write(groupNode, DataContainer.MetadataAttributes);
                            root[name] = nonFeatureGroup;
                        }
                    }
                }

                var dataSetNodes = s104ProductNode.SelectNodes(@"DataSet");
                if (dataSetNodes != null && dataSetNodes.Count > 0)
                {
                    foreach (XmlNode dataSetNode in dataSetNodes)
                    {
                        var h5DataSetWriter = new H5_DatasetWriter();
                        var dictionary = h5DataSetWriter.Write(dataSetNode, DataContainer.MetadataAttributes);
                        root.Add(dictionary.First().Key, dictionary.First().Value);
                    }
                }
            }

            var writeOptions = new H5WriteOptions(FieldNameMapper: FieldNameMapper);
            root.Write(fullFileName, writeOptions);

            // and saves metadata to XML files
            MetadataBuilder.SaveMetadata(
                XmlNamespaces,
                "http://www.iho.int/s100/xc/5.2 https://schemas.s100dev.net/schemas/S100/5.2.0/S100Catalog/20240415/S100_ExchangeCatalogue.xsd",
                "http://standards.iso.org/iso/19115/-3/mds/2.0 https://standards.iso.org/iso/19115/-3/mds/2.0/mds.xsd");

            return this;
        }

    }
}
