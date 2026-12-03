using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    public class NiozCdfDataImporter : CdfStreamImporterBase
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
            var northData = reader.Read<Single[,,]>(_cdfDataList[0], CdfTemplateXmlDocument, "northData");
            var eastData = reader.Read<Single[,,]>(_cdfDataList[0], CdfTemplateXmlDocument, "eastData");
            var longitudeData = reader.Read<Single[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "longitudeData");
            var latitudeData = reader.Read<Single[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "latitudeData");
            var timeData = reader.Read<Int64[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "timeData");
            var dayData = reader.Read<Int64[,]>(_cdfDataList[0], CdfTemplateXmlDocument, "dayData");
            _cdfDataList[0].Dispose();

            if (timeData == null || timeData?.Length == 0 || northData == null || northData?.Length == 0 || eastData == null || eastData?.Length == 0 || longitudeData == null || longitudeData?.Length == 0 || latitudeData == null || latitudeData?.Length == 0)
            {
                return Array.Empty<StreamDataContainer>();
            }

            //  retrieve data from CDF and create StreamDataItem lists
            var timeInstances = new Dictionary<long, List<StreamDataItem>>();
            int i = 0;
            for (int instance = 0; instance < timeData.GetLength(0); instance++)
            {
                var items = new List<StreamDataItem>();

                for (int maxLat = 0; maxLat < timeData.GetLength(1); maxLat++)
                {
                    var timestamp = DateTime.Parse("2000-01-01").AddDays(dayData[instance, maxLat]).AddSeconds(timeData[instance, maxLat]);
                    var velv = northData[instance, maxLat, 0]; //z-value = 0
                    var velu = eastData[instance, maxLat, 0]; //z-value = 0
                    var lon = longitudeData[instance, maxLat];
                    var lat = latitudeData[instance, maxLat];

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

                    float speed = (float)(Math.Sqrt((velu * velu) + (velv * velv)) * 1.9438444924406); // in knots

                    if (!double.IsNaN(speed))
                    {
                        var newStreamDataItem = new StreamDataItem
                        {
                            TimeStamp = timestamp,
                            Direction = (float)Math.Round(direction, 1),
                            Longitude = lon,
                            Latitude = lat,
                            Speed = (float)Math.Round(speed, 2)
                        };
                        items.Add(newStreamDataItem);
                    }
                }

                timeInstances.Add(i++, items);
            }

            // measurements can have irregularities in their timestamps. Sort lo/hi on timestamp
            var container = new List<StreamDataContainer>();
            foreach (KeyValuePair<long, List<StreamDataItem>> timeInstance in timeInstances)
            {
                timeInstance.Value.Sort(delegate (StreamDataItem item1, StreamDataItem item2)
                {
                    return item1.TimeStamp.CompareTo(item2.TimeStamp);
                });

                container.Add(new StreamDataContainer
                {
                    Id = timeInstance.Key,
                    LinearData = timeInstance.Value,
                });
            }

            internalDataStore = container.ToArray();
            return internalDataStore;
        }
    }
}
