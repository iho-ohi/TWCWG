using PureHDF;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public class GroupDCF4Group : GroupBase
    {
        public long H5_GroupId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GroupDCF4Group()
        {
            Data = new StreamDataContainer[0];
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

                        // dirty interpreter of conditions. This whole part needs to be replaced with a decent condition interpreter at a future date!
                        if (minOccurs.Equals("1") &&
                            attributeNode.ChildNodes != null &&
                            attributeNode.ChildNodes.Count > 0 &&
                            attributeNode.ChildNodes[0].Name.Equals("Conditions"))
                        {
                            var conditionNodes = attributeNode.SelectNodes("Conditions/Condition");
                            if (conditionNodes != null && conditionNodes.Count > 0) 
                            {
                                foreach (XmlNode conditionNode in conditionNodes)                                 
                                { 
                                    if (conditionNode.Attributes?.Count > 0)
                                    {
                                        foreach (XmlAttribute conditionAttribute in conditionNode.Attributes)
                                        {
                                            if (conditionAttribute.Name.Equals("field") && conditionAttribute.Value.Equals("minOccurs"))
                                            {
                                                var refersTo = conditionNode.Attributes["refersTo"]?.InnerText.ToString() ?? string.Empty;
                                                if (level.Contains("SurfaceCurrent_x"))
                                                {
                                                    refersTo = refersTo.Replace("/SurfaceCurrent/SurfaceCurrent/", "/SurfaceCurrent/SurfaceCurrent_x/");
                                                }
                                                
                                                if (level.Contains("/Group_x/"))
                                                {
                                                    refersTo = refersTo.Replace("/Group/", "/Group_x/");
                                                }

                                                var value = conditionNode.Attributes["value"]?.InnerText.ToString() ?? string.Empty;
                                                var onFailValue = conditionNode.Attributes["onFailValue"]?.InnerText.ToString() ?? string.Empty;

                                                if (localAttributesDictionary.ContainsKey(refersTo))
                                                {
                                                    var compareValue = localAttributesDictionary[refersTo];
                                                    if (compareValue != value)
                                                    {
                                                        minOccurs = onFailValue;
                                                    }
                                                }
                                            }
                                        }
                                    }                                       
                                }
                            }
                        }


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
                                    DateTime firstTimeStamp = DateTime.MinValue;
                                    if (Data?.Length > 0)
                                    {
                                        firstTimeStamp = ((StreamDataItem)Data[0]).TimeStamp;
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

                                case "ENDDATETIME":
                                    DateTime lastTimeStamp = DateTime.MinValue;
                                    if (Data?.Length > 1)
                                    {
                                        lastTimeStamp = ((StreamDataItem)Data.Last()).TimeStamp;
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
                                    int times = Data?.Length ?? 0;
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
                                    firstTimeStamp = DateTime.MinValue;

                                    if (Data?.Length > 1)
                                    {
                                        firstTimeStamp = ((StreamDataItem)Data.First()).TimeStamp;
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
        /// <param name="parentGroupId"></param>
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="parentLevel"></param>
        public override (string[] name, H5Group[] group, Dictionary<string, string> localAttributes) Write<T>(XmlNode templateNode, Dictionary<string, string> attributesDictionary, string parentLevel = "")
        {
            var localData = Array.ConvertAll(Data ?? new object[0], s => new StreamDataItem
            {
                Direction = ((StreamDataItem)s).Direction,
                Speed = ((StreamDataItem)s).Speed,
                Latitude = ((StreamDataItem)s).Latitude,
                Longitude = ((StreamDataItem)s).Longitude,
                TimeStamp = ((StreamDataItem)s).TimeStamp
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

                                    dataSetInstance.Data = localData;
                                    (var name, var dataset) = dataSetInstance.Write<T>(dataSetNode, localAttributesDictionary, level);
                                    groupGroup.Add(name, dataset);
                                }
                            }
                        }
                    }

                    return (new string[] { groupName }, new H5Group[] { groupGroup }, localAttributesDictionary);
                }
            }

            throw new GroupCreationException("Cannot create a generic HDF5 group from an invalid or empty definition!");
        }
    }
}
