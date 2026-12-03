using PureHDF;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Reflection;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Hdf5
{
    public class Hdf5WaterLevelInformationInstanceDataSet : Hdf5DatasetBase
    {
        public List<WaterLevelInformationInstance> Items { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Hdf5WaterLevelInformationInstanceDataSet()
        {
            Items = new List<WaterLevelInformationInstance>();
        }

        /// <summary>
        ///     Assigns the data in the template to the created dataset
        /// </summary>
        /// <param name="datasetInstance">an instance of the dataset</param>
        /// <param name="itemNodes">nodes of template items (Rows/Row/Item)</param>
        /// <returns>datasetinstance</returns>
        /// <exception cref="ArgumentNullException"></exception>
        protected static WaterLevelInformationInstance AssignTemplateDataToDataSet(XmlNodeList itemNodes)
        {
            if (itemNodes is null)
            {
                throw new ArgumentNullException(nameof(itemNodes));
            }

            object datasetInstance = new WaterLevelInformationInstance();
            foreach (XmlNode itemNode in itemNodes)
            {
                var name = itemNode.Attributes?["name"]?.Value ?? string.Empty;
                var value = itemNode.Attributes?["value"]?.Value ?? string.Empty;

                if (!string.IsNullOrEmpty(name))
                {
                    FieldInfo[] fields = datasetInstance.GetType().GetFields();
                    if (fields != null && fields.Any())
                    {
                        FieldInfo? fieldToUpdate = fields.ToList().Find(f => f.Name == name);
                        if (fieldToUpdate != null)
                        {
                            switch (fieldToUpdate.FieldType.Name.ToUpper())
                            {
                                case "BYTE":
                                case "UINT8":
                                    if (!byte.TryParse(value, out byte byteValue))
                                    {
                                        byteValue = 0;
                                    }
                                    fieldToUpdate.SetValue(datasetInstance, byteValue);
                                    break;

                                case "SHORT":
                                case "INT16":
                                    if (!short.TryParse(value, out short shortValue))
                                    {
                                        shortValue = 0;
                                    }
                                    fieldToUpdate.SetValue(datasetInstance, shortValue);
                                    break;

                                case "INT":
                                case "INT32":
                                    if (!int.TryParse(value, out int intValue))
                                    {
                                        intValue = 0;
                                    }
                                    fieldToUpdate.SetValue(datasetInstance, intValue);
                                    break;

                                case "LONG":
                                case "INT64":
                                    if (!long.TryParse(value, out long longValue))
                                    {
                                        longValue = 0;
                                    }
                                    fieldToUpdate.SetValue(datasetInstance, longValue);
                                    break;

                                case "DOUBLE":
                                    if (!double.TryParse(value, value.Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), out double doubleValue))
                                    {
                                        doubleValue = 0.0;
                                    }
                                    fieldToUpdate.SetValue(datasetInstance, doubleValue);
                                    break;

                                case "FLOAT":
                                    if (!float.TryParse(value, value.Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), out float floatValue))
                                    {
                                        floatValue = 0.0f;
                                    }
                                    fieldToUpdate.SetValue(datasetInstance, floatValue);
                                    break;

                                default:
                                    fieldToUpdate.SetValue(datasetInstance, value);
                                    break;

                            }
                        }
                    }
                }
            }

            return (WaterLevelInformationInstance)datasetInstance;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemNodes"></param>
        public override void Analyse(XmlNodeList? itemNodes)
        {
            if (itemNodes == null)
            {
                throw new ArgumentNullException(nameof(itemNodes));
            }

            var waterLevelInformationInstanceDataset = AssignTemplateDataToDataSet(itemNodes) as WaterLevelInformationInstance?;
            if (waterLevelInformationInstanceDataset != null)
            {
                Items.Add((WaterLevelInformationInstance)waterLevelInformationInstanceDataset);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentGroupId"></param>
        /// <param name="name"></param>
        /// <param name="attributes"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Dictionary<string, object> Write(string name, Dictionary<string, List<string>> attributes)
        {
            var dictionary = new Dictionary<string, object>
            {
                { name, Items.ToArray() }
            };
            return dictionary;
        }
    }
}
