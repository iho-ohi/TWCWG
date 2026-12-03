using PureHDF;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public class WaterLevelDCF1Group : GroupBase
    {
        public long H5_GroupId { get; set; }
        public bool _instance;

        /// <summary>
        /// 
        /// </summary>
        public WaterLevelDCF1Group()
        {
            Data = new StationDataContainer[0];
            _instance = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public WaterLevelDCF1Group(bool instance)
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
        public override Dictionary<string, string> CreateAttributeValues(XmlNode templateNode, Dictionary<string, string> attributesDictionary, short timeIndex = 0)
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
                                                DateTime? min = station.TidalHeights?.Select(v => v.TimeStamp)?.Min();
                                                if (min < minTimeStamp)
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
                                                DateTime? max = station.TidalHeights?.Select(v => v.TimeStamp)?.Max();
                                                if (max > maxTimeStamp)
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
                                        localAttributesDictionary.Add(key, Data.Length.ToString());
                                        break;

                                    case "NUMBEROFTIMES":
                                        if (Data?.Length > 0)
                                        {
                                            int totalNumberOfTimes = 0;
                                            foreach (StationDataContainer station in Data)
                                            {
                                                if (station.TidalHeights.Length > 0)
                                                {
                                                    totalNumberOfTimes += station.TidalHeights.Length;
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
                                        if (Data?.Length > 0)
                                        {
                                            int totalNumberOfTimes = ((StationDataContainer[])Data).First().TidalHeights.Length;
                                            localAttributesDictionary.Add(key, totalNumberOfTimes.ToString());
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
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
                                            if (((StationDataContainer)Data[0]).TimeSeries.Count > 0 && ((StationDataContainer)Data[0]).TimeSeries.First().Value.Count() > 0)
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
                                    case "MAXDATASETHEIGHT":
                                        double maxHeight = -1.0;
                                        if (Data?.Length > 0)
                                        {
                                            foreach (StationDataContainer station in Data)
                                            {
                                                float? max = station.TidalHeights?.Select(v => v.Height)?.Max();
                                                if (max != null && max > maxHeight)
                                                {
                                                    maxHeight = (float) max;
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

                                    case "MINDATASETHEIGHT":
                                        double minHeight = 999.0;
                                        if (Data?.Length > 0)
                                        {
                                            foreach (StationDataContainer station in Data)
                                            {
                                                float? min = station.TidalHeights?.Select(v => v.Height)?.Min();
                                                if (min < minHeight)
                                                {
                                                    minHeight = (float) min;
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
                                        int numInstances = -1;

                                        if (Data?.Length > 0 && ((StationDataContainer)Data.First()).TidalHeights.Count() > 0)
                                        {
                                            numInstances = ((StationDataContainer)Data.First()).TidalHeights.Last().TimeStamp.Day;
                                        }

                                        if (numInstances != -1)
                                        {
                                            localAttributesDictionary.Add(key, numInstances.ToString());
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }

                                        // pickPriorityType depends on numInstances. Therefore this is also handled in this piece of code
                                        var pickPriorityTypeValue = string.Empty;
                                        string staticPickPriorityTypeValue = string.Empty;
                                        if (localAttributesDictionary.ContainsKey("/WaterLevel/pickPriorityType"))
                                        {
                                            staticPickPriorityTypeValue = localAttributesDictionary["/WaterLevel/pickPriorityType"];
                                            localAttributesDictionary.Remove("/WaterLevel/pickPriorityType");
                                        }
                                        else
                                        {
                                            staticPickPriorityTypeValue = "2";
                                        }

                                        for (int i = 0; i < numInstances; i++)
                                        {
                                            pickPriorityTypeValue += $"{staticPickPriorityTypeValue},";
                                        }
                                        localAttributesDictionary.Add("/WaterLevel/pickPriorityType", pickPriorityTypeValue.StripRight(1));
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
                    }
                }
            }

            ValidateAttributeValues(templateNode, localAttributesDictionary);
            return localAttributesDictionary;
        }

        /// <summary>
        ///     Writes group and its attributes to an H5 Group 
        /// </summary>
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
                TidalHeights = Array.ConvertAll(((StationDataContainer)s).TidalHeights, th => new TidalHeight { Height = th.Height, Trend = th.Trend, TimeStamp = th.TimeStamp }),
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

                    int numberOfTidalHeights = localData.Select(ts => ts.TidalHeights.Length).Max();
                    int i = 0;
                    var names = new List<string>();
                    var groups = new List<H5Group>();

                    int maxDayNumber = duplicatedStationData.First().TidalHeights.Last().TimeStamp.Day;
                    do
                    {
                        var localStationData = new List<StationDataContainer>();
                        // Create a local segmented Data storage container
                        foreach (StationDataContainer station in duplicatedStationData)
                        {
                            TidalHeight[] localTidalHeights = station.TidalHeights.ToList().Where(th => th.TimeStamp.Day == (i + 1)).ToArray();

                            localStationData.Add(new StationDataContainer
                            {
                                Foid = station.Foid,
                                Name = station.Name,
                                NearestTidalStation = station.NearestTidalStation,
                                Position = station.Position,
                                Longitude = station.Longitude,
                                Latitude = station.Latitude,
                                TidalHeights = localTidalHeights,
                                TidalExtremes = station.TidalExtremes,
                                TimeSeries = station.TimeSeries
                            });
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
                        Dictionary<string, H5Attribute> processedAttributes = ParseXMLTemplate( templateNode, localAttributesDictionary, level);
                        var waterLevelFeatureGroup = new H5Group();
                        foreach (var attribute in processedAttributes)
                        {
                            waterLevelFeatureGroup.Attributes.Add(attribute.Key, attribute.Value);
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
                                        var groupFactory = new GroupFactory("DCF1");
                                        var groupInstance = groupFactory.Create(objectTypeName);
                                        groupInstance.Data = localStationData.ToArray();
                                        (string[]? name, H5Group[]? featureInstanceGroup, localAttributesDictionary) = groupInstance.Write<WaterLevelInstance>(groupNode, localAttributesDictionary, level);

                                        for (int j = 0; j < name.Length; j++)
                                        {
                                            waterLevelFeatureGroup.Add(name[j], featureInstanceGroup[j]);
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
                                        (var name, var dataset) = dataSetInstance.Write<WaterLevelInstance>(dataSetNode, localAttributesDictionary, level);
                                        waterLevelFeatureGroup.Add(name, dataset);
                                    }
                                }
                            }
                        }

                        groups.Add(waterLevelFeatureGroup);
                    }
                    while (i < maxDayNumber && i < upperLimit);

                    return (names.ToArray(), groups.ToArray(), attributesDictionary);
                }
                else
                {
                    string level = GetLevel(templateNode) + "/";

                    Dictionary<string, H5Attribute> processedAttributes = ParseXMLTemplate( templateNode, attributesDictionary, level);                    
                    var waterLevelFeatureGroup = new H5Group();
                    foreach (var attribute in processedAttributes)
                    {
                        waterLevelFeatureGroup.Attributes.Add(attribute.Key, attribute.Value);
                    }

                    var groupNodes = templateNode.SelectNodes(@"Group");
                    if (groupNodes != null && groupNodes.Count > 0)
                    {
                        foreach (XmlNode groupNode in groupNodes)
                        {
                            var waterlevelGroup = new WaterLevelDCF1Group(true)
                            {
                                Data = localData
                            };
                            (string[]? name, H5Group[]? featureInstanceGroup, attributesDictionary) = waterlevelGroup.Write<WaterLevelInstance>(groupNode, attributesDictionary);
                            for (int j = 0; j < name.Length; j++)
                            {
                                waterLevelFeatureGroup.Add(name[j], featureInstanceGroup[j]);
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
                            waterLevelFeatureGroup.Add(dictionary.First().Key, dictionary.First().Value);
                        }
                    }

                    return (new string[] { baseGroupName }, new H5Group[] { waterLevelFeatureGroup }, attributesDictionary);
                }
            }

            throw new GroupCreationException("Cannot create a WaterLevel HDF5 group from an invalid or empty definition!");
        }
    }
}
