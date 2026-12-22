using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Reflection;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.DataSets
{
    public class values2DDataSet : DataSetBase
    {
        /// <summary>
        ///     Retrieves time-series values
        /// </summary>
        /// <param name="x">x-index in Data</param>
        /// <param name="key">data element to retrieve</param>
        /// <returns>data value</returns>
        private static object GetData(object[,] data, short x, short y, string key)
        {
            if (data != null && data.Length > 0)
            {
                if (data[y, x] is StreamDataItem streamDataItem)
                {
                    switch (key.ToUpper())
                    {
                        case "SPEED":
                            return streamDataItem.Speed;

                        case "DIRECTION":
                            return streamDataItem.Direction;

                        case "TIMESTAMP":
                            return streamDataItem.TimeStamp;
                    }
                }
                else if (data[y, x] is WaterLevelDataItem waterLevelDataItem)
                {
                    switch (key.ToUpper())
                    {
                        case "HEIGHT":
                            return waterLevelDataItem.Height;

                        case "TREND":
                            return waterLevelDataItem.Trend;

                        case "UNCERTAINTY":
                            return waterLevelDataItem.Uncertainty;
                    }
                }
            }

            return "";
        }

        /// <summary>
        ///     Creates an HDF5 dataset and writes data to it
        /// </summary>
        /// <param name="parentGroupId"></param>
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

            if (Data == null || Data.Length != 1)
            {
                throw new ArgumentNullException(nameof(Data));
            }

            var localData = (DataItem[,]) Data[0];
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
                        var dataWriterType = CreateDataSetType(objectType) as Hdf5DatasetBase;
                        if (dataWriterType != null)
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

                                var dataInstanceType = CreateDataType(objectType);
                                FieldInfo[] fields = dataInstanceType.GetType().GetFields();
                                PropertyInfo? items2DProperty = dataWriterType.GetType().GetProperty("Items2D");

                                if (items2DProperty != null && items2DProperty.PropertyType != null)
                                {
                                    var items2d = (T[,]?) items2DProperty.GetValue(dataWriterType);
                                    if (items2d != null)
                                    {
                                        items2d = new T[localData.GetLength(0), localData.GetLength(1)];

                                        for (short y = 0; y < localData.GetLength(0); y++)
                                        {
                                            for (short x = 0; x < localData.GetLength(1); x++)
                                            {
                                                // enumerate fields of the data type
                                                foreach (FieldInfo field in fields)
                                                {
                                                    if (fieldPropertyMappings.ContainsKey(field.Name))
                                                    {
                                                        // and assign the data value
                                                        var dataValue = GetData(localData, x, y, fieldPropertyMappings[field.Name]);
                                                        field.SetValue(dataInstanceType, dataValue);
                                                    }
                                                }

                                                items2d[y, x] = (T) dataInstanceType;
                                            }
                                        }

                                        items2DProperty.SetValue(dataWriterType, items2d);
                                    }
                                }
                            }

                            var dataset = dataWriterType.Write(name.Replace("2D", ""), attributes);
                            return (dataset.First().Key, dataset.First().Value);
                        }
                    }
                }
            }

            throw new DatasetCreationException("Could not create a 2D values dataset!");
        }
    }
}
