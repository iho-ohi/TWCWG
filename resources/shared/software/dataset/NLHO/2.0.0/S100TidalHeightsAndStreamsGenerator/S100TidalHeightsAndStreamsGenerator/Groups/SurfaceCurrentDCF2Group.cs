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
    public class SurfaceCurrentDCF2Group : GroupBase
    {
        public long H5_GroupId { get; set; }
        public bool _instance;

        /// <summary>
        /// 
        /// </summary>
        public SurfaceCurrentDCF2Group()
        {
            Data = new StreamDataContainer[0];
            _instance = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public SurfaceCurrentDCF2Group(bool instance)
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
                                        if (Data?.Length > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(0) > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(1) > 0)
                                        {
                                            longitude = ((StreamDataContainer)Data[0]).Grid2DData[0, 0].Longitude.ToString(new CultureInfo("en-US"));
                                        }

                                        localAttributesDictionary.Add(key, longitude);
                                        break;

                                    case "GRIDORIGINLATITUDE":
                                        string latitude = string.Empty;
                                        if (Data?.Length > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(0) > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(1) > 0)
                                        {
                                            latitude = ((StreamDataContainer)Data[0]).Grid2DData[0, 0].Latitude.ToString(new CultureInfo("en-US"));
                                        }

                                        localAttributesDictionary.Add(key, latitude);
                                        break;

                                    case "GRIDSPACINGLONGITUDINAL":
                                        string lonSpacing = string.Empty;
                                        if (Data?.Length > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(0) > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(1) > 0)
                                        {
                                            lonSpacing = ((StreamDataContainer)Data[0]).Grid2DData[0, 0].LonSpacing.ToString(new CultureInfo("en-US"));

                                            var pointGSLon1 = new Point(new Coordinate(((StreamDataContainer)Data[0]).Grid2DData[0, 0].Longitude, ((StreamDataContainer)Data[0]).Grid2DData[0, 0].Latitude)) { SRID = 4326 }; // WGS84 datum
                                            var pointGSLon2 = new Point(new Coordinate(((StreamDataContainer)Data[0]).Grid2DData[0, 1].Longitude, ((StreamDataContainer)Data[0]).Grid2DData[0, 1].Latitude)) { SRID = 4326 }; // WGS84 datum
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
                                        if (Data?.Length > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(0) > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(1) > 0)
                                        {
                                            latSpacing = ((StreamDataContainer)Data[0]).Grid2DData[0, 0].LatSpacing.ToString(new CultureInfo("en-US"));

                                            var pointGSLat1 = new Point(new Coordinate(((StreamDataContainer)Data[0]).Grid2DData[0, 0].Longitude, ((StreamDataContainer)Data[0]).Grid2DData[0, 0].Latitude)) { SRID = 4326 }; // WGS84 datum
                                            var pointGSLat2 = new Point(new Coordinate(((StreamDataContainer)Data[0]).Grid2DData[1, 0].Longitude, ((StreamDataContainer)Data[0]).Grid2DData[1, 0].Latitude)) { SRID = 4326 }; // WGS84 datum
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
                                        if (Data?.Length > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(0) > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(1) > 0)
                                        {
                                            numPointsLon = ((StreamDataContainer)Data[0]).Grid2DData.GetLength(1).ToString();
                                        }

                                        localAttributesDictionary.Add(key, numPointsLon);
                                        break;

                                    case "NUMPOINTSLATITUDINAL":
                                        string numPointsLat = string.Empty;
                                        if (Data?.Length > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(0) > 0 && ((StreamDataContainer)Data[0]).Grid2DData.GetLength(1) > 0)
                                        {
                                            numPointsLat = ((StreamDataContainer)Data[0]).Grid2DData.GetLength(0).ToString();
                                        }

                                        localAttributesDictionary.Add(key, numPointsLat);
                                        break;

                                    case "TIMERECORDINTERVAL":
                                        long diff = -1;
                                        if (Data?.Length > 2)
                                        {
                                            diff = ((StreamDataContainer)Data[1]).Id - ((StreamDataContainer)Data[0]).Id;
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
                                    case "MAXDATASETCURRENTSPEED":
                                        double maxSpeed = -1.0;
                                        if (Data?.Length > 0)
                                        {
                                            foreach (StreamDataContainer item in Data)
                                            {
                                                for (int y = 0; y < item.Grid2DData.GetLength(0); y++)
                                                {
                                                    for (int x = 0; x < item.Grid2DData.GetLength(1); x++)
                                                    {
                                                        if (item.Grid2DData[y, x].Speed != -9999.0 && item.Grid2DData[y, x].Speed > maxSpeed)
                                                        {
                                                            maxSpeed = item.Grid2DData[y, x].Speed;
                                                        }
                                                    }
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
                                                for (int y = 0; y < item.Grid2DData.GetLength(0); y++)
                                                {
                                                    for (int x = 0; x < item.Grid2DData.GetLength(1); x++)
                                                    {
                                                        if (item.Grid2DData[y, x].Speed != -9999.0 && item.Grid2DData[y, x].Speed < minSpeed && item.Grid2DData[y, x].Speed > 0.0)
                                                        {
                                                            minSpeed = item.Grid2DData[y, x].Speed;
                                                        }
                                                    }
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
                    Dictionary<string, string> localAttributesDictionary = CreateAttributeValues(templateNode, attributesDictionary);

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
                                    var groupFactory = new GroupFactory("DCF2");
                                    var groupInstance = groupFactory.Create("SurfaceCurrent" + objectTypeName);
                                    groupInstance.Data = localData;
                                    (string[]? name, H5Group[]? featureInstanceGroup, localAttributesDictionary) = 
                                        groupInstance.Write<SurfaceCurrentInstance>(groupNode, localAttributesDictionary, level);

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
                            var surfaceCurrentGroup = new SurfaceCurrentDCF2Group(true)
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
