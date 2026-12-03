using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Reflection;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Hdf5
{
    public class Hdf5WaterLevelInstanceDataSet : Hdf5DatasetBase
    {
        public List<WaterLevelInstance> Items { get; set; }
        public WaterLevelInstance[,] Items2D { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Hdf5WaterLevelInstanceDataSet()
        {
            Items = new List<WaterLevelInstance>();
            Items2D = new WaterLevelInstance[0, 0];
        }

        /// <summary>
        ///     Assigns the data in the template to the created dataset
        /// </summary>
        /// <param name="itemNodes">nodes of template items (Rows/Row/Item)</param>
        /// <returns>datasetinstance</returns>
        /// <exception cref="ArgumentNullException"></exception>
        protected static WaterLevelInstance AssignTemplateDataToDataSet(XmlNodeList itemNodes)
        {
            if (itemNodes is null)
            {
                throw new ArgumentNullException(nameof(itemNodes));
            }

            object datasetInstance = new WaterLevelInstance();
            foreach (XmlNode itemNode in itemNodes)
            {
                var name = itemNode.Attributes?["name"]?.Value ?? string.Empty;
                var value = itemNode.Attributes?["value"]?.Value ?? string.Empty;

                if (!string.IsNullOrEmpty(name))
                {
                    FieldInfo[] fields = datasetInstance.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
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

            return (WaterLevelInstance)datasetInstance;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemNodes"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void Analyse(XmlNodeList? itemNodes)
        {
            if (itemNodes == null)
            {
                throw new ArgumentNullException(nameof(itemNodes));
            }

            var waterLevelInstanceDataset = AssignTemplateDataToDataSet(itemNodes) as WaterLevelInstance?;
            if (waterLevelInstanceDataset != null)
            {
                Items.Add((WaterLevelInstance)waterLevelInstanceDataset);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="attributes"></param>
        /// <returns></returns>
        public override Dictionary<string, object> Write(string name, Dictionary<string, List<string>> attributes)
        {
            if (Items2D.Length > 0)
            {
                return new Dictionary<string, object>() { { name, Items2D } };
            }
            else if (Items.Count > 0)
            {
                return new Dictionary<string, object>() { { name, Items } };
            }

            throw new DatasetCreationException("Could not create a WaterLevelInstance dataset!");
        }
    }
}
