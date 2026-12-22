using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Groups;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.MetaData;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Products
{
    public class S105_DCF8_MonthlyProductWriter : ProductBase
    {
        private short _numInstances;

        /// <summary>
        ///     DataContainer to use for data storage and metadata attributes
        /// </summary>
        public DataContainer<StationDataContainer> DataContainer { get; set; }

        /// <summary>
        ///     DatacodingFormat to use in the S-104 product. Each DCF has a different handling.
        /// </summary>
        public Enumerations.DataCodingFormatEnum? DataCodingFormat { get; set; } = null;

        public delegate void ProgressFunction();
        public event ProgressFunction? Progress;

        public S105_DCF8_MonthlyProductWriter()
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
                { "S100XC http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/xc/5.0" },
                { "S100SE http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/se/5.2" },
                { "gml http://www.w3.org/2000/xmlns/", "http://www.opengis.net/gml/3.2" },
                { "xlink http://www.w3.org/2000/xmlns/", "http://www.w3.org/1999/xlink" },
                { "xsi http://www.w3.org/2000/xmlns/", "http://www.w3.org/2001/XMLSchema-instance" }
            };

            Name = "Water Level Information";
            Standard = "S-105";
            Version = "1.1";
            VersionDate = DateTime.Parse("2023-01-31");
            Number = "198";

            FileName = string.Empty;
            BasePath = Path.GetTempPath();
            DataContainer = new DataContainer<StationDataContainer>();
            Root = new List<H5_ItemBase>();
            ValidFeatureTypes = new[] { "WaterLevel" };
            DataCodingFormat = Enumerations.DataCodingFormatEnum.stationwiseTimeSeries;
            TemplateName = @$"H5_Templates\H5_S105_DCF{((int)DataCodingFormat).ToString()}_Template.xml";

            MetadataBuilder = new ExchangesetMetadataBuilder()
            {
                BasePath = BasePath,
                RootFolderName = "S100_ROOT",
                SubFolderName = Standard,
                ProducerCode = string.Empty,
                Standard = Standard,
                ExportFeatureCatalog = ExportFeatureCatalog,
                ExchangeCatalogue = new S104_ExchangeCatalogue()
            };

            DataBuilder = null;
        }

        #region Private methods

        /// <summary>
        ///     Method filters the station data in the datacontainer by monthnumber and year (both of which are present in the timeseries)
        /// </summary>
        /// <param name="monthNumber">month number to use</param>
        /// <param name="timeSeriesYear">year number to use</param>
        /// <returns>List<Station></returns>
        private List<StationDataContainer> FilterStationDataByMonth(short monthNumber, short timeSeriesYear)
        {
            var monthlyFilteredStationList = new List<StationDataContainer>();

            if (DataContainer != null && DataContainer.Data != null)

            // make a local copy of the timeseries for the current month number specified by the variable 'i'
            foreach (StationDataContainer station in DataContainer.Data)
            {
                var monthlyValues = station.TidalHeights.Where(v => v.TimeStamp.Month == monthNumber && v.TimeStamp.Year == timeSeriesYear).ToList();

                monthlyFilteredStationList.Add(new StationDataContainer()
                {
                    Foid = station.Foid,
                    Name = station.Name,
                    NearestTidalStation = station.NearestTidalStation,
                    Longitude = station.Longitude,
                    Latitude = station.Latitude,
                    Position = station.Position,
                    TidalHeights = monthlyValues.ToArray()
                });
            }

            return monthlyFilteredStationList;
        }

        /// <summary>
        ///     Retrieves the year as used in the time series in the station data
        /// </summary>
        /// <returns>short</returns>
        private short GetYearFromTimeSeries()
        {
            int timeSeriesYear = DateTime.Now.Year;

            if (DataContainer != null && DataContainer.Data != null)
            {
                if (DataContainer.Data[0].TidalHeights?.Length > 0)
                {
                    timeSeriesYear = DataContainer.Data.First().TidalHeights.First().TimeStamp.Year;
                }
            }

            return (short)timeSeriesYear;
        }

        /// <summary>
        ///     Retrieves the month numbers from the time series
        /// </summary>
        /// <returns>List<int></returns>
        private List<int> GetMonthNumbersFromTimeSeries(int timeSeriesYear)
        {
            var localMonthNumbers = new List<int>();

            if (DataContainer != null && DataContainer.Data != null)
            {
                foreach (var tidalHeight in DataContainer.Data[0].TidalHeights)
                {
                    if (tidalHeight.TimeStamp.Year == timeSeriesYear)
                    {
                        if (localMonthNumbers.Contains(tidalHeight.TimeStamp.Month) == false)
                        {
                            localMonthNumbers.Add(tidalHeight.TimeStamp.Month);
                        }
                    }
                }
                localMonthNumbers.Sort();
            }

            return localMonthNumbers;
        }

        /// <summary>
        ///     Creates station data relevant attributes
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="segmentedStationData">segmented station data</param>
        /// <returns>Dictionary<string, string></returns>
        private Dictionary<string, string> InsertStationDataAttributes(Dictionary<string, string> attributes, List<StationDataContainer>? segmentedStationData = null)
        {
            if (attributes is null)
            {
                throw new ArgumentNullException(nameof(attributes));
            }

            if (DataContainer == null || DataContainer.Data == null)
            {
                throw new ArgumentNullException(nameof(DataContainer));
            }

            if (MetadataBuilder == null)
            {
                throw new ArgumentNullException(nameof(MetadataBuilder));
            }

            List<StationDataContainer> stationData;
            if (segmentedStationData == null)
            {
                stationData = DataContainer.Data.ToList();
            }
            else
            {
                stationData = segmentedStationData;
            }

            if (MetadataBuilder.WriteMetaDataFiles)
            {
                if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/StartDate"))
                {
                    attributes.Remove("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/StartDate");
                }
                attributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/StartDate", stationData.First().TidalHeights.First().TimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));

                if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/EndDate"))
                {
                    attributes.Remove("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/EndDate");
                }
                attributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/TemporalElement/EndDate", stationData.Last().TidalHeights.Last().TimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantBegin"))
            {
                attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantBegin");
            }
            attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantBegin", stationData.First().TidalHeights.First().TimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));

            if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantEnd"))
            {
                attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantEnd");
            }
            attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/TemporalExtent/TimeInstantEnd", stationData.Last().TidalHeights.Last().TimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));

            return attributes;
        }

        /// <summary>
        ///     Insert filename specific product attributes
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="refreshOnlyDatasetDictionaryMetadata"></param>
        /// <returns>Dictionary<string, string></returns>
        protected override Dictionary<string, string> InsertProductSpecificAttributes(Dictionary<string, string> attributes, bool refreshOnlyDatasetDictionaryMetadata = false)
        {
            if (attributes is null)
            {
                throw new ArgumentNullException(nameof(attributes));
            }

            if (DataBuilder is null)
            {
                throw new ArgumentNullException(nameof(DataBuilder));
            }

            if (DataContainer.MetadataAttributes == null)
            {
                throw new ArgumentNullException(nameof(DataContainer.MetadataAttributes));
            }

            if (DataContainer == null || DataContainer.Data == null)
            {
                throw new ArgumentNullException(nameof(DataContainer));
            }

            if (MetadataBuilder == null)
            {
                throw new ArgumentNullException(nameof(MetadataBuilder));
            }

            attributes = base.InsertProductSpecificAttributes(attributes);

            NetTopologySuite.Geometries.Geometry? boundingBox = ((TidalHeightsStationDataBuilderBase)DataBuilder).GetBoundingBox(DataContainer.Data);
            if (boundingBox != null)
            {
                double minLon = boundingBox.Coordinates.Min(p => p.X);
                double maxLon = boundingBox.Coordinates.Max(p => p.X);
                double minLat = boundingBox.Coordinates.Min(p => p.Y);
                double maxLat = boundingBox.Coordinates.Max(p => p.Y);

                if (MetadataBuilder.WriteMetaDataFiles)
                {
                    if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/WestBoundLongitude") == false)
                    {
                        attributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/WestBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
                    }

                    if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/EastBoundLongitude") == false)
                    {
                        attributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/EastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
                    }

                    if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/SouthBoundLatitude") == false)
                    {
                        attributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/SouthBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
                    }

                    if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/NorthBoundLatitude") == false)
                    {
                        attributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/NorthBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
                    }

                    if (attributes.ContainsKey("/MD_Metadata/MetadataIdentifier/Code"))
                    {
                        attributes.Remove("/MD_Metadata/MetadataIdentifier/Code");
                    }
                    attributes.Add("/MD_Metadata/MetadataIdentifier/Code", $"{FileName.Replace(".HDF5", "").Replace(".H5", "")}");

                    if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/FileName"))
                    {
                        attributes.Remove("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/FileName");
                    }
                    attributes.Add("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/FileName", FileName);

                    if (attributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/Title"))
                    {
                        attributes.Remove("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/Title");
                    }
                    attributes.Add("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/Title", FileName);

                    if (attributes.ContainsKey($"/ExchangeCatalogue/SupportFileDiscoveryMetadata/FileName"))
                    {
                        attributes.Remove($"/ExchangeCatalogue/SupportFileDiscoveryMetadata/FileName");
                    }
                    attributes.Add($"/ExchangeCatalogue/SupportFileDiscoveryMetadata/FileName", $"file:/{MetadataBuilder.Standard}/{MetadataBuilder.SupportFolderName}/{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}/MD_{FileName.Replace(".HDF5", "").Replace(".H5", "")}.XML");

                    if (attributes.ContainsKey("/metadata"))
                    {
                        attributes.Remove("/metadata");
                    }
                    attributes.Add("/metadata", $"MD_{FileName.Replace(".HDF5", "").Replace(".H5", "")}.XML");
                }
                else
                {
                    if (attributes.ContainsKey("/metadata"))
                    {
                        attributes.Remove("/metadata");
                    }
                    attributes.Add("/metadata", "");
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[0]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[0]", minLat.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[1]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[1]", maxLat.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[2]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[2]", maxLat.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[3]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[3]", minLat.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[4]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[4]", minLat.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[0]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[0]", minLon.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[1]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[1]", minLon.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[2]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[2]", maxLon.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[3]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[3]", maxLon.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[4]") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[4]", minLon.ToString(new CultureInfo("en-US")));
                }

                //if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/WestBoundLongitude") == false)
                //{
                //    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/WestBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
                //}

                //if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/EastBoundLongitude") == false)
                //{
                //    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/EastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
                //}

                //if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/SouthBoundLatitude") == false)
                //{
                //    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/SouthBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
                //}

                //if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/NorthBoundLatitude") == false)
                //{
                //    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/BoundingBox/NorthBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
                //}

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/FileName"))
                {
                    attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/FileName");
                }
                attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/FileName", $"file:/{MetadataBuilder.Standard}/{MetadataBuilder.DataFolderName}/{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}/{FileName}");

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/FilePath"))
                {
                    attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/FilePath");
                }
                attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/FilePath", @$"{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}");

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DatasetID"))
                {
                    attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/DatasetID");
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProducerCode") == false)
                {
                    attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProducerCode", ProducerCode.PadRight(4, char.Parse("0")));
                }

                if (attributes.ContainsKey("/ExchangeCatalogue/Identifier/Identifier") == false)
                {
                    if (_numInstances == 1)
                    {
                        attributes.Add("/ExchangeCatalogue/Identifier/Identifier", $"{FileName.Replace(".HDF5", "").Replace(".H5", "")}");
                    }
                    else
                    {
                        attributes.Add("/ExchangeCatalogue/Identifier/Identifier", $"{FileName.Replace(".HDF5", "").Replace(".H5", "")}+{(_numInstances - 1).ToString("00")}");
                    }
                }

                if (attributes.ContainsKey("/westBoundLongitude") == false)
                {
                    attributes.Add("/westBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/eastBoundLongitude") == false)
                {
                    attributes.Add("/eastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/southBoundLatitude") == false)
                {
                    attributes.Add("/southBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/northBoundLatitude") == false)
                {
                    attributes.Add("/northBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
                }

                if (attributes.ContainsKey("/trendInterval") == false)
                {
                    if (DataContainer.Data.Length > 0 && DataContainer.Data.First().TidalHeights.Length > 1)
                    {
                        TimeSpan diff = ((StationDataContainer)DataContainer.Data[1]).TidalHeights[1].TimeStamp - ((StationDataContainer)DataContainer.Data[0]).TidalHeights[0].TimeStamp;
                        attributes.Add("/trendInterval", diff.TotalMinutes.ToString());
                    }
                }

                // ExchangeCatalogue/ProductSpecification
                if (attributes.ContainsKey("/ExchangeCatalogue/ProductSpecification/Name"))
                {
                    attributes.Remove("/ExchangeCatalogue/ProductSpecification/Name");
                }
                attributes.Add("/ExchangeCatalogue/ProductSpecification/Name", Name);

                if (attributes.ContainsKey("/ExchangeCatalogue/ProductSpecification/Version"))
                {
                    attributes.Remove("/ExchangeCatalogue/ProductSpecification/Version");
                }
                attributes.Add("/ExchangeCatalogue/ProductSpecification/Version", Version + ".0");

                if (attributes.ContainsKey("/ExchangeCatalogue/ProductSpecification/Date"))
                {
                    attributes.Remove("/ExchangeCatalogue/ProductSpecification/Date");
                }
                attributes.Add("/ExchangeCatalogue/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

                if (attributes.ContainsKey("/ExchangeCatalogue/ProductSpecification/ProductIdentifier"))
                {
                    attributes.Remove("/ExchangeCatalogue/ProductSpecification/ProductIdentifier");
                }
                attributes.Add("/ExchangeCatalogue/ProductSpecification/ProductIdentifier", Standard);

                if (attributes.ContainsKey("/ExchangeCatalogue/ProductSpecification/Number"))
                {
                    attributes.Remove("/ExchangeCatalogue/ProductSpecification/Number");
                }
                attributes.Add("/ExchangeCatalogue/ProductSpecification/Number", Number);

                // ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification
                if (attributes.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name"))
                {
                    attributes.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name");
                }
                attributes.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name", Name);

                if (attributes.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version"))
                {
                    attributes.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version");
                }
                attributes.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version", Version + ".0");

                if (attributes.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date"))
                {
                    attributes.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date");
                }
                attributes.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

                if (attributes.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier"))
                {
                    attributes.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier");
                }
                attributes.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier", Standard);

                if (attributes.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number"))
                {
                    attributes.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number");
                }
                attributes.Add("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number", Number);

                // ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification
                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name"))
                {
                    attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name");
                }
                attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name", Name);

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version"))
                {
                    attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version");
                }
                attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version", Version + ".0");

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date"))
                {
                    attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date");
                }
                attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier"))
                {
                    attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier");
                }
                attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier", Standard);

                if (attributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Number"))
                {
                    attributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Number");
                }
                attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Number", Number);


                if (attributes.ContainsKey("/productSpecification"))
                {
                    attributes.Remove("/productSpecification");
                }
                attributes.Add("/productSpecification", $"INT.IHO.{Standard}.{Version}");

                if (DataCodingFormat != null)
                {
                    if (attributes.ContainsKey("/WaterLevel/dataCodingFormat"))
                    {
                        attributes.Remove("/WaterLevel/dataCodingFormat");
                    }
                    attributes.Add("/WaterLevel/dataCodingFormat", ((int)DataCodingFormat).ToString());
                }

                var version = Version.Replace(".", ":");
                if (version.Split(":", StringSplitOptions.RemoveEmptyEntries).Length == 2)
                {
                    version += ":0";
                }
                var datasetId = $"urn:mrn:iho:{Standard.Replace("-", "").ToLower()}:{version}:{ProducerCode}:{Region.ToLower().Replace(" ", "_")}:type{(attributes["/WaterLevel/dataCodingFormat"])}:" + DateTime.Now.ToString("yyyyMMddTHHmmssZ");
                attributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DatasetID", datasetId);

                if (attributes.ContainsKey("/waterLevelTrendThreshold"))
                {
                    attributes.Remove("/waterLevelTrendThreshold");
                }
                attributes.Add("/waterLevelTrendThreshold", ((TidalHeightsStationDataBuilderBase)DataBuilder).WaterLevelThreshHold.ToString(new CultureInfo("en-US")));

                if (attributes.ContainsKey("/WaterLevel/WaterLevel_x/Group_x/waterLevelTrendThreshold"))
                {
                    attributes.Remove("/WaterLevel/WaterLevel_x/Group_x/waterLevelTrendThreshold");
                }
                attributes.Add("/WaterLevel/WaterLevel_x/Group_x/waterLevelTrendThreshold", ((TidalHeightsStationDataBuilderBase)DataBuilder).WaterLevelThreshHold.ToString(new CultureInfo("en-US")));

                if (attributes.ContainsKey("/trendInterval"))
                {
                    attributes.Remove("/trendInterval");
                }

                if (attributes.ContainsKey("/WaterLevel/WaterLevel_x/Group_x/trendInterval"))
                {
                    attributes.Remove("/WaterLevel/WaterLevel_x/Group_x/trendInterval");
                }
                if (attributes.ContainsKey("/WaterLevel/WaterLevel_x/Group_x/timeIntervalIndex"))
                {
                    attributes.Remove("/WaterLevel/WaterLevel_x/Group_x/timeIntervalIndex");
                }
                if (attributes.ContainsKey("/WaterLevel/WaterLevel_x/Group_x/timeRecordInterval"))
                {
                    attributes.Remove("/WaterLevel/WaterLevel_x/Group_x/timeRecordInterval");
                }

                int totalNumberOfTimes = 0;
                List<int> timeIntervals = new List<int>();
                foreach (StationDataContainer station in DataContainer.Data)
                {
                    totalNumberOfTimes += station.TidalHeights.Length;

                    for (int i = 0; i < station.TidalHeights.Length; i++)
                    {
                        if (i > 0)
                        {
                            var interval = (int)(station.TidalHeights[i].TimeStamp - station.TidalHeights[i - 1].TimeStamp).TotalMinutes;
                            if (timeIntervals.Contains(interval) == false)
                            {
                                timeIntervals.Add(interval);
                            }
                        }
                    }
                }

                attributes.Add("/WaterLevel/WaterLevel_x/Group_x/timeIntervalIndex", timeIntervals.Count == 1 ? "1" : "0");
                if (timeIntervals.Count == 1)
                {
                    attributes.Add("/trendInterval", timeIntervals.First().ToString());
                    attributes.Add("/WaterLevel/WaterLevel_x/Group_x/trendInterval", timeIntervals.First().ToString());
                    attributes.Add("/WaterLevel/WaterLevel_x/Group_x/timeRecordInterval", (timeIntervals.First() * 60).ToString());
                }
            }

            return attributes;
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
            throw new NotImplementedException();

            //if (DataContainer == null || DataContainer.Data == null || DataContainer.MetadataAttributes == null)
            //{
            //    throw new ArgumentNullException(nameof(DataContainer));
            //}

            //if (DataContainer.DataContainerType != typeof(StationDataContainer))
            //{
            //    throw new ArgumentException("DataContainer type should be of type StationDataContainer!");
            //}

            //if (MetadataBuilder == null)             
            //{
            //    throw new ArgumentNullException(nameof(MetadataBuilder));
            //}

            //if (ValidFeatureTypes == null)
            //{
            //    throw new ArgumentNullException(nameof(ValidFeatureTypes));
            //}

            //if (String.IsNullOrEmpty(FileName))
            //{
            //    return new S104_DCF8_MonthlyProductWriter();
            //}

            //if (DataContainer.Data.Length == 0)
            //{
            //    return new S104_DCF8_MonthlyProductWriter();
            //}

            //// determine actual year in the data
            //int timeSeriesYear = GetYearFromTimeSeries();

            //// determine all month numbers in the data. Assume all stations have similar timeseries!
            //List<int> localMonthNumbers = GetMonthNumbersFromTimeSeries(timeSeriesYear);
            //_numInstances = (short)localMonthNumbers.Count();

            //List<StationDataContainer> monthlyFilteredStationList = FilterStationDataByMonth((short)1, (short)timeSeriesYear);

            //var fileNameTemplate = FileName;
            //FileName =
            //    fileNameTemplate.Replace("[StandardCode]", Standard.Replace("S", "").Replace("-", ""))
            //                    .Replace("[UserDecidedName]", UserDecidedName.ToUpper().Substring(0, UserDecidedName.Length > 39 ? 39 : UserDecidedName.Length))
            //                    .Replace("[ProducerCode]", ProducerCode.PadRight(4, char.Parse("0")))
            //                    .Replace("[Sequence]", $"{monthlyFilteredStationList.First().TidalHeights.First().TimeStamp.ToString("yyyyMMdd_HHmm")}");

            //DataContainer.MetadataAttributes = InsertProductSpecificAttributes(DataContainer.MetadataAttributes);
            //DataContainer.MetadataAttributes = MetadataBuilder.AddFeatureCatalogueAttributes(DataContainer.MetadataAttributes);

            //// create necessary folders
            //CreateFolderStructure();

            //foreach (int monthNumber in localMonthNumbers)
            //{
            //    Progress?.Invoke();

            //    monthlyFilteredStationList = FilterStationDataByMonth((short)monthNumber, (short)timeSeriesYear);

            //    FileName =
            //        fileNameTemplate.Replace("[StandardCode]", Standard.Replace("S", "").Replace("-", ""))
            //                        .Replace("[UserDecidedName]", UserDecidedName.ToUpper().Substring(0, UserDecidedName.Length > 39 ? 39 : UserDecidedName.Length))
            //                        .Replace("[ProducerCode]", ProducerCode.PadRight(4, char.Parse("0")))
            //                        .Replace("[Sequence]", $"{monthlyFilteredStationList.First().TidalHeights.First().TimeStamp.ToString("yyyyMMdd_HHmm")}");

            //    DataContainer.MetadataAttributes = InsertProductSpecificAttributes(DataContainer.MetadataAttributes);

            //    // add necessary support file attributes
            //    DataContainer.MetadataAttributes = MetadataBuilder.AddSupportFileAttributes(DataContainer.MetadataAttributes);

            //    var fullFileName =
            //        @$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}\{FileName}";

            //    H5_FileId = HDF5CSharp.Hdf5.CreateFile(fullFileName);

            //    var xmlDoc = new XmlDocument();
            //    xmlDoc.Load(TemplateName);

            //    var s104ProductNode = xmlDoc.SelectSingleNode("S104Product");
            //    if (s104ProductNode != null && s104ProductNode.HasChildNodes)
            //    {
            //        ValidateAttributeValues(s104ProductNode, DataContainer.MetadataAttributes);
            //        ParseXMLTemplate(H5_FileId, s104ProductNode, DataContainer.MetadataAttributes, "/");

            //        var groupNodes = s104ProductNode.SelectNodes(@"Group");
            //        if (groupNodes != null && groupNodes.Count > 0)
            //        {
            //            foreach (XmlNode groupNode in groupNodes)
            //            {
            //                var isFeature = GetXMLTemplateAttributeValue(groupNode, "feature");
            //                if (isFeature.ToUpper().Equals("TRUE"))
            //                {
            //                    // Group contains a feature. Determine featuretype. Group name contains featuretype
            //                    string featureType = GetXMLTemplateAttributeValue(groupNode, "name");

            //                    if (String.IsNullOrEmpty(featureType) == false && ValidFeatureTypes.Contains(featureType))
            //                    {
            //                        var factory = new GroupFactory("DCF8");
            //                        var waterlevelFeature = factory.Create(featureType) as WaterLevelDCF8Group;

            //                        if (waterlevelFeature != null)
            //                        {
            //                            // now set data container and start HDF5 write
            //                            waterlevelFeature.Data = monthlyFilteredStationList.ToArray();
            //                            var localAttributesDictionary = waterlevelFeature.CreateAttributeValues(groupNode, DataContainer.MetadataAttributes);
            //                            waterlevelFeature.Write<WaterLevelInstance>(H5_FileId, groupNode, localAttributesDictionary);

            //                            localAttributesDictionary = InsertStationDataAttributes(localAttributesDictionary, monthlyFilteredStationList);
            //                            MetadataBuilder.ParseAttributes(localAttributesDictionary);
            //                        }
            //                    }
            //                }
            //                else
            //                {
            //                    var h5GroupWriter = new H5_GroupWriter();
            //                    h5GroupWriter.Write(H5_FileId, groupNode, DataContainer.MetadataAttributes);
            //                }
            //            }
            //        }

            //        var dataSetNodes = s104ProductNode.SelectNodes(@"DataSet");
            //        if (dataSetNodes != null && dataSetNodes.Count > 0)
            //        {
            //            foreach (XmlNode dataSetNode in dataSetNodes)
            //            {
            //                var h5DataSetWriter = new H5_DatasetWriter();
            //                h5DataSetWriter.Write(H5_FileId, dataSetNode, DataContainer.MetadataAttributes);
            //            }
            //        }
            //    }

            //    HDF5CSharp.Hdf5.CloseFile(H5_FileId);
            //}

            //// and saves metadata to XML files
            //MetadataBuilder.SaveMetadata(
            //    XmlNamespaces,
            //    "http://www.iho.int/s100/xc/5.0 https://schemas.s100dev.net/schemas/S100/5.0.0/S100Catalog/20230105/S100_ExchangeCatalogue.xsd",
            //    "http://standards.iso.org/iso/19115/-3/mds/2.0 https://standards.iso.org/iso/19115/-3/mds/2.0/mds.xsd");

            //return this;
        }
    }
}
