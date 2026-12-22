using PureHDF;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public class GroupDCF8Group : GroupBase
    {
        public long H5_GroupId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GroupDCF8Group()
        {
            Data = new StationDataContainer[0];
        }

        /// <summary>
        ///     Creates attributes and assigns auto or static values to the attributes
        /// </summary>
        /// <param name="templateNode">node of the element in the S111 XML template</param>
        /// <param name="attributesDictionary">input attribute dictionary</param>
        /// <param name="timeIndex">optional, specify index which time index is being processed<</param>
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
                            switch (name.ToUpper())
                            {
                                case "ENDDATETIME":
                                    DateTime lastTimeStamp = DateTime.MinValue;
                                    if (((StationDataContainer)Data[0]).TimeSeries.Count > 0)
                                    {
                                        lastTimeStamp = ((StationDataContainer)Data[0]).TimeSeries.First().Value.Last().TimeStamp;
                                    }
                                    else if (((StationDataContainer)Data[0]).TidalHeights.Length > 0)
                                    {
                                        lastTimeStamp = ((StationDataContainer)Data[0]).TidalHeights.Last().TimeStamp;
                                    }

                                    if (lastTimeStamp != DateTime.MinValue)
                                    {
                                        localAttributesDictionary.Add(key, lastTimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
                                    }
                                    else if (minOccurs.Equals("1"))
                                    {
                                        localAttributesDictionary.Add(key, fillValue);
                                    }
                                    break;

                                case "NUMBEROFTIMES":
                                    int times = -1;

                                    if (((StationDataContainer)Data[0]).TimeSeries.Count > 0)
                                    {
                                        times = ((StationDataContainer)Data[0]).TimeSeries.First().Value.Count();
                                    }
                                    else if (((StationDataContainer)Data[0]).TidalHeights.Length > 0)
                                    {
                                        times = ((StationDataContainer)Data[0]).TidalHeights.Length;
                                    }

                                    if (times != -1)
                                    {
                                        localAttributesDictionary.Add(key, times.ToString());
                                    }
                                    else if (minOccurs.Equals("1"))
                                    {
                                        localAttributesDictionary.Add(key, fillValue);
                                    }
                                    break;

                                case "STARTDATETIME":
                                    DateTime firstTimeStamp = DateTime.MinValue;

                                    if (((StationDataContainer)Data[0]).TimeSeries.Count > 0)
                                    {
                                        firstTimeStamp = ((StationDataContainer)Data[0]).TimeSeries.First().Value.First().TimeStamp;
                                    }
                                    else if (((StationDataContainer)Data[0]).TidalHeights.Length > 0)
                                    {
                                        firstTimeStamp = ((StationDataContainer)Data[0]).TidalHeights.First().TimeStamp;
                                    }

                                    if (firstTimeStamp != DateTime.MinValue)
                                    {
                                        localAttributesDictionary.Add(key, firstTimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
                                    }
                                    else if (minOccurs.Equals("1"))
                                    {
                                        localAttributesDictionary.Add(key, fillValue);
                                    }
                                    break;

                                case "STATIONIDENTIFICATION":
                                    var stationIdent = "????";

                                    if (Data.Length > 0)
                                    {
                                        stationIdent = ((StationDataContainer)Data[0]).Name;
                                    }

                                    if (stationIdent != "????")
                                    {
                                        localAttributesDictionary.Add(key, stationIdent);
                                    }
                                    else if (minOccurs.Equals("1"))
                                    {
                                        localAttributesDictionary.Add(key, fillValue);
                                    }
                                    break;

                                case "STATIONNAME":
                                    var stationName = "????";
                                    if (Data.Length > 0)
                                    {
                                        stationName = ((StationDataContainer)Data[0]).Name;
                                    }

                                    if (stationName != "????")
                                    {
                                        localAttributesDictionary.Add(key, stationName);
                                    }
                                    else if (minOccurs.Equals("1"))
                                    {
                                        localAttributesDictionary.Add(key, fillValue);
                                    }
                                    break;

                                case "TIMERECORDINTERVAL":
                                    times = -1;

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

                                    // to be safe, lookup right key name, i.e. make it case-insensitive
                                    var timeIntervalIndexKey = "";
                                    foreach (var keyValuePairs in localAttributesDictionary)
                                    {
                                        if (keyValuePairs.Key.ToUpper().Contains("TIMEINTERVALINDEX"))
                                        {
                                            timeIntervalIndexKey = keyValuePairs.Key;
                                            break;
                                        }
                                    }

                                    // remove any key that's present
                                    if (localAttributesDictionary.ContainsKey(timeIntervalIndexKey))
                                    {
                                        localAttributesDictionary.Remove(timeIntervalIndexKey);
                                    }
                                    localAttributesDictionary.Add(timeIntervalIndexKey, times > 1 ? "1" : "0");

                                    if (times > 1)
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
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="parentLevel"></param>
        public override (string[] name, H5Group[] group, Dictionary<string, string> localAttributes) Write<T>(XmlNode templateNode, Dictionary<string, string> attributesDictionary, string parentLevel = "")
        {
            StationDataContainer[] localData = Array.ConvertAll(Data ?? new object[0], s => new StationDataContainer
            {
                Foid = ((StationDataContainer)s).Foid,
                Name = ((StationDataContainer)s).Name,
                Position = ((StationDataContainer)s).Position,
                Longitude = ((StationDataContainer)s).Longitude,
                Latitude = ((StationDataContainer)s).Latitude,
                TidalHeights = Array.ConvertAll(((StationDataContainer)s).TidalHeights, th => new TidalHeight
                {
                    Height = th.Height,
                    Trend = th.Trend,
                    TimeStamp = th.TimeStamp
                }),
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

                    int i = 0;
                    var names = new List<string>();
                    var groups = new List<H5Group>();

                    int maxNumber = localData.Length;
                    do
                    {
                        Data = new object[] { localData[i] };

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
                        string level = $"{parentLevel}{groupName}/";
                        // parse template at level and insert data
                        Dictionary<string, H5Attribute> processedAttributes = ParseXMLTemplate(templateNode, localAttributesDictionary, level);
                        var groupGroup = new H5Group();
                        foreach (var attribute in processedAttributes)
                        {
                            groupGroup.Attributes.Add(attribute.Key, attribute.Value);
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

                                    if (String.IsNullOrEmpty(objectTypeName) == false)
                                    {
                                        var factory = new DataSetFactory();
                                        var dataSetInstance = factory.Create(objectTypeName);

                                        if (localData[i - 1].TimeSeries.Count > 0)
                                        {
                                            dataSetInstance.Data = localData[i - 1].TimeSeries.First().Value.ToArray();
                                        }
                                        else if (localData[i - 1].TidalHeights.Length > 0)
                                        {
                                            dataSetInstance.Data = localData[i - 1].TidalHeights;
                                        }
                                        (var name, var dataset) = dataSetInstance.Write<T>(dataSetNode, localAttributesDictionary, level);
                                        groupGroup.Add(name, dataset);
                                    }
                                }
                            }
                        }

                        groups.Add(groupGroup);
                    }
                    while (i < maxNumber && i < upperLimit);

                    Data = localData; // restore Data back to original form
                    return (names.ToArray(), groups.ToArray(), attributesDictionary);
                }
            }

            throw new GroupCreationException("Cannot create a generic HDF5 group from an invalid or empty definition!");
        }
    }
}
