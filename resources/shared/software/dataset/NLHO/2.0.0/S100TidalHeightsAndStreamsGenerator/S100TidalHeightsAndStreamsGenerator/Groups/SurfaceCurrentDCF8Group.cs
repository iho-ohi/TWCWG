using PureHDF;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    /// <summary>
    ///     SurfaceCurrent is a feature. Every feature is a specified H5_GroupWriter that is able to write
    ///     encapsulated data to the Hdf5 output format an H5_GroupWriter is able to generate.
    /// </summary>
    public class SurfaceCurrentDCF8Group : GroupBase
    {
        public long H5_GroupId { get; set; }
        public bool _instance;

        /// <summary>
        /// 
        /// </summary>
        public SurfaceCurrentDCF8Group()
        {
            Data = new StationDataContainer[0];
            _instance = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public SurfaceCurrentDCF8Group(bool instance)
        {
            Data = new StationDataContainer[0];
            _instance = instance;
        }

        /// <summary>
        ///     Creates attributes and assigns auto or static values to the attributes
        /// </summary>
        /// <param name="templateNode">node of the element in the S111 XML template</param>
        /// <param name="attributesDictionary">input attribute dictionary</param>
        /// <returns>altered attribute dictionary</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Dictionary<string, string> CreateAttributeValues(XmlNode templateNode, Dictionary<string, string> attributesDictionary, short timeIndex = -1)
        {
            if (Data == null || Data.Length == 0)
            {
                throw new ArgumentNullException("Data");
            }

            var localAttributesDictionary = new Dictionary<string, string>(attributesDictionary);

            XmlNodeList? attributeNodes = templateNode.SelectNodes("Attributes/Attribute");
            if (attributeNodes != null && attributeNodes.Count > 0)
            {
                string level = GetLevel(templateNode) + "/";

                foreach (XmlNode attributeNode in attributeNodes)
                {
                    if (attributeNode.Attributes?.Count > 0)
                    {
                        var name = attributeNode.Attributes["name"]?.InnerText.ToString() ?? string.Empty;
                        var type = attributeNode.Attributes["type"]?.InnerText.ToString() ?? string.Empty;
                        var mask = attributeNode.Attributes["mask"]?.InnerText.ToString() ?? string.Empty;
                        var fillValue = attributeNode.Attributes["fillValue"]?.InnerText.ToString() ?? string.Empty;
                        var minOccurs = attributeNode.Attributes["minOccurs"]?.InnerText.ToString() ?? string.Empty;
                        var maxOccurs = attributeNode.Attributes["maxOccurs"]?.InnerText.ToString() ?? string.Empty;
                        var minInclusive = attributeNode.Attributes["minInclusive"]?.InnerText.ToString() ?? string.Empty;
                        var maxInclusive = attributeNode.Attributes["maxInclusive"]?.InnerText.ToString() ?? string.Empty;
                        var minExclusive = attributeNode.Attributes["minExclusive"]?.InnerText.ToString() ?? string.Empty;

                        var key = $"{level}{name}";
                        if (localAttributesDictionary.ContainsKey(key) == false)
                        {
                            if (_instance)
                            {
                                switch (name.ToUpper())
                                {
                                    case "DATETIMEOFFIRSTRECORD":
                                        var minTimeStamp = DateTime.MaxValue;
                                        if (Data?.Length > 0)
                                        {
                                            foreach (StationDataContainer station in Data)
                                            {
                                                DateTime? min = station.TimeSeries?.Select(v => v.Value.MinBy(h => h.TimeStamp)).MinBy(r => r?.TimeStamp)?.TimeStamp;
                                                if (min != null && min < minTimeStamp)
                                                {
                                                    minTimeStamp = (DateTime)min;
                                                }
                                            }
                                        }

                                        if (minTimeStamp != DateTime.MaxValue)
                                        {
                                            localAttributesDictionary.Add(key, minTimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    case "DATETIMEOFLASTRECORD":
                                        var maxTimeStamp = DateTime.MinValue;
                                        if (Data?.Length > 0)
                                        {
                                            foreach (StationDataContainer station in Data)
                                            {
                                                DateTime? max = station.TimeSeries?.Select(v => v.Value.MaxBy(h => h.TimeStamp)).MaxBy(r => r?.TimeStamp)?.TimeStamp;
                                                if (max != null && max > maxTimeStamp)
                                                {
                                                    maxTimeStamp = (DateTime)max;
                                                }
                                            }
                                        }

                                        if (maxTimeStamp != DateTime.MinValue)
                                        {
                                            localAttributesDictionary.Add(key, maxTimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    case "EASTBOUNDLONGITUDE":
                                        var eastBoundLongitude = localAttributesDictionary["/eastBoundLongitude"];
                                        localAttributesDictionary.Add(key, eastBoundLongitude);
                                        break;

                                    case "NORTHBOUNDLATITUDE":
                                        var northBoundLatitude = localAttributesDictionary["/northBoundLatitude"];
                                        localAttributesDictionary.Add(key, northBoundLatitude);
                                        break;

                                    case "NUMBEROFSTATIONS":
                                        localAttributesDictionary.Add(key, Data?.Length.ToString() ?? "0");
                                        break;

                                    case "NUMBEROFTIMES":
                                        if (Data?.Length > 0)
                                        {
                                            int totalNumberOfTimes = 0;
                                            foreach (StationDataContainer station in Data)
                                            {
                                                if (station.TimeSeries.Count > 0)
                                                {
                                                    foreach (KeyValuePair<int, List<TidalStream>> timeSerie in station.TimeSeries)
                                                    {
                                                        totalNumberOfTimes += timeSerie.Value.Count();
                                                    }
                                                }
                                            }

                                            localAttributesDictionary.Add(key, totalNumberOfTimes.ToString());
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    case "NUMGRP":
                                        localAttributesDictionary.Add(key, Data?.Length.ToString() ?? "0");
                                        break;

                                    case "SOUTHBOUNDLATITUDE":
                                        var southBoundLatitude = localAttributesDictionary["/southBoundLatitude"];
                                        localAttributesDictionary.Add(key, southBoundLatitude);
                                        break;

                                    case "TIMERECORDINTERVAL":
                                        int times = 0;

                                        if (Data?.Length > 0)
                                        {
                                            if (((StationDataContainer)Data[0]).TimeSeries.Count > 0)
                                            {
                                                times = ((StationDataContainer)Data[0]).TimeSeries.First().Value.Count();
                                            }
                                            else if (((StationDataContainer)Data[0]).TidalHeights.Length > 0)
                                            {
                                                times = ((StationDataContainer)Data[0]).TidalHeights.Length;
                                            }
                                        }

                                        if (times > 1 && Data?.Length > 0)
                                        {
                                            if (((StationDataContainer)Data[0]).TimeSeries.Count > 0 && ((StationDataContainer)Data[0]).TimeSeries.First().Value.Count() > 1)
                                            {
                                                var diff = ((StationDataContainer)Data[0]).TimeSeries.First().Value[1].TimeStamp - ((StationDataContainer)Data[0]).TimeSeries.First().Value[0].TimeStamp;
                                                localAttributesDictionary.Add(key, diff.TotalSeconds.ToString());
                                            }
                                            else if (((StationDataContainer)Data[0]).TidalHeights.Length > 1)
                                            {
                                                var diff = ((StationDataContainer)Data[0]).TidalHeights[1].TimeStamp - ((StationDataContainer)Data[0]).TidalHeights[0].TimeStamp;
                                                localAttributesDictionary.Add(key, diff.TotalSeconds.ToString());
                                            }
                                        }
                                        break;

                                    case "WESTBOUNDLONGITUDE":
                                        var westBoundLongitude = localAttributesDictionary["/westBoundLongitude"];
                                        localAttributesDictionary.Add(key, westBoundLongitude);
                                        break;

                                    default:
                                        if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;
                                }
                            }
                            else
                            {
                                switch (name.ToUpper())
                                {
                                    case "MAXDATASETCURRENTSPEED":
                                        double maxHeight = -1.0;

                                        if (Data?.Length > 0)
                                        {
                                            foreach (StationDataContainer station in Data)
                                            {
                                                TidalStream? max = station.TimeSeries?.Select(v => v.Value.MaxBy(h => h.Speed))?.MaxBy(r => r?.Speed);
                                                if (max?.Speed > maxHeight)
                                                {
                                                    maxHeight = max.Speed;
                                                }
                                            }
                                        }

                                        if (maxHeight != -1.0)
                                        {
                                            localAttributesDictionary.Add(key, maxHeight.ToString(new CultureInfo("en-US")));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    case "MINDATASETCURRENTSPEED":
                                        double minHeight = 999.0;

                                        if (Data?.Length > 0)
                                        {
                                            foreach (StationDataContainer station in Data)
                                            {
                                                TidalStream? min = station.TimeSeries?.Select(v => v.Value.MinBy(h => h.Speed))?.MinBy(r => r?.Speed);
                                                if (min?.Speed < minHeight && min?.Speed > 0.0)
                                                {
                                                    minHeight = min.Speed;
                                                }
                                            }
                                        }

                                        if (minHeight != 999.0)
                                        {
                                            localAttributesDictionary.Add(key, minHeight.ToString(new CultureInfo("en-US")));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    case "NUMINSTANCES":
                                        if (Data?.Length > 0 && ((StationDataContainer)Data.First()).TimeSeries.Count() > 0)
                                        {
                                            localAttributesDictionary.Add(key, ((StationDataContainer)Data.First()).TimeSeries.Count.ToString(new CultureInfo("en-US")));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    default:
                                        if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;
                                }
                            }
                        }
                        else
                        {
                            switch (name.ToUpper())
                            {
                                case "TIMERECORDINTERVAL":
                                    int times = 0;

                                    if (((StationDataContainer)Data[0]).TimeSeries.Count > 0)
                                    {
                                        times = ((StationDataContainer)Data[0]).TimeSeries.First().Value.Count();
                                    }
                                    else if (((StationDataContainer)Data[0]).TidalHeights.Length > 0)
                                    {
                                        times = ((StationDataContainer)Data[0]).TidalHeights.Length;
                                    }

                                    if (times == 1)
                                    {
                                        localAttributesDictionary.Remove(key);

                                        var timeIntervalIndexKey = "";
                                        foreach (var keyValuePairs in localAttributesDictionary)
                                        {
                                            if (keyValuePairs.Key.ToUpper().Contains("TIMEINTERVALINDEX"))
                                            {
                                                timeIntervalIndexKey = keyValuePairs.Key;
                                            }
                                        }

                                        if (String.IsNullOrEmpty(timeIntervalIndexKey) == false)
                                        {
                                            localAttributesDictionary.Remove(timeIntervalIndexKey);
                                            localAttributesDictionary.Add(timeIntervalIndexKey, "0");
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                }
            }

            ValidateAttributeValues(templateNode, localAttributesDictionary);
            return localAttributesDictionary;
        }

        /// <summary>
        ///     Writes group and its attributes to an H5 Group 
        /// </summary>
        /// <param name="parentGroupId"></param>
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        public override (string[] name, H5Group[] group, Dictionary<string, string> localAttributes) Write<T>(XmlNode templateNode, Dictionary<string, string> attributesDictionary, string parentLevel = "")
        {
            StationDataContainer[] localData = Array.ConvertAll(Data ?? new object[0], s => new StationDataContainer
            {
                Foid = ((StationDataContainer)s).Foid,
                Name = ((StationDataContainer)s).Name,
                NearestTidalStation = ((StationDataContainer)s).NearestTidalStation,
                Position = ((StationDataContainer)s).Position,
                Longitude = ((StationDataContainer)s).Longitude,
                Latitude = ((StationDataContainer)s).Latitude,
                TidalExtremes = Array.ConvertAll(((StationDataContainer)s).TidalExtremes, te => new TidalExtreme
                {
                    DaysAfterMoonPhase = te.DaysAfterMoonPhase,
                    Height = te.Height,
                    MoonPhase = te.MoonPhase,
                    TideType = te.TideType,
                    TimeStamp = te.TimeStamp
                }),
                TidalStreams = Array.ConvertAll(((StationDataContainer)s).TidalStreams, ts => new TidalStream
                {
                    Direction = ts.Direction,
                    Speed = ts.Speed,
                    HourlyOffsetInSeconds = ts.HourlyOffsetInSeconds,
                    NeapValue = ts.NeapValue,
                    SpringValue = ts.SpringValue,
                    TimeStamp = ts.TimeStamp
                }),
                TimeSeries = new Dictionary<int, List<TidalStream>>(((StationDataContainer)s).TimeSeries)
            }); 

            string baseGroupName = "";
            if (templateNode.Attributes != null && templateNode.Attributes.Count > 0)
            {
                baseGroupName = GetXMLTemplateAttributeValue(templateNode, "name");

                string multiple = GetXMLTemplateAttributeValue(templateNode, "multiple");
                if (multiple.ToUpper().Equals("TRUE"))
                {
                    string upperLimitValue = GetXMLTemplateAttributeValue(templateNode, "upper_limit");
                    if (!short.TryParse(upperLimitValue, out short upperLimit))
                    {
                        upperLimit = 1;
                    }

                    var duplicatedStationData = new StationDataContainer[localData.Length];
                    Array.Copy(localData, duplicatedStationData, localData.Length);

                    int numberOfTimeSeries = localData.Select(ts => ts.TimeSeries.Count).Max();
                    int i = 0;
                    var names = new List<string>();
                    var groups = new List<H5Group>();

                    do
                    {
                        var localStationData = new List<StationDataContainer>();
                        // Create a local segmented Data storage container
                        foreach (StationDataContainer station in duplicatedStationData)
                        {
                            if (i < station.TimeSeries.Count)
                            {
                                int firstKeyValue = station.TimeSeries.First().Key;
                                localStationData.Add(new StationDataContainer
                                {
                                    Foid = station.Foid,
                                    Name = station.Name,
                                    NearestTidalStation = station.NearestTidalStation,
                                    Position = station.Position,
                                    Longitude = station.Longitude,
                                    Latitude = station.Latitude,
                                    TidalExtremes = station.TidalExtremes,
                                    TidalStreams = station.TidalStreams,
                                    TimeSeries = new Dictionary<int, List<TidalStream>> { { 1, station.TimeSeries[i + firstKeyValue] } }
                                });
                            }
                        }

                        Data = localStationData.ToArray();

                        // and now create auto generated variables
                        var localAttributesDictionary = CreateAttributeValues(templateNode, attributesDictionary);

                        string groupName = "";
                        if (upperLimitValue.Length == 2)
                        {
                            groupName = $"{baseGroupName}_{(++i).ToString("00")}";
                        }
                        else if (upperLimitValue.Length == 3)
                        {
                            groupName = $"{baseGroupName}_{(++i).ToString("000")}";
                        }
                        names.Add(groupName);

                        // make a valid level indentifier
                        string level = GetLevel(templateNode) + "/";
                        string[] splittedLevels = level.Split(new[] { "/" }, StringSplitOptions.RemoveEmptyEntries);
                        if (splittedLevels.Length > 0)
                        {
                            splittedLevels[splittedLevels.Length - 1] = splittedLevels[splittedLevels.Length - 1].Replace($"{baseGroupName}_x", groupName);
                        }
                        level = String.Join("/", splittedLevels) + "/";
                        splittedLevels = new string[0];

                        // parse template at level and insert data
                        Dictionary<string, H5Attribute> processedAttributes = ParseXMLTemplate(templateNode, localAttributesDictionary, level);
                        var surfaceCurrentFeatureGroup = new H5Group();
                        foreach (var attribute in processedAttributes)
                        {
                            surfaceCurrentFeatureGroup.Attributes.Add(attribute.Key, attribute.Value);
                        }

                        var groupNodes = templateNode.SelectNodes("Group");
                        if (groupNodes != null && groupNodes.Count > 0)  
                        {
                            foreach (XmlNode groupNode in groupNodes)
                            {
                                if (groupNode != null)
                                {
                                    string objectTypeName = groupNode.Attributes?["name"]?.Value.ToString() ?? string.Empty;

                                    if (!String.IsNullOrEmpty(objectTypeName))
                                    {
                                        var groupFactory = new GroupFactory("DCF8");
                                        var groupInstance = groupFactory.Create(objectTypeName);
                                        groupInstance.Data = localStationData.ToArray();
                                        (string[]? name, H5Group[]? featureInstanceGroup, localAttributesDictionary) = groupInstance.Write<SurfaceCurrentInstance>(groupNode, localAttributesDictionary, level);

                                        for (int j = 0; j < name.Length; j++)
                                        {
                                            surfaceCurrentFeatureGroup.Add(name[j], featureInstanceGroup[j]);
                                        }
                                    }
                                }
                            }
                        }

                        var dataSetNodes = templateNode.SelectNodes("DataSet");
                        if (dataSetNodes != null && dataSetNodes.Count > 0)
                        {
                            // analyse template, retrieve structure and parse Data into template format
                            foreach (XmlNode dataSetNode in dataSetNodes)
                            {
                                if (dataSetNode != null)
                                {
                                    string objectTypeName = dataSetNode.Attributes?["name"]?.Value.ToString() ?? string.Empty;
                                    if (!String.IsNullOrEmpty(objectTypeName))
                                    {
                                        var dataSetFactory = new DataSetFactory();
                                        var dataSetInstance = dataSetFactory.Create(objectTypeName);
                                        dataSetInstance.Data = localStationData.ToArray();
                                        (var name, var dataset) = dataSetInstance.Write<SurfaceCurrentInstance>(dataSetNode, localAttributesDictionary, level);
                                        surfaceCurrentFeatureGroup.Add(name, dataset);
                                    }
                                }
                            }
                        }

                        groups.Add(surfaceCurrentFeatureGroup);
                    }
                    while (i < numberOfTimeSeries && i < upperLimit);

                    return (names.ToArray(), groups.ToArray(), attributesDictionary);
                }
                else
                {
                    string level = GetLevel(templateNode) + "/";

                    Dictionary<string, H5Attribute> processedAttributes = ParseXMLTemplate(templateNode, attributesDictionary, level);
                    var surfaceCurrentFeatureGroup = new H5Group();
                    foreach (var attribute in processedAttributes)
                    {
                        surfaceCurrentFeatureGroup.Attributes.Add(attribute.Key, attribute.Value);
                    }

                    var groupNodes = templateNode.SelectNodes(@"Group");
                    if (groupNodes != null && groupNodes.Count > 0)
                    {
                        foreach (XmlNode groupNode in groupNodes)
                        {
                            var surfaceCurrentGroup = new SurfaceCurrentDCF8Group(true)
                            {
                                Data = localData
                            };
                            (string[]? name, H5Group[]? featureInstanceGroup, attributesDictionary) = surfaceCurrentGroup.Write<SurfaceCurrentInstance>(groupNode, attributesDictionary);
                            for (int j = 0; j < name.Length; j++)
                            {
                                surfaceCurrentFeatureGroup.Add(name[j], featureInstanceGroup[j]);
                            }
                        }
                    }

                    var dataSetNodes = templateNode.SelectNodes(@"DataSet");
                    if (dataSetNodes != null && dataSetNodes.Count > 0)
                    {
                        foreach (XmlNode dataSetNode in dataSetNodes)
                        {
                            var h5dataSetWriter = new H5_DatasetWriter();
                            Dictionary<string, object> dictionary = h5dataSetWriter.Write(dataSetNode, attributesDictionary);
                            surfaceCurrentFeatureGroup.Add(dictionary.First().Key, dictionary.First().Value);
                        }
                    }

                    return (new string[] { baseGroupName }, new H5Group[] { surfaceCurrentFeatureGroup }, attributesDictionary);
                }
            }

            throw new GroupCreationException("Cannot create a SurfaceCurrent HDF5 group from an invalid or empty definition!");
        }
    }
}
