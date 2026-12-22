using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    public class BelgianTidalStreamAtlasCdfDataImporter : LinearCdfStreamImporterBase
    {
        /// <summary>
        ///     Parses the data
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override StreamDataContainer[] ParseData()
        {
            if (_cdfDataList.Count == 0)
            {
                throw new NotImplementedException("CDF data is not initialized.");
            }

            if (_cdfDataList[0].Metadata?.Count > 0)
            {
                foreach (KeyValuePair<string, object> item in _cdfDataList[^1].Metadata)
                {
                    MetaDataValues.Add(item.Key, item.Value?.ToString() ?? System.String.Empty);
                }
            }

            var reader = new NetCDFReader();
            var xData = reader.Read<double[]>(_cdfDataList[0], CdfTemplateXmlDocument, "xData");
            var yData = reader.Read<double[]>(_cdfDataList[0], CdfTemplateXmlDocument, "yData");
            var timeSpringData = reader.Read<double[]>(_cdfDataList[0], CdfTemplateXmlDocument, "timeData");
            var velvSpringData = reader.Read<Single[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "velvData");
            var veluSpringData = reader.Read<Single[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "veluData");
            _cdfDataList[0].Dispose();

            float[,]? velvNeapData = null;
            float[,]? veluNeapData = null;
            if (_cdfDataList.Count > 1)
            {
                var xDataNeap = reader.Read<double[]>(_cdfDataList[1], CdfTemplateXmlDocument, "xData");
                var yDataNeap = reader.Read<double[]>(_cdfDataList[1], CdfTemplateXmlDocument, "yData");
                if (xData != null && xDataNeap != null && !xData.Sum().Equals(xDataNeap.Sum()) &&
                    yData != null && yDataNeap != null && !yData.Sum().Equals(yDataNeap.Sum()))
                {
                    throw new CdfDataSetPreConditionCheckException("Spring- and Neap datasets describe different geographic points!");
                }

                velvNeapData = reader.Read<Single[,]>(_cdfDataList[1], CdfTemplateXmlDocument, "velvData");
                veluNeapData = reader.Read<Single[,]>(_cdfDataList[1], CdfTemplateXmlDocument, "veluData");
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
            var containers = new List<StreamDataContainer>();
            for (int timeInstance = 0; timeInstance < timeSpringData?.Length; timeInstance++)
            {
                var items = new StreamDataItem[veluSpringData.GetLength(1)]; // 1D array
                DateTime timestamp = DateTime.MinValue;

                for (int i = 0; i < velvSpringData.GetLength(1); i++)
                {
                    float veluSpring = veluSpringData[timeInstance, i]; //E/W component
                    float velvSpring = velvSpringData[timeInstance, i]; //N/S component
                    float veluNeap = NO_DATA;
                    float velvNeap = NO_DATA;
                    if (veluNeapData != null && velvNeapData != null)
                    {
                        veluNeap = veluNeapData[timeInstance, i]; //E/W component
                        velvNeap = velvNeapData[timeInstance, i]; //N/S component
                    }

                    timestamp = DateTime.Parse("1970-01-01 00:00:00").AddMinutes(timeSpringData[timeInstance]);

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
                    if (!veluSpring.AboutEquals(NO_DATA) && !velvSpring.AboutEquals(NO_DATA))
                    {
                        (var speedSpring, var directionSpring) = CalculateSpeedAndDirectionFromVector(veluSpring, velvSpring);

                        double speedNeap = NO_DATA;
                        double directionNeap = NO_DATA;
                        if (!veluNeap.AboutEquals(NO_DATA) && !velvNeap.AboutEquals(NO_DATA))
                        {
                            (speedNeap, directionNeap) = CalculateSpeedAndDirectionFromVector(veluNeap, velvNeap);
                        }

                        if (!double.IsNaN(speedSpring) &&
                            !speedSpring.AboutEquals(NO_DATA) &&
                            !directionSpring.AboutEquals(NO_DATA) &&
                            directionSpring <= 360f &&
                            speedNeap.AboutEquals(NO_DATA) &&
                            directionNeap.AboutEquals(NO_DATA))
                        {
                            item = new StreamDataItem
                            {
                                TimeStamp = timestamp,
                                Longitude = coordinate.Longitude,
                                Latitude = coordinate.Latitude,
                                LonSpacing = NO_DATA,
                                LatSpacing = NO_DATA,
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

                            item = new StreamDataItem
                            {
                                TimeStamp = timestamp,
                                Longitude = coordinate.Longitude,
                                Latitude = coordinate.Latitude,
                                LonSpacing = NO_DATA,
                                LatSpacing = NO_DATA,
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
                            item = new StreamDataItem
                            {
                                TimeStamp = timestamp,
                                Longitude = coordinate.Longitude,
                                Latitude = coordinate.Latitude,
                                LonSpacing = NO_DATA,
                                LatSpacing = NO_DATA,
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
                        item = new StreamDataItem
                        {
                            TimeStamp = timestamp,
                            Longitude = coordinate.Longitude,
                            Latitude = coordinate.Latitude,
                            LonSpacing = NO_DATA,
                            LatSpacing = NO_DATA,
                            Direction = NO_DATA,
                            Speed = NO_DATA,
                            DirectionSpring = NO_DATA,
                            DirectionNeap = NO_DATA,
                            SpeedSpring = NO_DATA,
                            SpeedNeap = NO_DATA
                        };
                    }

                    items[i] = item;
                }

                if (timestamp != DateTime.MinValue)
                {
                    var xmlDoc = new XmlDocument();
                    xmlDoc.Load(Path.Combine(Hp33DataPath, ReferenceTidalStation));

                    var tidalExtremesAnalyser = new TidalExtremesAnalyser();
                    TidalExtreme[] tidalExtremes = Array.ConvertAll(tidalExtremesAnalyser.Parse(xmlDoc),
                        t => new TidalExtreme()
                        {
                            DaysAfterMoonPhase = ((TidalExtreme)t).DaysAfterMoonPhase,
                            Height = ((TidalExtreme)t).Height,
                            MoonPhase = ((TidalExtreme)t).MoonPhase,
                            TideType = ((TidalExtreme)t).TideType,
                            TimeStamp = t.TimeStamp
                        });

                    var highWaterMarks = tidalExtremes.Where(q => q.TideType == TidalExtremeNameEnum.High).ToList();

                    containers.Add(new StreamDataContainer
                    {
                        Id = timestamp.Ticks,
                        LinearData = items.ToList(),
                        Grid2DData = new StreamDataItem[0, 0],  // will be created later
                        TimeSeriesIsRelative = this.InputIsRelativeTimeSeries,
                        ReferenceTimePoints = highWaterMarks,
                        StartDate = this.StartTimeDataSeries,
                        EndDate = this.EndTimeDataSeries
                    });
                }
            }

            if (WriteDebugGMLFile)
            {
                var debugWriter = new DebugGMLWriter();
                debugWriter.AddDataSet(containers.ToArray(), 0);
                debugWriter.CreateGMLFile();
            }

            return CreatePointCloud(containers.ToArray());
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="velu"></param>
        /// <param name="velv"></param>
        /// <returns></returns>
        private (double speed, double direction) CalculateSpeedAndDirectionFromVector(double velu, double velv)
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
    }
}
