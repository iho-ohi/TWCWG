using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    public class BelgianTidalStreamAtlasCsvDataImporter : CsvStreamImporterBase
    {
        private struct TidalStreamValue 
        {
            public int PointNumber { get; set; }
            public int Minutes { get; set; }
            public double X { get; set; }
            public double Y { get; set; }
            public float Speed { get; set; }
            public float Direction { get; set; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override StreamDataContainer[] ParseData()
        {
            if (_csvDataFiles.Count == 0)
            {
                throw new NotImplementedException("CSV data is not initialized!");
            }

            List<TidalStreamValue> tidalStreamSpringValuesImport = ParseCsvFile(_csvDataFiles.First().Value);
            tidalStreamSpringValuesImport.Sort(delegate (TidalStreamValue item1, TidalStreamValue item2)
            {
                if (item1.Minutes.CompareTo(item2.Minutes) == 0)
                {
                    return item1.PointNumber.CompareTo(item2.PointNumber);
                }

                return item1.Minutes.CompareTo(item2.Minutes);
            });
            List<TidalStreamValue> tidalStreamNeapValuesImport = new();
            if (_csvDataFiles.Count > 1)
            {
                tidalStreamNeapValuesImport = ParseCsvFile(_csvDataFiles.Last().Value);
            }

            var containers = new List<StreamDataContainer>();
            List<int> distinctTimes = tidalStreamSpringValuesImport.Select(itm => itm.Minutes).Distinct().ToList();
            foreach (var time in distinctTimes)
            {
                var springValuesForTime = tidalStreamSpringValuesImport.Where(q => q.Minutes == time).ToList();

                DateTime timestamp = DateTime.MinValue;
                var items = new List<StreamDataItem>();
                foreach (var springValue in springValuesForTime)
                {
                    timestamp = DateTime.Parse("1970-01-01 00:00:00").AddMinutes(springValue.Minutes);
                    (double Longitude, double Latitude) coordinate;
                    if (CoordinateConverter != null)
                    {
                        coordinate = CoordinateConverter.ToWgs84(springValue.X, springValue.Y);
                    }
                    else
                    {
                        coordinate.Longitude = springValue.X;
                        coordinate.Latitude = springValue.Y;
                    }

                    double speedSpring = springValue.Speed;
                    double directionSpring = springValue.Direction;

                    double speedNeap = NO_DATA;
                    double directionNeap = NO_DATA;

                    List<TidalStreamValue> associatedNeapValues =
                        tidalStreamNeapValuesImport.Where(q => q.Minutes == springValue.Minutes && q.PointNumber == springValue.PointNumber).ToList();
                    if (associatedNeapValues.Count > 0)
                    {
                        speedNeap = associatedNeapValues[0].Speed;
                        directionNeap = associatedNeapValues[0].Direction;
                    }

                    StreamDataItem item;
                    if (!double.IsNaN(speedSpring) &&
                            !speedSpring.AboutEquals(0f) &&
                            !directionSpring.AboutEquals(0f) &&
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
                        !speedSpring.AboutEquals(0f) &&
                        !directionSpring.AboutEquals(0f) &&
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

                    items.Add(item);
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
                        Grid2DData = new StreamDataItem[0, 0],  // will be filled later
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
        /// <param name="fileContents"></param>
        /// <returns></returns>
        private List<TidalStreamValue> ParseCsvFile(string[] fileContents)
        {
            var hourMinuteRegex = new Regex(@"^(?<sign>[+-])?(?<hour>\d+)u(?<minute>\d{2})min");
            var csvReader = new CSVFileReader();
            List<TidalStreamValue> tidalStreamValuesImport = new List<TidalStreamValue>();
            foreach (string? line in fileContents)
            {
                string[] splittedLine = line.Split(SeparatorCharacter, StringSplitOptions.RemoveEmptyEntries);
                if (splittedLine.Length > 0)
                {
                    var tsValue = new TidalStreamValue();

                    var timeValue = csvReader.Read(splittedLine, CsvTemplateXmlDocument, "time");
                    var match = hourMinuteRegex.Match(timeValue); // hour-minute offset
                    if (match.Success)
                    {
                        string sign = match.Groups["sign"].Success ? match.Groups["sign"].Value : "+";
                        int hour = int.Parse(match.Groups["hour"].Value);
                        int minute = int.Parse(match.Groups["minute"].Value);
                        if (sign == "-")
                        {
                            hour = -hour;
                            minute = -minute;
                        }

                        tsValue.Minutes = hour * 60 + minute;
                    }

                    var pointValue = csvReader.Read(splittedLine, CsvTemplateXmlDocument, "point");
                    if (int.TryParse(pointValue, out var point))
                    {
                        tsValue.PointNumber = point;
                    }

                    var xValue = csvReader.Read(splittedLine, CsvTemplateXmlDocument, "x");
                    if (double.TryParse(xValue.Replace(",", "."), NumberStyles.Float, new CultureInfo("en-US"), out var x))
                    {
                        tsValue.X = x;
                    }

                    var yValue = csvReader.Read(splittedLine, CsvTemplateXmlDocument, "y");
                    if (double.TryParse(yValue.Replace(",", "."), NumberStyles.Float, new CultureInfo("en-US"), out var y))
                    {
                        tsValue.Y = y;
                    }

                    var magValue = csvReader.Read(splittedLine, CsvTemplateXmlDocument, "mag");
                    if (float.TryParse(magValue.Replace(",", "."), NumberStyles.Float, new CultureInfo("en-US"), out var mag))
                    {
                        tsValue.Speed = mag;
                    }

                    var dirValue = csvReader.Read(splittedLine, CsvTemplateXmlDocument, "dir");
                    if (float.TryParse(dirValue.Replace(",", "."), NumberStyles.Float, new CultureInfo("en-US"), out var dir))
                    {
                        tsValue.Direction = dir;
                    }

                    tidalStreamValuesImport.Add(tsValue);
                }
            }

            return tidalStreamValuesImport;
        }
    }
}
