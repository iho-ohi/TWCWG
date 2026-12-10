using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.Types;
using NetTopologySuite.Geometries;
using NetTopologySuite.Operation.Distance;
using System.Globalization;
using System.Xml;
using PureHDF;
using S100TidalHeightsAndStreamsGenerator.Exceptions;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    /// <summary>
    ///     SurfaceCurrent is a feature. Every feature is a specified H5_GroupWriter that is able to write
    ///     encapsulated data to the Hdf5 output format an H5_GroupWriter is able to generate.
    /// </summary>
    public class WaterLevelDCF2Group : GroupBase
    {
        public long H5_GroupId { get; set; }
        public bool _instance;

        /// <summary>
        /// 
        /// </summary>
        public WaterLevelDCF2Group()
        {
            Data = new WaterLevelDataContainer[0];
            _instance = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public WaterLevelDCF2Group(bool instance)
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
                                            foreach (WaterLevelDataContainer item in Data)
                                            {
                                                for (int y = 0; y < item.Grid2DData.GetLength(0); y++)
                                                {
                                                    for (int x = 0; x < item.Grid2DData.GetLength(1); x++)
                                                    {
                                                        if (item.Grid2DData[y, x].TimeStamp < minTimeStamp)
                                                        {
                                                            minTimeStamp = item.Grid2DData[y, x].TimeStamp;
                                                        }
                                                    }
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
                                            foreach (WaterLevelDataContainer item in Data)
                                            {
                                                for (int y = 0; y < item.Grid2DData.GetLength(0); y++)
                                                {
                                                    for (int x = 0; x < item.Grid2DData.GetLength(1); x++)
                                                    {
                                                        if (item.Grid2DData[y, x].TimeStamp > maxTimeStamp)
                                                        {
                                                            maxTimeStamp = item.Grid2DData[y, x].TimeStamp;
                                                        }
                                                    }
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

                                    case "WESTBOUNDLONGITUDE":
                                        var westBoundLongitude = localAttributesDictionary["/westBoundLongitude"];
                                        localAttributesDictionary.Add(key, westBoundLongitude);
                                        break;

                                    case "GRIDORIGINLONGITUDE":
                                        string longitude = string.Empty;
                                        if (Data?.Length > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(0) > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(1) > 0)
                                        {
                                            longitude = ((WaterLevelDataContainer)Data.First()).Grid2DData[0, 0].Longitude.ToString(new CultureInfo("en-US"));
                                        }

                                        localAttributesDictionary.Add(key, longitude);
                                        break;

                                    case "GRIDORIGINLATITUDE":
                                        string latitude = string.Empty;
                                        if (Data?.Length > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(0) > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(1) > 0)
                                        {
                                            latitude = ((WaterLevelDataContainer)Data.First()).Grid2DData[0, 0].Latitude.ToString(new CultureInfo("en-US"));
                                        }

                                        localAttributesDictionary.Add(key, latitude);
                                        break;

                                    case "GRIDSPACINGLONGITUDINAL":
                                        string lonSpacing = string.Empty;
                                        if (Data?.Length > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(0) > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(1) > 0)
                                        {
                                            lonSpacing = ((WaterLevelDataContainer)Data.First()).Grid2DData[0, 0].LonSpacing.ToString(new CultureInfo("en-US"));

                                            var pointGSLon1 = new Point(new Coordinate(((WaterLevelDataContainer)Data.First()).Grid2DData[0, 0].Longitude, ((WaterLevelDataContainer)Data.First()).Grid2DData[0, 0].Latitude)) { SRID = 4326 }; // WGS84 datum
                                            var pointGSLon2 = new Point(new Coordinate(((WaterLevelDataContainer)Data.First()).Grid2DData[0, 1].Longitude, ((WaterLevelDataContainer)Data.First()).Grid2DData[0, 1].Latitude)) { SRID = 4326 }; // WGS84 datum
                                            var distOpGSLon = new DistanceOp(pointGSLon1, pointGSLon2);
                                            if (distOpGSLon != null)
                                            {
                                                var distanceInMeters = pointGSLon1.ProjectTo(3857).Distance(pointGSLon2.ProjectTo(3857)); // project to WGS84/MERCATOR to calculate distance

                                                if (localAttributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/ApproximateGridResolution[0]"))
                                                {
                                                    localAttributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/ApproximateGridResolution[0]");

                                                }
                                                localAttributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/ApproximateGridResolution[0]", Math.Round(distanceInMeters, 2).ToString(new CultureInfo("en-US")));
                                            }
                                        }

                                        localAttributesDictionary.Add(key, lonSpacing);
                                        break;

                                    case "GRIDSPACINGLATITUDINAL":
                                        string latSpacing = string.Empty;
                                        if (Data?.Length > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(0) > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(1) > 0)
                                        {
                                            latSpacing = ((WaterLevelDataContainer)Data.First()).Grid2DData[0, 0].LatSpacing.ToString(new CultureInfo("en-US"));

                                            var pointGSLat1 = new Point(new Coordinate(((WaterLevelDataContainer)Data.First()).Grid2DData[0, 0].Longitude, ((WaterLevelDataContainer)Data.First()).Grid2DData[0, 0].Latitude)) { SRID = 4326 };
                                            var pointGSLat2 = new Point(new Coordinate(((WaterLevelDataContainer)Data.First()).Grid2DData[1, 0].Longitude, ((WaterLevelDataContainer)Data.First()).Grid2DData[1, 0].Latitude)) { SRID = 4326 };
                                            var distOpGSLat = new DistanceOp(pointGSLat1, pointGSLat2);
                                            if (distOpGSLat != null)
                                            {
                                                var distanceInMeters = pointGSLat1.ProjectTo(3857).Distance(pointGSLat2.ProjectTo(3857)); // project to WGS84/MERCATOR to calculate distance

                                                if (localAttributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/ApproximateGridResolution[1]"))
                                                {
                                                    localAttributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/ApproximateGridResolution[1]");

                                                }
                                                localAttributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/ApproximateGridResolution[1]", Math.Round(distanceInMeters, 2).ToString(new CultureInfo("en-US")));
                                            }
                                        }

                                        localAttributesDictionary.Add(key, latSpacing);
                                        break;

                                    case "NUMPOINTSLONGITUDINAL":
                                        string numPointsLon = string.Empty;
                                        if (Data?.Length > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(0) > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(1) > 0)
                                        {
                                            numPointsLon = ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(1).ToString();
                                        }

                                        localAttributesDictionary.Add(key, numPointsLon);
                                        break;

                                    case "NUMPOINTSLATITUDINAL":
                                        string numPointsLat = string.Empty;
                                        if (Data?.Length > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(0) > 0 && ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(1) > 0)
                                        {
                                            numPointsLat = ((WaterLevelDataContainer)Data.First()).Grid2DData.GetLength(0).ToString();
                                        }

                                        localAttributesDictionary.Add(key, numPointsLat);
                                        break;

                                    case "TIMERECORDINTERVAL":
                                        long diff = -1;

                                        if (Data?.Length > 2)
                                        {
                                            diff = ((WaterLevelDataContainer)Data[1]).Id - ((WaterLevelDataContainer)Data[0]).Id;
                                        }

                                        var timespan = new TimeSpan(diff);
                                        if (diff != -1)
                                        {
                                            localAttributesDictionary.Add(key, timespan.TotalSeconds.ToString());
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
                            else
                            {
                                switch (name.ToUpper())
                                {
                                    case "MAXDATASETHEIGHT":
                                        double maxHeight = -1.0;
                                        if (Data.Length > 0)
                                        {
                                            foreach (WaterLevelDataContainer item in Data)
                                            {
                                                for (int y = 0; y < item.Grid2DData.GetLength(0); y++)
                                                {
                                                    for (int x = 0; x < item.Grid2DData.GetLength(1); x++)
                                                    {
                                                        if (item.Grid2DData[y, x].Height != -9999.0 && item.Grid2DData[y, x].Height > maxHeight)
                                                        {
                                                            maxHeight = item.Grid2DData[y, x].Height;
                                                        }
                                                    }
                                                }
                                            }
                                        }

                                        if (maxHeight != -1)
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
                                            foreach (WaterLevelDataContainer item in Data)
                                            {
                                                for (int y = 0; y < item.Grid2DData.GetLength(0); y++)
                                                {
                                                    for (int x = 0; x < item.Grid2DData.GetLength(1); x++)
                                                    {
                                                        if (item.Grid2DData[y, x].Height != -9999.0 && item.Grid2DData[y, x].Height < minHeight)
                                                        {
                                                            minHeight = item.Grid2DData[y, x].Height;
                                                        }
                                                    }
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
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        public override (string[] name, H5Group[] group, Dictionary<string, string> localAttributes) Write<T>(XmlNode templateNode, Dictionary<string, string> attributesDictionary, string parentLevel = "")
        {
            var localData = Array.ConvertAll(Data ?? new object[0], s => new WaterLevelDataContainer
            {
                Id = ((WaterLevelDataContainer)s).Id,
                Grid2DData = ((WaterLevelDataContainer)s).Grid2DData,
                Grid2DataTempFilePath = ((WaterLevelDataContainer)s).Grid2DataTempFilePath,
                LinearData = ((WaterLevelDataContainer)s).LinearData,
                LinearDataTempFilePath = ((WaterLevelDataContainer)s).LinearDataTempFilePath
            });

            string baseGroupName = "";
            if (templateNode.Attributes != null && templateNode.Attributes.Count > 0)
            {
                baseGroupName = GetXMLTemplateAttributeValue(templateNode, "name");

                string multiple = GetXMLTemplateAttributeValue(templateNode, "multiple");
                if (multiple.ToUpper().Equals("TRUE"))
                {
                    /*
                     * Even though this implementation here below is reduntant I've chosen to leave it as it is. For future implementation if 
                     * the toolkit needs to have multiple WaterLevel features. Currently it only creates 1 feature but the S104 standard has 
                     * the option for multiple features (with multiple feature instances!)
                     */

                    string upperLimitValue = GetXMLTemplateAttributeValue(templateNode, "upper_limit");
                    if (!short.TryParse(upperLimitValue, out short upperLimit))
                    {
                        upperLimit = 1; // for future expansion. UpperLimit defines the max nr of Waterlevel features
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
                    var waterLevelFeatureGroup = new H5Group();
                    foreach (var attribute in processedAttributes)
                    {
                        waterLevelFeatureGroup.Attributes.Add(attribute.Key, attribute.Value);
                    }

                    var groupNodes = templateNode.SelectNodes("Group"); // select Waterlevel feature instance XML info
                    if (groupNodes != null && groupNodes.Count > 0)
                    {
                        foreach (XmlNode groupNode in groupNodes)
                        {
                            if (groupNode != null)
                            {
                                string objectTypeName = groupNode.Attributes?["name"]?.Value.ToString() ?? string.Empty;

                                if (!String.IsNullOrEmpty(objectTypeName)) // now process feature instances
                                {
                                    var groupFactory = new GroupFactory("DCF2");
                                    var featureInstance = groupFactory.Create("WaterLevel" + objectTypeName);
                                    featureInstance.Data = localData;
                                    (string[]? name, H5Group[]? featureInstanceGroup, localAttributesDictionary) = 
                                        featureInstance.Write<WaterLevelInstance>(groupNode, localAttributesDictionary, level);

                                    for (int j = 0; j < name.Length; j++)
                                    {
                                        waterLevelFeatureGroup.Add(name[j], featureInstanceGroup[j]);
                                    }
                                }
                            }
                        }
                    }

                    var dataSetNodes = templateNode.SelectNodes("DataSet"); // process any dataset that exists at the Waterlevel feature level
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
                                    (var name, var dataset) = dataSetInstance.Write<WaterLevelInstance>(dataSetNode, localAttributesDictionary, level);
                                    waterLevelFeatureGroup.Add(name, dataset);
                                }
                            }
                        }
                    }

                    return (new string[] { groupName.Replace("_", ".") }, new H5Group[] { waterLevelFeatureGroup }, localAttributesDictionary);
                }
                else
                {
                    string level = GetLevel(templateNode) + "/";

                    Dictionary<string, H5Attribute> processedAttributes = ParseXMLTemplate(templateNode, attributesDictionary, level);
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
                            var waterLevelGroup = new WaterLevelDCF2Group(true)
                            {
                                Data = localData
                            };
                            
                            (string[]? name, H5Group[]? featureInstanceGroup, attributesDictionary) = waterLevelGroup.Write<WaterLevelInstance>(groupNode, attributesDictionary);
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
