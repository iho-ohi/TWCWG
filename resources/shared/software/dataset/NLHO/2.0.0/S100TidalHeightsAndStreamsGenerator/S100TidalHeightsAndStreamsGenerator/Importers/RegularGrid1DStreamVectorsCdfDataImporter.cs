using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    /// <summary>
    ///     A streams importer that expects CDF file format and expects vectors stored in the file that need to be calculated to speed and direction
    /// </summary>
    public class RegularGrid1DStreamVectorsCdfDataImporter : LinearCdfStreamImporterBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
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

            var reader = new NetCDFReader();
            var xData = reader.Read<double[]>(_cdfDataList[0], CdfTemplateXmlDocument, "xData");
            var yData = reader.Read<double[]>(_cdfDataList[0], CdfTemplateXmlDocument, "yData");
            var timeData = reader.Read<double[]>(_cdfDataList[0], CdfTemplateXmlDocument, "timeData");
            var velvData = reader.Read<Single[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "velvData");
            var veluData = reader.Read<Single[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "veluData");
            _cdfDataList[0].Dispose();

            if (xData == null || xData?.Length == 0 || yData == null || yData?.Length == 0 || timeData == null || timeData?.Length == 0 || velvData == null || velvData?.Length == 0 || veluData == null || veluData?.Length == 0)
            {
                return internalDataStore;
            }

            if (velvData.GetLength(0) != veluData.GetLength(0) && velvData.GetLength(1) != veluData.GetLength(1))
            {
                return internalDataStore;
            }

            //  retrieve data from CDF and create StreamDataItem lists
            var container = new List<StreamDataContainer>();
            for (int timeInstance = 0; timeInstance < timeData.Length; timeInstance++)
            {
                var items = new StreamDataItem[veluData.GetLength(1)];
                DateTime timestamp = DateTime.MinValue;

                for (int i = 0; i < velvData.GetLength(1); i++)
                {
                    var velu = veluData[timeInstance, i]; //E/W component
                    var velv = velvData[timeInstance, i]; //N/S component

                    timestamp = DateTime.Parse("1970-01-01 00:00:00").AddMinutes(timeData[timeInstance]);

                    (double Longitude, double Latitude) coordinate;
                    if (CoordinateConverter != null)
                    {
                        coordinate = CoordinateConverter.ToWgs84(xData[i], yData[i]);
                    }
                    else
                    {
                        coordinate.Longitude = xData[i];
                        coordinate.Latitude = yData[i];
                    }

                    StreamDataItem item;
                    if (!velu.AboutEquals(NO_DATA) && !velv.AboutEquals(NO_DATA))
                    {
                        float directionOffset = (float)Math.Abs(Math.Atan(velu / velv) * (180.0 / Math.PI));
                        float direction = 0f;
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

                        float speed;
                        if (IsFlowSpeedInKnots)
                        {
                            speed = (float)(Math.Sqrt((velu * velu) + (velv * velv)));
                        }
                        else
                        {
                            speed = (float)(Math.Sqrt((velu * velu) + (velv * velv)) * 1.9438444924406); // in knots
                        }

                        if (!double.IsNaN(speed) &&
                            !speed.AboutEquals(0f) &&
                            !direction.AboutEquals(0f) &&
                            direction <= 360f)
                        {
                            item = new StreamDataItem
                            {
                                TimeStamp = timestamp,
                                Direction = (float)Math.Round(direction, 1),
                                Longitude = coordinate.Longitude,
                                Latitude = coordinate.Latitude,
                                LonSpacing = NO_DATA,
                                LatSpacing = NO_DATA,
                                Speed = (float)Math.Round(speed, 2)
                            };
                        }
                        else
                        {
                            item = new StreamDataItem
                            {
                                TimeStamp = timestamp,
                                Direction = NO_DATA,
                                Longitude = coordinate.Longitude,
                                Latitude = coordinate.Latitude,
                                LonSpacing = NO_DATA,
                                LatSpacing = NO_DATA,
                                Speed = NO_DATA
                            };
                        }
                    }
                    else
                    {
                        item = new StreamDataItem
                        {
                            TimeStamp = timestamp,
                            Direction = NO_DATA,
                            Longitude = coordinate.Longitude,
                            Latitude = coordinate.Latitude,
                            LonSpacing = NO_DATA,
                            LatSpacing = NO_DATA,
                            Speed = NO_DATA
                        };
                    }

                    items[i] = item;
                }

                if (timestamp != DateTime.MinValue)
                {
                    container.Add(new StreamDataContainer
                    {
                        Id = timestamp.Ticks,
                        LinearData = items.ToList(),
                        Grid2DData = new StreamDataItem[0, 0],  // will be filled later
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
                    if (item.LinearData != null)
                    {
                        for (int i = 0; i < item.LinearData.Count; i++)
                        {
                            points.Add((item.LinearData[i].Latitude, item.LinearData[i].Longitude));
                        }

                        item.PointCloud = points;
                    }
                }
            }

            return instances;
        }
    }
}
