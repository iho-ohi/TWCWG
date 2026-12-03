using PureHDF;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public class WaterLevelGroupDCF3Group : GroupBase
    {
        public long H5_GroupId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public WaterLevelGroupDCF3Group()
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
                                        var firstTimeStamp = ((WaterLevelDataContainer)Data[timeIndex]).LinearData.First().TimeStamp;
                                        if (localAttributesDictionary.ContainsKey(key) == false)
                                        {
                                            localAttributesDictionary.Add(key, firstTimeStamp.ToString("yyyy-MM-dd HH:mm:ss"));
                                        }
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
            throw new NotImplementedException();

            //var localData = Array.ConvertAll(Data ?? new object[0], s => new WaterLevelDataContainer
            //{
            //    Id = ((WaterLevelDataContainer)s).Id,
            //    Grid2DData = ((WaterLevelDataContainer)s).Grid2DData,
            //    LinearData = ((WaterLevelDataContainer)s).LinearData
            //});

            //string baseGroupName = "";
            //if (templateNode.Attributes != null && templateNode.Attributes.Count > 0)
            //{
            //    baseGroupName = GetXMLTemplateAttributeValue(templateNode, "name");

            //    string multiple = GetXMLTemplateAttributeValue(templateNode, "multiple");
            //    if (multiple.ToUpper().Equals("TRUE"))
            //    {
            //        string upperLimitValue = GetXMLTemplateAttributeValue(templateNode, "upper_limit");
            //        if (short.TryParse(upperLimitValue, out short upperLimit) == false)
            //        {
            //            upperLimit = 1;
            //        }

            //        short i = 0;
            //        int maxNumber = localData.Length;
            //        do
            //        {
            //            // and now create auto generated variables
            //            var localAttributesDictionary = CreateAttributeValues(templateNode, attributesDictionary, i);

            //            string groupName = "";
            //            if (upperLimitValue.Length == 2)
            //            {
            //                groupName = $"{baseGroupName}_{(++i).ToString("00")}";
            //            }
            //            else if (upperLimitValue.Length == 3)
            //            {
            //                groupName = $"{baseGroupName}_{(++i).ToString("000")}";
            //            }
            //            H5_GroupId = HDF5CSharp.Hdf5.CreateOrOpenGroup(parentGroupId, groupName);

            //            // make a valid level identifier
            //            string level = $"{parentLevel}{groupName}/";
            //            // parse template at level and insert data
            //            ParseXMLTemplate(H5_GroupId, templateNode, localAttributesDictionary, level);

            //            var dataSetNodes = templateNode.SelectNodes("DataSet");
            //            if (dataSetNodes != null && dataSetNodes.Count > 0)
            //            {
            //                // analyse template, retrieve structure and parse Data into template format
            //                foreach (XmlNode dataSetNode in dataSetNodes)
            //                {
            //                    if (dataSetNode != null)
            //                    {
            //                        string objectTypeName = dataSetNode.Attributes?["name"]?.Value.ToString() ?? string.Empty;

            //                        if (String.IsNullOrEmpty(objectTypeName) == false)
            //                        {
            //                            var factory = new DataSetFactory();
            //                            var dataSetInstance = factory.Create(objectTypeName);

            //                            dataSetInstance.Data = localData[i - 1].LinearData.ToArray();
            //                            dataSetInstance.Write<T>(H5_GroupId, dataSetNode, localAttributesDictionary, level);
            //                        }
            //                    }
            //                }
            //            }

            //            HDF5CSharp.Hdf5.CloseGroup(H5_GroupId);
            //        }
            //        while (i < maxNumber && i < upperLimit);
            //    }
            //}

            //return attributesDictionary;
        }
    }
}
