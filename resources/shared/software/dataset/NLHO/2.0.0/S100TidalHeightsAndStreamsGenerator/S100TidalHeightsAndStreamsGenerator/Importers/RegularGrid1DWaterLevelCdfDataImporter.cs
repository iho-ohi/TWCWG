using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    public class RegularGrid1DWaterLevelCdfDataImporter : CdfWaterLevelImporterBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override WaterLevelDataContainer[] ParseData()
        {
            if (_cdfDataList.Count == 0)
            {
                throw new NotImplementedException("CDF not initialized!");
            }

            var internalDataStore = Array.Empty<WaterLevelDataContainer>();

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
            var sepData = reader.Read<Single[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "sepData");
            _cdfDataList[0].Dispose();

            if (xData == null || xData?.Length == 0 || yData == null || yData?.Length == 0 || timeData == null || timeData?.Length == 0 || sepData == null || sepData?.Length == 0)
            {
                return internalDataStore;
            }

            //  retrieve data from CDF and create StreamDataItem lists
            var container = new List<WaterLevelDataContainer>();
            for (int timeInstance = 0; timeInstance < timeData.Length; timeInstance++)
            {
                var items = new WaterLevelDataItem[sepData.GetLength(1)];
                DateTime timestamp = DateTime.MinValue;

                for (int i = 0; i < sepData.GetLength(1); i++)
                {
                    WaterLevelDataItem item;
                    var height = sepData[timeInstance, i]; // separation value
                    timestamp = DateTime.Parse("1970-01-01 00:00:00").AddMinutes(timeData[timeInstance]);

                    if (Math.Abs(height) > 1000.0f)
                    {
                        height = NO_DATA;
                    }

                    item = new WaterLevelDataItem()
                    {
                        TimeStamp = timestamp,
                        Assigned = false,
                        Height = height,
                        Longitude = xData[i],
                        Latitude = yData[i],
                        LonSpacing = NO_DATA,
                        LatSpacing = NO_DATA
                    };

                    items[i] = item;
                }

                if (timestamp != DateTime.MinValue)
                {
                    container.Add(new WaterLevelDataContainer
                    {
                        Id = timestamp.Ticks,
                        LinearData = items.ToList(),
                        Grid2DData = new WaterLevelDataItem[0, 0], // will be filled later
                        TimeSeriesIsRelative = false,
                        ReferenceTimePoints = new List<DateTime>(),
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
        private static WaterLevelDataContainer[] CreatePointCloud(WaterLevelDataContainer[] instances)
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
