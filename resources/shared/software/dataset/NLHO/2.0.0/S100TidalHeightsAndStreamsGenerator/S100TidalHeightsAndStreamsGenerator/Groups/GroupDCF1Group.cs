using PureHDF;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public class GroupDCF1Group : GroupBase
    {
        public long H5_GroupId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GroupDCF1Group()
        {
            Data = new StationDataContainer[0];
        }

        /// <summary>
        ///     Creates attributes and assigns auto or static values to the attributes
        /// </summary>
        /// <param name="templateNode">node of the element in the S111 XML template</param>
        /// <param name="attributesDictionary">input attribute dictionary</param>
        /// <param name="timeIndex">optional, specify index which time index is being processed</param>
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
                                case "TIMEPOINT":
                                    DateTime lastTimeStamp = DateTime.MinValue;
                                    if (((StationDataContainer)Data[0]).TimeSeries.Count > 0)
                                    {
                                        lastTimeStamp = ((StationDataContainer)Data[0]).TimeSeries.First().Value[timeIndex].TimeStamp;
                                    }
                                    else if (((StationDataContainer)Data[0]).TidalHeights.Length > 0)
                                    {
                                        lastTimeStamp = ((StationDataContainer)Data[0]).TidalHeights[timeIndex].TimeStamp;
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

                    short timeIndex = 0;
                    var maxTimeIndex = 0;
                    if (localData[0].TimeSeries.Count > 0) // check at the first station if we're dealing with S111 or S104
                    {
                        maxTimeIndex = localData[0].TimeSeries.First().Value.Count;
                    }
                    else if (localData[0].TidalHeights.Length > 0)
                    {
                        maxTimeIndex = localData[0].TidalHeights.Length;
                    }

                    var names = new List<string>();
                    var groups = new List<H5Group>();

                    do
                    {
                        // and now create auto generated variables
                        var localAttributesDictionary = CreateAttributeValues(templateNode, attributesDictionary, timeIndex);

                        string groupName = "";
                        if (upperLimitValue.Length == 2)
                        {
                            groupName = $"{baseGroupName}_{(++timeIndex).ToString("00")}";
                        }
                        else if (upperLimitValue.Length == 3)
                        {
                            groupName = $"{baseGroupName}_{(++timeIndex).ToString("000")}";
                        }
                        names.Add(groupName);

                        // make a valid level identifier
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

                                    if (!String.IsNullOrEmpty(objectTypeName))
                                    {
                                        var factory = new DataSetFactory();
                                        var dataSetInstance = factory.Create(objectTypeName);

                                        if (localData[0].TimeSeries.Count > 0) // check at the first station if we're dealing with S111 or S104
                                        {
                                            var tidalStreams = new List<TidalStream>();
                                            foreach(StationDataContainer station in localData)
                                            {
                                                TidalStream dataPoint = station.TimeSeries.First().Value[timeIndex-1];
                                                if (dataPoint != null)
                                                {
                                                    tidalStreams.Add(dataPoint);
                                                }
                                            }

                                            dataSetInstance.Data = tidalStreams.ToArray();
                                        }
                                        else if (localData[0].TidalHeights.Length > 0)
                                        {
                                            var tidalHeights = new List<TidalHeight>();
                                            foreach(StationDataContainer station in localData)
                                            {
                                                TidalHeight dataPoint = station.TidalHeights[timeIndex-1];
                                                if (dataPoint != null)
                                                {
                                                    tidalHeights.Add(dataPoint);
                                                }
                                            }

                                            dataSetInstance.Data = tidalHeights.ToArray();
                                        }

                                        (var name, var dataset) = dataSetInstance.Write<T>(dataSetNode, localAttributesDictionary, level);
                                        groupGroup.Add(name, dataset);
                                    }
                                }
                            }
                        }

                        groups.Add(groupGroup);
                    }
                    while (timeIndex < maxTimeIndex && timeIndex < upperLimit);

                    Data = localData; // restore Data back to original form
                    return (names.ToArray(), groups.ToArray(), attributesDictionary);
                }
            }

            throw new GroupCreationException("Cannot create a generic HDF5 group from an invalid or empty definition!");
        }
    }
}
