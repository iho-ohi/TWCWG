using PureHDF;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Groups;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.MetaData;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Products
{
    public class S111_DCF2_RelativeDailyProductWriter : ProductBase
    {
        private short _numInstances;

        /// <summary>
        /// 
        /// </summary>
        public virtual float NO_DATA { get; set; } = -9999f;

        /// <summary>
        ///     Data Container
        /// </summary>
        public DataContainer<StreamDataContainer> DataContainer { get; set; }

        /// <summary>
        ///     DatacodingFormat to use in the S-111 product. Each DCF has a different handling.
        /// </summary>
        public Enumerations.DataCodingFormatEnum? DataCodingFormat { get; set; }

        public delegate void ProgressFunction();
        public event ProgressFunction? Progress;

        /// <summary>
        ///     Create a new S111 product
        /// </summary>
        public S111_DCF2_RelativeDailyProductWriter()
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

            Name = "Surface Currents";
            Standard = "S-111";
            Version = "2.0.0";
            VersionDate = DateTime.ParseExact("2024-12-27", "yyyy-MM-dd", new CultureInfo("en-US"));
            Number = "210";

            FileName = string.Empty;
            BasePath = Path.GetTempPath();
            DataContainer = new DataContainer<StreamDataContainer>();
            Root = new List<H5_ItemBase>();
            ValidFeatureTypes = new[] { "SurfaceCurrent" };
            DataCodingFormat = Enumerations.DataCodingFormatEnum.regularGrid;
            TemplateName = @$"H5_Templates\H5_S111_DCF{((int)DataCodingFormat).ToString()}_Template.xml";

            MetadataBuilder = new ExchangesetMetadataBuilder()
            {
                BasePath = BasePath,
                RootFolderName = "S100_ROOT",
                SubFolderName = Standard,
                ProducerCode = string.Empty,
                Standard = Standard,
                StandardName = Name,
                ExportFeatureCatalog = ExportFeatureCatalog,
                ExchangeCatalogue = new S111_ExchangeCatalogue(),
                WriteMetaDataFiles = ExportMDMetadata
            };

            DataBuilder = null;
        }

        #region Private methods

        /// <summary>
        /// /
        /// </summary>
        /// <param name="timeInstance"></param>
        /// <returns></returns>
        private static DateTime GetStartingTimeStampFromDataset(StreamDataContainer timeInstance)
        {
            DateTime validTimeStamp = DateTime.MinValue;
            for (int x = 0; x < timeInstance.Grid2DData.GetLength(0); x++)
            {
                for (int y = 0; y < timeInstance.Grid2DData.GetLength(1); y++)
                {
                    if (timeInstance.Grid2DData[y, x] != null)
                    {
                        validTimeStamp = timeInstance.Grid2DData[y, x].TimeStamp;
                        return validTimeStamp;
                    }
                }
            }

            return validTimeStamp;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="highTideReferenceMarks"></param>
        /// <returns></returns>
        private List<(int day, int month)> GetValidDayMonthCombinations(List<DateTime> highTideReferenceMarks)
        {
            var result = new List<(int day, int month)>();
            foreach (var mark in highTideReferenceMarks)
            {
                if (!result.Contains((mark.Day, mark.Month)))
                {
                    result.Add((mark.Day, mark.Month));
                }
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="day"></param>
        /// <param name="month"></param>
        /// <param name="highTideReferenceMarks"></param>
        /// <returns></returns>
        private static (int start, int end) GetTimeFrame(int day, int month, List<DateTime> highTideReferenceMarks)
        {
            var firstIndex = highTideReferenceMarks.FindIndex(x => x.Day == day && x.Month == month);
            var lastIndex = highTideReferenceMarks.FindLastIndex(x => x.Day == day && x.Month == month);

            return (firstIndex, lastIndex);
        }

        /// <summary>
        ///     Method calculates the stream value based on the neap- and spring values. Based on the moon phase and the
        ///     'distance' to it a partial difference is added to the neap value. 
        ///     THIS METHOD IS SOMEWHAT AT THE WRONG PLACE IN THE CODE BASE. IT SHOULD BE IN THE DATABUILDER. IT DEPENDS
        ///     ON THE RECALCULATED TIME SERIES AND THAT IS A STEP THAT IS DONE IN THE PRODUCTWRITER. THIS CODE NEEDS TO 
        ///     BE CHANGED THOUGH. 
        /// </summary>
        /// <param name="instance"></param>
        /// <param name="zeroHourValues"></param>
        /// <returns></returns>
        private StreamDataContainer RecalculateStreamValues(StreamDataContainer instance, List<TidalExtreme> zeroHourValues)
        {
            if (instance.Grid2DData == null || instance.Grid2DData.GetLength(0) == 0 || instance.Grid2DData.GetLength(1) == 0)
            {
                throw new PropertyNullException(nameof(instance.Grid2DData));
            }

            // make collection of moonphases to facilitate in a fast determination of a moon phase at a specific date
            var datedMoonPhases = new Dictionary<string, MoonPhaseEnum>();
            foreach (TidalExtreme highTide in zeroHourValues)
            {
                if (highTide.DaysAfterMoonPhase == 0 &&
                    !datedMoonPhases.ContainsKey(highTide.TimeStamp.ToString("yyyy-MM-dd")))
                {
                    datedMoonPhases.Add(highTide.TimeStamp.ToString("yyyy-MM-dd"), highTide.MoonPhase);
                }
            }

            const int MAX_DAYS = 7; // on average there's 7 days between NM and FQ or FM and LQ

            // since the timestamp for each grid value is the same as for another grid value calculate the day difference and associated moon phase only once (for value 0, 0 in the grid).
            // Look for the timeframe that fits the instance its timestamp
            int days = -1;
            TidalExtreme? zeroHourTide = null;
            for (int i = 0; i < zeroHourValues.Count; i++)
            {
                if (i < zeroHourValues.Count - 1 &&
                    zeroHourValues[i].TimeStamp.Ticks <= instance.Grid2DData[0, 0].TimeStamp.Ticks &&
                    zeroHourValues[i + 1].TimeStamp.Ticks >= instance.Grid2DData[0, 0].TimeStamp.Ticks)
                {
                    zeroHourTide = zeroHourValues[i];
                    days = (instance.Grid2DData[0, 0].TimeStamp - zeroHourTide.TimeStamp).Days;
                    if (zeroHourValues[i].DaysAfterMoonPhase == 0 && instance.Grid2DData[0, 0].TimeStamp.Day != zeroHourTide.TimeStamp.Day)
                    {
                        days++;
                    }
                    break;
                }
            }

            // if no timeframe could be found the instance its timestamp is either before or after the moonphase dataset
            if (days == -1 || zeroHourTide == null)
            {
                if (instance.Grid2DData[0, 0].TimeStamp.Ticks <= zeroHourValues[0].TimeStamp.Ticks)
                {
                    zeroHourTide = zeroHourValues[0]; // it's before, select the first instance
                }
                else if (instance.Grid2DData[0, 0].TimeStamp.Ticks >= zeroHourValues[^0].TimeStamp.Ticks)
                {
                    zeroHourTide = zeroHourValues[^0]; // it's after, select the last instance
                }

                if (zeroHourTide != null)
                {
                    days = (instance.Grid2DData[0, 0].TimeStamp - zeroHourTide.TimeStamp).Days;
                    if (zeroHourValues[0].DaysAfterMoonPhase == 0 && instance.Grid2DData[0, 0].TimeStamp.Day != zeroHourTide.TimeStamp.Day)
                    {
                        days++;
                    }
                }
            }

            for (int y = 0; y < instance.Grid2DData.GetLength(0); y++) // latitudes
            {
                for (int x = 0; x < instance.Grid2DData.GetLength(1); x++) // longitudes
                {
                    if (instance.Grid2DData[y, x].Speed.AboutEquals(NO_DATA) &&
                        instance.Grid2DData[y, x].Direction.AboutEquals(NO_DATA) &&
                        !instance.Grid2DData[y, x].SpeedNeap.AboutEquals(NO_DATA) &&
                        !instance.Grid2DData[y, x].DirectionNeap.AboutEquals(NO_DATA) &&
                        !instance.Grid2DData[y, x].SpeedSpring.AboutEquals(NO_DATA) &&
                        !instance.Grid2DData[y, x].DirectionSpring.AboutEquals(NO_DATA))
                    {
                        var key = instance.Grid2DData[y, x].TimeStamp.ToString("yyyy-MM-dd");
                        if (datedMoonPhases.ContainsKey(key))
                        {
                            // now if it's New Moon or Full Moon
                            if (datedMoonPhases[instance.Grid2DData[y, x].TimeStamp.ToString("yyyy-MM-dd")] == Enumerations.MoonPhaseEnum.NM ||
                                datedMoonPhases[instance.Grid2DData[y, x].TimeStamp.ToString("yyyy-MM-dd")] == Enumerations.MoonPhaseEnum.FM)
                            {
                                instance.Grid2DData[y, x].Speed = instance.Grid2DData[y, x].SpeedSpring; // associate the spring values
                                instance.Grid2DData[y, x].Direction = instance.Grid2DData[y, x].DirectionSpring;
                            }
                            // or when it's First Quarter or Last Quarter
                            else if (datedMoonPhases[instance.Grid2DData[y, x].TimeStamp.ToString("yyyy-MM-dd")] == Enumerations.MoonPhaseEnum.FQ ||
                                datedMoonPhases[instance.Grid2DData[y, x].TimeStamp.ToString("yyyy-MM-dd")] == Enumerations.MoonPhaseEnum.LQ)
                            {
                                instance.Grid2DData[y, x].Speed = instance.Grid2DData[y, x].SpeedNeap; // associate the neap values
                                instance.Grid2DData[y, x].Direction = instance.Grid2DData[y, x].DirectionNeap;
                            }
                        }
                        else
                        {
                            // if it's somewhere in between, a partial value between neap and spring is calculated 
                            // based on the nr of days it's been since the last NM/FM

                            double totalSpeedDifference = instance.Grid2DData[y, x].SpeedSpring - instance.Grid2DData[y, x].SpeedNeap;
                            double totalDirectionDifference = instance.Grid2DData[y, x].DirectionSpring - instance.Grid2DData[y, x].DirectionNeap;

                            // now if a moonphase has been found that can be associated with the current timestamp, calculate the partial speed and direction values
                            if (days != -1 && zeroHourTide != null)
                            {
                                days = days > MAX_DAYS ? MAX_DAYS : days;
                                double partialSpeedDifference = totalSpeedDifference * ((double)days / MAX_DAYS);
                                double partialDirectionDifference = totalDirectionDifference * ((double)days / MAX_DAYS);

                                if (zeroHourTide.MoonPhase == Enumerations.MoonPhaseEnum.NM || zeroHourTide.MoonPhase == Enumerations.MoonPhaseEnum.FM)
                                {
                                    // if we're moving away from NM/FM, so we're moving away from spring value
                                    instance.Grid2DData[y, x].Speed = (float)Math.Round((double)instance.Grid2DData[y, x].SpeedSpring - partialSpeedDifference, 2);
                                    instance.Grid2DData[y, x].Direction = (float)Math.Round((double)instance.Grid2DData[y, x].DirectionSpring - partialDirectionDifference, 2);
                                }
                                else if (zeroHourTide.MoonPhase == Enumerations.MoonPhaseEnum.FQ || zeroHourTide.MoonPhase == Enumerations.MoonPhaseEnum.LQ)
                                {
                                    // we're moving away from FQ/LQ, so we're moving towards spring value
                                    instance.Grid2DData[y, x].Speed = (float)Math.Round((double)instance.Grid2DData[y, x].SpeedNeap + partialSpeedDifference, 2);
                                    instance.Grid2DData[y, x].Direction = (float)Math.Round((double)instance.Grid2DData[y, x].DirectionNeap + partialDirectionDifference, 2);
                                }
                            }
                        }
                    }
                }
            }

            return instance;
        }

        /// <summary>
        ///     Reframe timestamps based on high- or low water mark
        /// </summary>
        /// <param name="instance">instance of data to be reframed</param>
        /// <param name="tideMarkTimeStamp">High- or Low tide timestamp</param>
        /// <returns></returns>
        private StreamDataContainer? RecalculateTimeStampsOnTideMark(StreamDataContainer instance, DateTime tideMarkTimeStamp)
        {
            if (instance is null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            if (instance.Grid2DData == null || instance.Grid2DData.GetLength(0) == 0 || instance.Grid2DData.GetLength(1) == 0)
            {
                throw new PropertyNullException(nameof(instance.Grid2DData));
            }

            double diffInMinutes = (instance.Grid2DData[0, 0].TimeStamp - DateTime.Parse("1970-01-01 00:00:00")).TotalMinutes;
            DateTime newTimeStamp = tideMarkTimeStamp.AddMinutes(diffInMinutes);

            var deepCopy = new StreamDataItem[instance.Grid2DData.GetLength(0), instance.Grid2DData.GetLength(1)];
            for (int y = 0; y < instance.Grid2DData.GetLength(0); y++) // latitudes
            {
                for (int x = 0; x < instance.Grid2DData.GetLength(1); x++) // longitudes
                {
                    deepCopy[y, x] = new StreamDataItem()
                    {
                        Assigned = instance.Grid2DData[y, x].Assigned,
                        Direction = instance.Grid2DData[y, x].Direction,
                        DirectionSpring = instance.Grid2DData[y, x].DirectionSpring,
                        DirectionNeap = instance.Grid2DData[y, x].DirectionNeap,
                        Latitude = instance.Grid2DData[y, x].Latitude,
                        LatSpacing = instance.Grid2DData[y, x].LatSpacing,
                        Longitude = instance.Grid2DData[y, x].Longitude,
                        LonSpacing = instance.Grid2DData[y, x].LonSpacing,
                        Speed = instance.Grid2DData[y, x].Speed,
                        SpeedSpring = instance.Grid2DData[y, x].SpeedSpring,
                        SpeedNeap = instance.Grid2DData[y, x].SpeedNeap,
                        TimeStamp = instance.Grid2DData[y, x].TimeStamp,
                        x = instance.Grid2DData[y, x].x,
                        y = instance.Grid2DData[y, x].y
                    };

                }
            }

            var newInstance = new StreamDataContainer()
            {
                Id = instance.Id,
                TimeSeriesIsRelative = instance.TimeSeriesIsRelative,
                Grid2DataTempFilePath = instance.Grid2DataTempFilePath,
                Grid2DData = deepCopy,
                LinearData = instance.LinearData,
                LinearDataTempFilePath = instance.LinearDataTempFilePath,
                ReferenceTimePoints = instance.ReferenceTimePoints,
                StartDate = instance.StartDate,
                EndDate = instance.EndDate
            };

            for (int y = 0; y < newInstance.Grid2DData.GetLength(0); y++) // latitudes
            {
                for (int x = 0; x < newInstance.Grid2DData.GetLength(1); x++) // longitudes
                {
                    newInstance.Grid2DData[y, x].TimeStamp = newTimeStamp;
                }
            }

            // now recalculate the Id since in the absolute Builders the Id represents the number of ticks. Since there is some logic downstream that depends
            // on this tick value as a easy indictator for the timestamp the Id has to be recalculated to represent the real timestamp
            if (newInstance.Grid2DData.GetLength(0) > 0 && newInstance.Grid2DData.GetLength(1) > 0)
            {
                newInstance.Id = newInstance.Grid2DData[0, 0].TimeStamp.Ticks;
            }

            return newInstance;
        }

        /// <summary>
        ///     Creates station data relevant attributes
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="segmentedStreamData">segmented station data</param>
        /// <returns>Dictionary<string, string></returns>
        private Dictionary<string, string> InsertStreamsDataAttributes(Dictionary<string, string> attributes, List<StreamDataContainer>? segmentedStreamData = null)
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
            
            List<StreamDataContainer> streamsData;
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

            NetTopologySuite.Geometries.Geometry? boundingBox = ((StreamDataBuilderBase)DataBuilder).GetBoundingBox(DataContainer.Data);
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

                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/SupportFileDiscoveryMetadata/FileName"))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/SupportFileDiscoveryMetadata/FileName");
                    }
                    attributesDictionary.Add($"/ExchangeCatalogue/SupportFileDiscoveryMetadata/FileName", $"file:/{MetadataBuilder.Standard}/{MetadataBuilder.SupportFolderName}/{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}/MD_{FileName.Replace(".HDF5", "").Replace(".H5", "")}.XML");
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
                var datasetId = $"urn:mrn:iho:{Standard.Replace("-", "").ToLower()}:{version}:{ProducerCode.PadRight(4, char.Parse("0"))}:{Region.ToLower().Replace(" ", "_")}:type{(int)DataCodingFormat}:" + DateTime.Now.ToString("yyyyMMddTHHmmssZ");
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

                    if (attributesDictionary.ContainsKey("/productSpecification"))
                    {
                        attributesDictionary.Remove("/productSpecification");
                    }
                    attributesDictionary.Add("/productSpecification", $"INT.IHO.{Standard}.{Version}");

                    if (DataCodingFormat != null)
                    {
                        if (attributesDictionary.ContainsKey("/SurfaceCurrent/dataCodingFormat"))
                        {
                            attributesDictionary.Remove("/SurfaceCurrent/dataCodingFormat");
                        }
                        attributesDictionary.Add("/SurfaceCurrent/dataCodingFormat", ((int)DataCodingFormat).ToString());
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

        #region Public methods

        /// <summary>
        ///     Main entry in the converter. Starts the conversion given a template based on the standard and DCF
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

            if (DataContainer.DataContainerType != typeof(StreamDataContainer))
            {
                throw new ArgumentException("DataContainer type should be of type StreamDataContainer!");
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
                return new S111_DCF2_RelativeDailyProductWriter();
            }

            if (DataContainer.Data.Length == 0 || (DataContainer.Data[0].Grid2DData.GetLength(0) == 0 && DataContainer.Data[0].Grid2DData.GetLength(1) == 0))
            {
                return new S111_DCF2_RelativeDailyProductWriter();
            }

            // create necessary folders
            CreateFolderStructure();

            _numInstances = (short) DataContainer.Data[0].ReferenceTimePoints.Count;
            // now the first container contains the highwater reference mark values. Extract them and use those for looping
            List<DateTime> highTideReferenceMarks = DataContainer.Data[0].ReferenceTimePoints.OrderBy(d => d.TimeStamp.Month).ThenBy(d => d.TimeStamp.Day).ThenBy(d => d.TimeStamp.Hour).Select(s => s.TimeStamp).ToList();

            // the data template also enables date filtering. Check if this is the case
            if (DataContainer.Data[0].StartDate != DateTime.MinValue && DataContainer.Data[0].EndDate != DateTime.MinValue) 
            {
                highTideReferenceMarks = highTideReferenceMarks.Where(q => q >= DataContainer.Data[0].StartDate && q < DataContainer.Data[0].EndDate.AddDays(1)).ToList();
            }

            DataContainer.MetadataAttributes = InsertProductSpecificAttributes(DataContainer.MetadataAttributes);
            DataContainer.MetadataAttributes = MetadataBuilder.AddFeatureCatalogueAttributes(DataContainer.MetadataAttributes);

            // add necessary supportfile attributes
            DataContainer.MetadataAttributes = MetadataBuilder.AddSupportFileAttributes(DataContainer.MetadataAttributes);

            List<(int day, int month)> validDayMonthCombinations = GetValidDayMonthCombinations(highTideReferenceMarks);
            List<(int day, int month)> sortedDayMonthCombinations = validDayMonthCombinations.OrderBy(d => d.month).ThenBy(d => d.day).ToList();

            // loop over every date (and month if needed) to generate an H5 file for every day (since this is a daily product generator!)
            var fileNameTemplate = FileName;
            foreach ((int day, int month) monthDayCombination in sortedDayMonthCombinations)
            {
                Progress?.Invoke();

                List<StreamDataContainer> localData = new();
                (int start, int end) timeframe = GetTimeFrame(monthDayCombination.day, monthDayCombination.month, highTideReferenceMarks);
                for (int i = timeframe.start; i <= timeframe.end; i++)
                {
                    // now iterate over every instance and assume each instance has sufficient data for each HDF5 file
                    foreach (StreamDataContainer timeInstance in DataContainer.Data)
                    {
                        // now re-calculate dataset based on the current Grid2DData items and use them as offsets for high water reference marks to determine
                        // an absolute time series where you have 20 min values going from -6H to +6H around each high water reference mark
                        StreamDataContainer? newTimeInstance = RecalculateTimeStampsOnTideMark(timeInstance, highTideReferenceMarks[i]);

                        if (newTimeInstance != null)
                        {
                            // now it's possible that the *real* stream value has to be calculated from spring- and neap values. Check and recalculate.
                            newTimeInstance = RecalculateStreamValues(newTimeInstance, DataContainer.Data[0].ReferenceTimePoints);
                            localData.Add(newTimeInstance);
                        }
                    }
                }

                if (localData.Count > 0)
                {
                    // determine starting timestamp for this H5 file
                    DateTime validTimeStamp = GetStartingTimeStampFromDataset(localData[0]);

                    // 64 chars is the max length S111 states that is allowable. Part 0 is 7 chars long. Part 2 is 8 chars. 
                    // Part 3 is 4 chars. The extension is '.H5' which has 3 chars. There are 3 underscores present. 
                    // That makes, 64 - 7 - 8 - 4 - 5 - 3 = 37. Part 1 therefor may be 39 chars long
                    FileName =
                        fileNameTemplate.Replace("[StandardCode]", Standard.Replace("S", "").Replace("-", ""))
                                .Replace("[UserDecidedName]", UserDecidedName.ToUpper().Substring(0, UserDecidedName.Length > 39 ? 39 : UserDecidedName.Length))
                                .Replace("[ProducerCode]", ProducerCode.PadRight(4, char.Parse("0")))
                                .Replace("[Sequence]", $"{validTimeStamp.ToString("yyyyMMdd_HHmm")}");

                    DataContainer.MetadataAttributes = InsertProductSpecificAttributes(DataContainer.MetadataAttributes);

                    var fullFileName =
                        @$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}\{FileName}";

                    var xmlDoc = new XmlDocument();
                    xmlDoc.Load(TemplateName);
                    var root = new H5File();

                    var s111ProductNode = xmlDoc.SelectSingleNode("S111Product");
                    if (s111ProductNode != null && s111ProductNode.HasChildNodes)
                    {
                        ValidateAttributeValues(s111ProductNode, DataContainer.MetadataAttributes);
                        Dictionary<string, H5Attribute> mainAttributes = ParseXMLTemplate(s111ProductNode, DataContainer.MetadataAttributes, "/");
                        foreach (KeyValuePair<string, H5Attribute> attribute in mainAttributes)
                        {
                            root.Attributes.Add(attribute.Key, attribute.Value);
                        }

                        var groupNodes = s111ProductNode.SelectNodes(@"Group");
                        if (groupNodes != null && groupNodes.Count > 0)
                        {
                            foreach (XmlNode groupNode in groupNodes)
                            {
                                var isFeature = GetXMLTemplateAttributeValue(groupNode, "feature");
                                if (isFeature.ToUpper().Equals("TRUE"))
                                {
                                    // Group contains a feature. Determine feature type. Group name contains feature type
                                    string featureType = GetXMLTemplateAttributeValue(groupNode, "name");

                                    if (!String.IsNullOrEmpty(featureType) && ValidFeatureTypes.Contains(featureType))
                                    {
                                        var factory = new GroupFactory("DCF2");
                                        var surfaceCurrentFeature = factory.Create(featureType);
                                        if (surfaceCurrentFeature != null)
                                        {
                                            // now set data container and start HDF5 write
                                            surfaceCurrentFeature.Data = localData.ToArray();
                                            DataContainer.MetadataAttributes = surfaceCurrentFeature.CreateAttributeValues(groupNode, DataContainer.MetadataAttributes);
                                            (var names, var groups, DataContainer.MetadataAttributes) = surfaceCurrentFeature.Write<SurfaceCurrentInstance>(groupNode, DataContainer.MetadataAttributes);
                                            for (int i = 0; i < names.Length; i++)
                                            {
                                                root.Add(names[i], groups[i]);
                                            }

                                            DataContainer.MetadataAttributes = InsertStreamsDataAttributes(DataContainer.MetadataAttributes, localData);
                                            MetadataBuilder.ParseAttributes(DataContainer.MetadataAttributes);
                                        }
                                    }
                                }
                                else
                                {
                                    var h5GroupWriter = new H5_GroupWriter();
                                    (var name, var nonFeatureGroup) = h5GroupWriter.Write(groupNode, DataContainer.MetadataAttributes);
                                    root.Add(name, nonFeatureGroup);
                                }
                            }
                        }

                        var dataSetNodes = s111ProductNode.SelectNodes(@"DataSet");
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
                }
            }

            // and saves metadata to XML files
            MetadataBuilder.SaveMetadata(
                XmlNamespaces,
                "http://www.iho.int/s100/xc/5.2 https://schemas.s100dev.net/schemas/S100/5.2.0/S100Catalog/20240415/S100_ExchangeCatalogue.xsd",
                "http://standards.iso.org/iso/19115/-3/mds/2.0 https://standards.iso.org/iso/19115/-3/mds/2.0/mds.xsd");

            return this;
        }

        #endregion
    }
}
