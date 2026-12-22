using PureHDF;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.MetaData;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    /// <summary>
    ///     SurfaceCurrent is a feature. Every feature is a specified H5_GroupWriter that is able to write
    ///     encapsulated data to the Hdf5 output format an H5_GroupWriter is able to generate.
    /// </summary>
    public class SurfaceCurrentDCF3Group : GroupBase
    {
        public long H5_GroupId { get; set; }
        public bool _instance;

        /// <summary>
        /// 
        /// </summary>
        public SurfaceCurrentDCF3Group()
        {
            Data = new StreamDataContainer[0];
            _instance = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public SurfaceCurrentDCF3Group(bool instance)
        {
            Data = new StreamDataContainer[0];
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
                        if (!localAttributesDictionary.ContainsKey(key) ||
                            name.ToUpper().Equals("DATETIMEOFFIRSTRECORD") ||
                            name.ToUpper().Equals("DATETIMEOFLASTRECORD"))
                        {
                            if (_instance)
                            {
                                switch (name.ToUpper())
                                {
                                    case "DATETIMEOFFIRSTRECORD":
                                        var minTimeStamp = DateTime.MaxValue;
                                        if (Data?.Length > 0)
                                        {
                                            foreach (StreamDataContainer item in Data)
                                            {
                                                DateTime? min = item.LinearData?.MinBy(h => h.TimeStamp)?.TimeStamp;
                                                if (min != null && min < minTimeStamp)
                                                {
                                                    minTimeStamp = (DateTime)min;
                                                }
                                            }
                                        }

                                        if (minTimeStamp != DateTime.MaxValue)
                                        {
                                            _ = localAttributesDictionary.Remove(key);
                                            localAttributesDictionary.Add(key, minTimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            _ = localAttributesDictionary.Remove(key);
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    case "DATETIMEOFLASTRECORD":
                                        var maxTimeStamp = DateTime.MinValue;
                                        if (Data?.Length > 0)
                                        {
                                            foreach (StreamDataContainer item in Data)
                                            {
                                                DateTime? max = item.LinearData?.MaxBy(h => h.TimeStamp)?.TimeStamp;
                                                if (max != null && max > maxTimeStamp)
                                                {
                                                    maxTimeStamp = (DateTime)max;
                                                }
                                            }
                                        }

                                        if (maxTimeStamp != DateTime.MinValue)
                                        {
                                            _ = localAttributesDictionary.Remove(key);
                                            localAttributesDictionary.Add(key, maxTimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            _ = localAttributesDictionary.Remove(key);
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

                                    case "NUMBEROFNODES":
                                        var numberOfNodes = -1;
                                        if (((StreamDataContainer)Data.First()).LinearData.Count > 0)
                                        {
                                            numberOfNodes = ((StreamDataContainer)Data.First()).LinearData.Count;
                                        }

                                        if (numberOfNodes != -1)
                                        {
                                            localAttributesDictionary.Add(key, numberOfNodes.ToString(new CultureInfo("en-US")));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    case "NUMBEROFTIMES":
                                        localAttributesDictionary.Add(key, Data?.Length.ToString() ?? "0");
                                        break;

                                    case "NUMGRP":
                                        localAttributesDictionary.Add(key, Data?.Length.ToString() ?? "0");
                                        break;

                                    case "SOUTHBOUNDLATITUDE":
                                        var southBoundLatitude = localAttributesDictionary["/southBoundLatitude"];
                                        localAttributesDictionary.Add(key, southBoundLatitude);
                                        break;

                                    case "TIMERECORDINTERVAL":
                                        if (Data?.Length > 0 && ((StreamDataContainer)Data[0]).LinearData.Count > 0)
                                        {
                                            var firstTimeStamp = ((StreamDataContainer)Data[0]).LinearData.First().TimeStamp;
                                            var lastTimeStamp = ((StreamDataContainer)Data[0]).LinearData.Last().TimeStamp;
                                            var avgTime = ((lastTimeStamp - firstTimeStamp) / ((StreamDataContainer)Data.First()).LinearData.Count).TotalSeconds;
                                            localAttributesDictionary.Add(key, Math.Round(avgTime).ToString());
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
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
                                        double maxSpeed = -1.0;
                                        if (Data?.Length > 0)
                                        {
                                            foreach (StreamDataContainer item in Data)
                                            {
                                                float? max = item.LinearData?.MaxBy(s => s.Speed)?.Speed;
                                                if (max != null &&  max > maxSpeed)
                                                {
                                                    maxSpeed = (float) max;
                                                }
                                            }
                                        }

                                        if (maxSpeed != -1.0)
                                        {
                                            localAttributesDictionary.Add(key, maxSpeed.ToString(new CultureInfo("en-US")));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    case "MINDATASETCURRENTSPEED":
                                        double minSpeed = 999.0;
                                        if (Data?.Length > 0)
                                        {
                                            foreach (StreamDataContainer item in Data)
                                            {
                                                float? min = item.LinearData?.MinBy(s => s.Speed)?.Speed;
                                                if (min != null && min < minSpeed && min > 0.0)
                                                {
                                                    minSpeed = (float) min;
                                                }
                                            }
                                        }

                                        if (minSpeed != 999.0)
                                        {
                                            localAttributesDictionary.Add(key, minSpeed.ToString(new CultureInfo("en-US")));
                                        }
                                        else if (minOccurs.Equals("1"))
                                        {
                                            localAttributesDictionary.Add(key, fillValue);
                                        }
                                        break;

                                    case "NUMINSTANCES":
                                        localAttributesDictionary.Add(key, Data?.Length > 0 ? "1" : "0");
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
        /// <param name="parentGroupId"></param>
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        public override (string[] name, H5Group[] group, Dictionary<string, string> localAttributes) Write<T>(XmlNode templateNode, Dictionary<string, string> attributesDictionary, string parentLevel = "")
        {
            var localData = Array.ConvertAll(Data ?? new object[0], s => new StreamDataContainer
            {
                Id = ((StreamDataContainer)s).Id,
                Grid2DData = ((StreamDataContainer)s).Grid2DData,
                Grid2DataTempFilePath = ((StreamDataContainer)s).Grid2DataTempFilePath,
                LinearData = ((StreamDataContainer)s).LinearData,
                LinearDataTempFilePath = ((StreamDataContainer)s).LinearDataTempFilePath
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

                    // and now create auto generated variables
                    var localAttributesDictionary = CreateAttributeValues(templateNode, attributesDictionary);

                    short i = 0;
                    string groupName = "";
                    if (upperLimitValue.Length == 2)
                    {
                        groupName = $"{baseGroupName}_{(++i).ToString("00")}";
                    }
                    else if (upperLimitValue.Length == 3)
                    {
                        groupName = $"{baseGroupName}_{(++i).ToString("000")}";
                    }

                    // make a valid level identifier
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
                                    var groupFactory = new GroupFactory("DCF3");
                                    var groupInstance = groupFactory.Create(objectTypeName);
                                    groupInstance.Data = localData;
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
                        // analyze template, retrieve structure and parse Data into template format
                        foreach (XmlNode dataSetNode in dataSetNodes)
                        {
                            if (dataSetNode != null)
                            {
                                string objectTypeName = dataSetNode.Attributes?["name"]?.Value.ToString() ?? string.Empty;
                                if (!String.IsNullOrEmpty(objectTypeName))
                                {
                                    var dataSetFactory = new DataSetFactory();
                                    var dataSetInstance = dataSetFactory.Create(objectTypeName);
                                    dataSetInstance.Data = localData;
                                    (var name, var dataset) = dataSetInstance.Write<SurfaceCurrentInstance>(dataSetNode, localAttributesDictionary, level);
                                    surfaceCurrentFeatureGroup.Add(name, dataset);
                                }
                            }
                        }
                    }

                    return (new string[] { groupName.Replace("_", ".") }, new H5Group[] { surfaceCurrentFeatureGroup }, localAttributesDictionary);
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
                            var surfaceCurrentGroup = new SurfaceCurrentDCF3Group(true)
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
