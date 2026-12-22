using PureHDF;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public class WaterLevelGroupDCF2Group : GroupBase
    {
        public long H5_GroupId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public WaterLevelGroupDCF2Group()
        {
            Data = Array.Empty<StreamDataContainer>();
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
                                case "TIMEPOINT":
                                    if (Data.Length > 0)
                                    {
                                        var firstTimeStamp = ((WaterLevelDataContainer)Data[timeIndex]).Grid2DData[0, 0].TimeStamp;
                                        localAttributesDictionary.Add(key, firstTimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
                                    }
                                    else if (minOccurs.Equals("1"))
                                    {
                                        localAttributesDictionary.Add(key, fillValue);
                                    }
                                    break;

                                case "TRENDINTERVAL":
                                    if (Data.Length > 1)
                                    {
                                        var firstTimeStamp = ((WaterLevelDataContainer)Data[0]).Grid2DData[0, 0].TimeStamp;                                        
                                        var secondTimeStamp = ((WaterLevelDataContainer)Data[1]).Grid2DData[0, 0].TimeStamp;
                                        localAttributesDictionary.Add(key, (secondTimeStamp - firstTimeStamp).TotalMinutes.ToString());
                                    }
                                    break;

                                case "WATERLEVELTRENDTHRESHOLD":
                                    var waterlevelTrendTreshHoldEntries = attributesDictionary.Where(q => q.Key.ToUpper().Contains("WATERLEVELTRENDTHRESHOLD"));
                                    if (waterlevelTrendTreshHoldEntries.Count() > 0)
                                    {
                                        localAttributesDictionary.Add(key, waterlevelTrendTreshHoldEntries.First().Value.ToString());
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
            var localData = Array.ConvertAll(Data ?? Array.Empty<object>(), s => new WaterLevelDataContainer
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
                    string upperLimitValue = GetXMLTemplateAttributeValue(templateNode, "upper_limit");
                    if (!short.TryParse(upperLimitValue, out short upperLimit))
                    {
                        upperLimit = 1;
                    }

                    var names = new List<string>();
                    var groups = new List<H5Group>();
                    short i = 0;
                    int maxNumber = localData.Length;
                    do
                    {
                        // and now create auto generated variables
                        Dictionary<string, string> localAttributesDictionary = CreateAttributeValues(templateNode, attributesDictionary, i);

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

                        // make a valid level identifier
                        string level = $"{parentLevel}{groupName}/";
                        // parse template at level and insert data
                        Dictionary<string, H5Attribute> processedAttributes = ParseXMLTemplate(templateNode, localAttributesDictionary, level);
                        var waterLevelFeatureGroup = new H5Group();
                        foreach (var attribute in processedAttributes)
                        {
                            waterLevelFeatureGroup.Attributes.Add(attribute.Key, attribute.Value);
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

                                        dataSetInstance.Data = new object[] { localData[i - 1].Grid2DData };
                                        (var name, var dataset) = dataSetInstance.Write<WaterLevelInstance>(dataSetNode, localAttributesDictionary, level);
                                        waterLevelFeatureGroup.Add(name, dataset);
                                    }
                                }
                            }
                        }

                        groups.Add(waterLevelFeatureGroup);
                    }
                    while (i < maxNumber && i < upperLimit);

                    return (names.ToArray(), groups.ToArray(), attributesDictionary);
                }
            }

            throw new GroupCreationException("Cannot create a WaterLevel Featureinstance HDF5 group from an invalid or empty definition!");
        }
    }
}
