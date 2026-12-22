using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    public class NonRegularToNonRegularGrid2DWaterLevelCdfDataImporter : CdfWaterLevelImporterBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override WaterLevelDataContainer[] ParseData()
        {
            if (_cdfDataList.Count == 0)
            {
                throw new NotImplementedException("CDF data not initialized!");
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
            var xData = reader.Read<double[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "xData");
            var yData = reader.Read<double[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "yData");
            var timeData = reader.Read<double[]>(_cdfDataList[0], CdfTemplateXmlDocument, "timeData");
            var sepData = reader.Read<float[,,]>(_cdfDataList[0], CdfTemplateXmlDocument, "sepData");
            _cdfDataList[0].Dispose();

            if (xData == null || xData?.Length == 0 || yData == null || yData?.Length == 0 || timeData == null || timeData?.Length == 0 || sepData == null || sepData?.Length == 0)
            {
                return internalDataStore;
            }

            //  retrieve data from CDF and create StreamDataItem lists
            var container = new List<WaterLevelDataContainer>();
            for (int timeInstance = 0; timeInstance < timeData.Length; timeInstance++)
            {
                var items = new WaterLevelDataItem[sepData.GetLength(1), sepData.GetLength(2)];
                DateTime timestamp = DateTime.MinValue;

                var numPoints = 0;
                for (int y = 0; y < sepData.GetLength(1); y++) // latitudes
                {
                    for (int x = 0; x < sepData.GetLength(2); x++) // longitudes
                    {
                        numPoints++;

                        WaterLevelDataItem item;
                        var height = sepData[timeInstance, y, x];
                        timestamp = DateTime.Parse("1970-01-01 00:00:00").AddMinutes(timeData[timeInstance]);

                        if (Math.Abs(height) > 1000.0f)
                        {
                            height = NO_DATA;
                        }

                        double lonSpacing = -1f;
                        if (x > 0)
                        {
                            lonSpacing = xData[y, x] - xData[y, x - 1];
                        }

                        double latSpacing = -1f;
                        if (y > 0)
                        {
                            latSpacing = yData[y, x] - yData[y - 1, x];
                        }

                        item = new WaterLevelDataItem()
                        {
                            TimeStamp = timestamp,
                            Assigned = false,
                            Height = height,
                            Longitude = xData[y, x],
                            Latitude = yData[y, x],
                            LonSpacing = lonSpacing,
                            LatSpacing = latSpacing
                        };

                        items[y, x] = item;
                    }
                }

                if (timestamp != DateTime.MinValue)
                {
                    container.Add(new WaterLevelDataContainer
                    {
                        Id = timestamp.Ticks,
                        Grid2DData = items,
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
        public static WaterLevelDataContainer[] CreatePointCloud(WaterLevelDataContainer[] instances)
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
