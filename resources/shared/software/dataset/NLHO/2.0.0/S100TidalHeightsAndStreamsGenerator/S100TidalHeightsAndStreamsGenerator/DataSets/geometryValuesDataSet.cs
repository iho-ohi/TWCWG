using S100TidalHeightsAndStreamsGenerator.Types;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Reflection;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.Exceptions;

namespace S100TidalHeightsAndStreamsGenerator.DataSets
{
    public class geometryValuesDataSet : DataSetBase
    {
        /// <summary>
        ///     Retrieves stations values
        /// </summary>
        /// <param name="index">index in Data</param>
        /// <param name="key">data element to retrieve</param>
        /// <returns>data value</returns>
        private object GetData(int index, string key)
        {
            if (Data != null)
            {
                if (Data[index] is StationDataContainer station)
                {
                    switch (key.ToUpper())
                    {
                        case "LONGITUDE":
                            return station.Longitude;

                        case "LATITUDE":
                            return station.Latitude;
                    }
                }
                else if (Data[index] is StreamDataItem streamDataItem)
                {
                    switch (key.ToUpper())
                    {
                        case "LONGITUDE":
                            return streamDataItem.Longitude;

                        case "LATITUDE":
                            return streamDataItem.Latitude;
                    }
                }
                else if (Data[index] is WaterLevelDataItem waterLevelDataItem)
                {
                    switch (key.ToUpper())
                    {
                        case "LONGITUDE":
                            return waterLevelDataItem.Longitude;

                        case "LATITUDE":
                            return waterLevelDataItem.Latitude;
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
                        // if type is statically given, try to resolve the type and fill with row nodes
                        var dataSetType = CreateDataSetType(objectType) as Hdf5DatasetBase;
                        if (dataSetType != null)
                        {
                            var rowNodes = templateNode.SelectNodes(@"Rows/Row");
                            if (rowNodes != null && rowNodes.Count > 0)
                            {
                                // retrieve statically assigned data from template
                                foreach (XmlNode rowNode in rowNodes)
                                {
                                    var itemNodes = rowNode.SelectNodes(@"Item");
                                    if (itemNodes != null && itemNodes.Count > 0)
                                    {
                                        dataSetType.Analyse(itemNodes);
                                        var staticallyAssignedDataset = dataSetType.Write(name, attributes);
                                        return (name, staticallyAssignedDataset.First().Value);
                                    }
                                }
                            }
                            else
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
                                            // for every station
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
            }

            throw new DatasetCreationException("Could not create a geometry dataset!");
        }
    }
}
