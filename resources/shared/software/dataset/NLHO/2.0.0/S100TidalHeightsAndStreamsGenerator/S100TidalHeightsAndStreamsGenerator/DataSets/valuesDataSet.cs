using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Reflection;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.DataSets
{
    public class valuesDataSet : DataSetBase
    {
        /// <summary>
        ///     Retrieves time-series values
        /// </summary>
        /// <param name="index">index in Data</param>
        /// <param name="key">data element to retrieve</param>
        /// <returns>data value</returns>
        private object GetData(int index, string key)
        {
            if (Data != null && Data.Length > 0)
            {
                if (Data[index] is TidalStream tidalStreamData)
                {
                    switch (key.ToUpper())
                    {
                        case "SPEED":
                            return tidalStreamData.Speed;

                        case "DIRECTION":
                            return tidalStreamData.Direction;
                    }
                }
                else if (Data[index] is TidalHeight tidalHeightData)
                {
                    switch (key.ToUpper())
                    {
                        case "HEIGHT":
                            return tidalHeightData.Height;

                        case "TIMESTAMP":
                            return tidalHeightData.TimeStamp;

                        case "TREND":
                            return tidalHeightData.Trend;
                    }
                }
                else if (Data[index] is StreamDataItem streamDataItem)
                {
                    switch (key.ToUpper())
                    {
                        case "SPEED":
                            return streamDataItem.Speed;

                        case "DIRECTION":
                            return streamDataItem.Direction;

                        case "TIMESTAMP":
                            return streamDataItem.TimeStamp.ToString("yyyy-MM-ddTHH:mm:ssZ");
                    }
                }
                else if (Data[index] is WaterLevelDataItem waterLevelDataItem)
                {
                    switch (key.ToUpper())
                    {
                        case "HEIGHT":
                            return waterLevelDataItem.Height;

                        case "TREND":
                            return waterLevelDataItem.Trend;
                    }
                }
            }

            return "";
        }

        /// <summary>
        ///     Creates an HDF5 dataset and writes data to it
        /// </summary>
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="parentLevel"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public override (string name, object dataset) Write<T>(XmlNode templateNode, Dictionary<string, string> attributesDictionary, string parentLevel = "")
        {
            if (templateNode is null)
            {
                throw new ArgumentNullException(nameof(templateNode));
            }

            if (attributesDictionary is null)
            {
                throw new ArgumentNullException(nameof(attributesDictionary));
            }

            if (Data == null)
            {
                throw new ArgumentNullException(nameof(Data));
            }

            string level = GetLevel(templateNode) + "/";

            Dictionary<string, List<string>> attributes = new Dictionary<string, List<string>>();
            if (templateNode.Attributes != null && templateNode.Attributes.Count > 0)
            {
                string attributesValue = GetXMLTemplateAttributeValue(templateNode, "attributes");
                if (attributesValue.ToUpper().Equals("YES"))
                {
                    XmlNodeList? attributeNodes = templateNode.SelectNodes("Attributes/Attribute");
                    if (attributeNodes != null && attributeNodes.Count > 0)
                    {
                        (attributes, _) = CreateH5Attributes(attributeNodes, attributesDictionary, level);
                    }
                }

                string name = GetXMLTemplateAttributeValue(templateNode, "name");
                string value = GetXMLTemplateAttributeValue(templateNode, "value");

                if (!String.IsNullOrEmpty(value))
                {
                    // value is embedded in the template. Use this for the dataset
                    return (name, new[] { value });
                }
                else
                {
                    // retrieve dataset type and create dataset
                    string objectType = templateNode.Attributes["type"]?.Value ?? string.Empty;
                    if (!String.IsNullOrEmpty(objectType))
                    {
                        var dataSetType = CreateDataSetType(objectType) as Hdf5DatasetBase;
                        if (dataSetType != null)
                        {
                            // retrieve data from data_field with method GetData()
                            var columnNodes = templateNode.SelectNodes(@"Columns/Column");
                            if (columnNodes != null && columnNodes.Count > 0)
                            {
                                // create a lookup table for property names 
                                var fieldPropertyMappings = new Dictionary<string, string>();
                                foreach (XmlNode columnNode in columnNodes)
                                {
                                    string property_name = GetXMLTemplateAttributeValue(columnNode, "name");
                                    string property_data_field = GetXMLTemplateAttributeValue(columnNode, "data_field");

                                    fieldPropertyMappings.Add(property_name, property_data_field);
                                }

                                var dataType = CreateDataType(objectType);
                                FieldInfo[] fields = dataType.GetType().GetFields();
                                PropertyInfo? itemsProperty = dataSetType.GetType().GetProperty("Items");

                                if (itemsProperty != null && itemsProperty.PropertyType != null)
                                {
                                    var items = itemsProperty.GetValue(dataSetType);

                                    var addMethod = itemsProperty.PropertyType.GetMethod("Add");
                                    if (addMethod != null)
                                    {
                                        // for every time-series
                                        for (int i = 0; i < Data.Length; i++)
                                        {
                                            // enumerate fields of the data type
                                            foreach (FieldInfo field in fields)
                                            {
                                                if (fieldPropertyMappings.ContainsKey(field.Name))
                                                {
                                                    // and assign the data value
                                                    var dataValue = GetData(i, fieldPropertyMappings[field.Name]);
                                                    field.SetValue(dataType, dataValue);
                                                }
                                            }

                                            addMethod.Invoke(items, new[] { dataType });
                                        }
                                    }
                                }
                            }

                            var dataset = dataSetType.Write(name, attributes);
                            return (dataset.First().Key, dataset.First().Value);
                        }
                    }
                }
            }

            throw new DatasetCreationException("Could not create a values dataset!");
        }
    }
}