using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    /// <summary>
    ///     A streams importer that expects CDF file format and expects vectors stored in the file that need to be calculated to speed and direction
    /// </summary>
    public class NonRegularGridStreamVectorsCdfDataImporter : NonRegularGridCdfStreamImporterBase
    {
        /// <summary>
        ///     Calculates a speed and direction from a given vector in two components
        /// </summary>
        /// <param name="velu"></param>
        /// <param name="velv"></param>
        /// <returns></returns>
        private (float speed, float direction) CalculateSpeedAndDirectionFromVector(float velu, float velv)
        {
            float directionOffset = (float)Math.Abs(Math.Atan(velu / velv) * (180.0 / Math.PI));
            float direction = NO_DATA;
            if (velu < 0.0 && velv < 0.0) // points to the SW
            {
                direction = 180f + directionOffset;
            }
            else if (velu > 0.0 && velv < 0.0) // points to the SE
            {
                direction = 180f - directionOffset;
            }
            else if (velu > 0.0 && velv > 0.0) // points to the NE
            {
                direction = directionOffset;
            }
            else if (velu < 0.0 && velv > 0.0) // points to the NW
            {
                direction = 360f - directionOffset;
            }

            float speed = NO_DATA;
            if (IsFlowSpeedInKnots)
            {
                speed = (float)(Math.Sqrt((velu * velu) + (velv * velv)));
            }
            else
            {
                speed = (float)(Math.Sqrt((velu * velu) + (velv * velv)) * 1.9438444924406); // in knots
            }

            return (speed, direction);
        }

        /// <summary>
        ///     Parses the data
        /// </summary>
        /// <returns></returns>
        public override StreamDataContainer[] ParseData()
        {
            if (_cdfDataList.Count == 0)
            {
                throw new NotImplementedException("CDF data not initialized!");
            }

            var internalDataStore = Array.Empty<StreamDataContainer>();

            if (_cdfDataList[0].Metadata?.Count > 0)
            {
                foreach (KeyValuePair<string, object> item in _cdfDataList[0].Metadata)
                {
                    MetaDataValues.Add(item.Key, item.Value?.ToString() ?? System.String.Empty);
                }
            }

            const double VELOCITY_NO_DATA = 9.96921E+36; // this value is dependent on the input file. Check if it can't be retrieved from the file itself! 

            var reader = new NetCDFReader();
            var xData = reader.Read<double[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "xData");
            var yData = reader.Read<double[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "yData");
            var timeSpringData = reader.Read<double[]>(_cdfDataList[0], CdfTemplateXmlDocument, "timeData");
            var veluSpringData = reader.Read<Single[,,]>(_cdfDataList[0], CdfTemplateXmlDocument, "veluData");
            var velvSpringData = reader.Read<Single[,,]>(_cdfDataList[0], CdfTemplateXmlDocument, "velvData");
            _cdfDataList[0].Dispose();

            float[,,]? velvNeapData = null;
            float[,,]? veluNeapData = null;
            if (_cdfDataList.Count > 1)
            {
                var xDataNeap = reader.Read<double[,]>(_cdfDataList[1], CdfTemplateXmlDocument, "xData");
                var yDataNeap = reader.Read<double[,]>(_cdfDataList[1], CdfTemplateXmlDocument, "yData");
                if (xData != null && xDataNeap != null && !xData.Sum().Equals(xDataNeap.Sum()) &&
                    yData != null && yDataNeap != null && !yData.Sum().Equals(yDataNeap.Sum()))
                {
                    throw new CdfDataSetPreConditionCheckException("Spring- and Neap datasets describe different geographic points!");
                }

                velvNeapData = reader.Read<Single[,,]>(_cdfDataList[1], CdfTemplateXmlDocument, "velvData");
                veluNeapData = reader.Read<Single[,,]>(_cdfDataList[1], CdfTemplateXmlDocument, "veluData");
                var timeNeapData = reader.Read<double[]>(_cdfDataList[1], CdfTemplateXmlDocument, "timeData");
                _cdfDataList[1].Dispose();

                if (timeNeapData != null && timeSpringData != null)
                {
                    var posInSpringData = timeNeapData.Inside(timeSpringData);
                    var posInNeapData = timeSpringData.Inside(timeNeapData);

                    if (posInNeapData == -1 && posInSpringData == -1)
                    {
                        throw new CdfDataSetPreConditionCheckException("Spring- and Neap datasets contain different timeseries!");
                    }
                }
            }

            if (xData == null || xData?.Length == 0 || yData == null || yData?.Length == 0 || timeSpringData == null || timeSpringData?.Length == 0 || velvSpringData == null || velvSpringData?.Length == 0 || veluSpringData == null || veluSpringData?.Length == 0)
            {
                return Array.Empty<StreamDataContainer>();
            }

            if (velvSpringData?.GetLength(0) != veluSpringData?.GetLength(0) && velvSpringData?.GetLength(1) != veluSpringData?.GetLength(1))
            {
                return Array.Empty<StreamDataContainer>();
            }

            //  retrieve data from CDF and create StreamDataItem lists
            var container = new List<StreamDataContainer>();
            for (int timeInstance = 0; timeInstance < timeSpringData?.GetLength(0); timeInstance++)
            {
                var items = new StreamDataItem[veluSpringData.GetLength(1), veluSpringData.GetLength(2)]; // 2D array
                DateTime timestamp = DateTime.MinValue;

                var numPoints = 0;
                for (int y = 0; y < veluSpringData.GetLength(1); y++) // latitudes
                {
                    for (int x = 0; x < veluSpringData.GetLength(2); x++) // longitudes
                    {
                        numPoints++;
                        float veluSpring = veluSpringData[timeInstance, y, x]; // E/W component
                        float velvSpring = velvSpringData[timeInstance, y, x]; // N/S component
                        float veluNeap = NO_DATA;
                        float velvNeap = NO_DATA;

                        timestamp = DateTime.Parse("1970-01-01 00:00:00", CultureInfo.InvariantCulture).AddMinutes(timeSpringData[timeInstance]);

                        if (!xData[y, x].AboutEquals(VELOCITY_NO_DATA) && !yData[y, x].AboutEquals(VELOCITY_NO_DATA))
                        {
                            StreamDataItem newStreamDataItem;
                            if (!veluSpring.AboutEquals(NO_DATA) && !velvSpring.AboutEquals(NO_DATA))
                            {
                                (var speedSpring, var directionSpring) = CalculateSpeedAndDirectionFromVector(veluSpring, velvSpring);
                                float speedNeap = NO_DATA;
                                float directionNeap = NO_DATA;

                                if (velvNeapData != null && veluNeapData != null)
                                {
                                    veluNeap = veluSpringData[timeInstance, y, x]; // E/W component
                                    velvNeap = veluSpringData[timeInstance, y, x]; // N/S component

                                    if (!veluNeap.AboutEquals(NO_DATA) && !velvNeap.AboutEquals(NO_DATA))
                                    {
                                        (speedNeap, directionNeap) = CalculateSpeedAndDirectionFromVector(veluNeap, velvNeap);
                                    }
                                }

                                if (!double.IsNaN(speedSpring) &&
                                    !speedSpring.AboutEquals(NO_DATA) &&
                                    !directionSpring.AboutEquals(NO_DATA) &&
                                    directionSpring <= 360f &&
                                    speedNeap.AboutEquals(NO_DATA) &&
                                    directionNeap.AboutEquals(NO_DATA))
                                {
                                    newStreamDataItem = new StreamDataItem
                                    {
                                        TimeStamp = timestamp,
                                        Longitude = xData[y, x],
                                        Latitude = yData[y, x],
                                        Direction = (float)Math.Round(directionSpring, 1),
                                        Speed = (float)Math.Round(speedSpring, 2),
                                        DirectionSpring = NO_DATA,
                                        DirectionNeap = NO_DATA,
                                        SpeedSpring = NO_DATA,
                                        SpeedNeap = NO_DATA
                                    };
                                }
                                else if (!double.IsNaN(speedSpring) &&
                                    !speedSpring.AboutEquals(NO_DATA) &&
                                    !directionSpring.AboutEquals(NO_DATA) &&
                                    directionSpring <= 360f &&
                                    !double.IsNaN(speedNeap) &&
                                    !speedNeap.AboutEquals(NO_DATA) &&
                                    !directionNeap.AboutEquals(NO_DATA) &&
                                    directionNeap <= 360f)
                                {

                                    newStreamDataItem = new StreamDataItem
                                    {
                                        TimeStamp = timestamp,
                                        Longitude = xData[y, x],
                                        Latitude = yData[y, x],
                                        Direction = NO_DATA,
                                        Speed = NO_DATA,
                                        DirectionSpring = (float)Math.Round(directionSpring, 1),
                                        DirectionNeap = (float)Math.Round(directionNeap, 1),
                                        SpeedSpring = (float)Math.Round(speedSpring, 2),
                                        SpeedNeap = (float)Math.Round(speedNeap, 2)
                                    };
                                }
                                else
                                {
                                    newStreamDataItem = new StreamDataItem
                                    {
                                        TimeStamp = timestamp,
                                        Longitude = xData[y, x],
                                        Latitude = yData[y, x],
                                        Direction = NO_DATA,
                                        Speed = NO_DATA,
                                        DirectionSpring = NO_DATA,
                                        DirectionNeap = NO_DATA,
                                        SpeedSpring = NO_DATA,
                                        SpeedNeap = NO_DATA
                                    };
                                }
                            }
                            else
                            {
                                newStreamDataItem = new StreamDataItem
                                {
                                    TimeStamp = timestamp,
                                    Longitude = xData[y, x],
                                    Latitude = yData[y, x],
                                    Direction = NO_DATA,
                                    Speed = NO_DATA,
                                    DirectionSpring = NO_DATA,
                                    DirectionNeap = NO_DATA,
                                    SpeedSpring = NO_DATA,
                                    SpeedNeap = NO_DATA
                                };
                            }

                            items[y, x] = newStreamDataItem;
                        }
                    }
                }

                if (timestamp != DateTime.MinValue)
                {
                    container.Add(new StreamDataContainer
                    {
                        Id = timestamp.Ticks,
                        Grid2DData = items,
                        LinearData = new List<StreamDataItem>(),
                        TimeSeriesIsRelative = false,
                        ReferenceTimePoints = new List<TidalExtreme>(),
                        StartDate = this.StartTimeDataSeries,
                        EndDate = this.EndTimeDataSeries
                    });
                }
            }

            internalDataStore = container.ToArray();

            if (WriteDebugGMLFile)
            {
                var debugWriter = new DebugGMLWriter();
                debugWriter.AddDataSet(internalDataStore, 0);
                debugWriter.CreateGMLFile();
            }

            internalDataStore = CreatePointCloud(internalDataStore);
            return internalDataStore;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        private static StreamDataContainer[] CreatePointCloud(StreamDataContainer[] instances)
        {
            if (instances.Length > 0)
            {
                foreach (var item in instances)
                {
                    var points = new List<(double Lat, double Lon)>();
                    for (int y = 0; y < item.Grid2DData.GetLength(0); y++) // latitudes
                    {
                        for (int x = 0; x < item.Grid2DData.GetLength(1); x++) // longitudes
                        {
                            if (item.Grid2DData[y, x] != null)
                            {
                                points.Add((item.Grid2DData[y, x].Latitude, item.Grid2DData[y, x].Longitude));
                            }
                        }
                    }

                    item.PointCloud = points;
                }
            }

            return instances;
        }
    }
}
