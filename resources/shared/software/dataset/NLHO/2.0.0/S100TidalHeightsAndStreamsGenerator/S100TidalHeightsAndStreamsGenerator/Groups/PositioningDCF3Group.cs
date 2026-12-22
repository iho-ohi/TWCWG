using PureHDF;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public class PositioningDCF3Group : GroupBase
    {
        public long H5_GroupId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        /// <returns></returns>
        public override Dictionary<string, string> CreateAttributeValues(XmlNode templateNode, Dictionary<string, string> attributesDictionary, short timeIndex = 0)
        {
            return attributesDictionary;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="parentLevel"></param>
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

            string level = GetLevel(templateNode) + "/";
            var groupName = GetXMLTemplateAttributeValue(templateNode, "name"); ;

            var positioningGroup = new H5Group();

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
                            var factory = new DataSetFactory();
                            var dataSetInstance = factory.Create(objectTypeName);
                            dataSetInstance.Data = localData[0].LinearData.ToArray();
                            (var name, var dataset) = dataSetInstance.Write<T>(dataSetNode, attributesDictionary, level);
                            positioningGroup.Add(name, dataset);
                        }
                    }
                }

                return (new string[] { groupName }, new H5Group[] { positioningGroup }, attributesDictionary);
            }

            throw new GroupCreationException("Cannot create a Positioning HDF5 group from an invalid or empty definition!");
        }
    }
}
