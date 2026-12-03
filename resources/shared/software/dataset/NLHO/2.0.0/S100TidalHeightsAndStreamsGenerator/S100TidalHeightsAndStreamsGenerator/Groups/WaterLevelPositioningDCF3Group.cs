using PureHDF;
using S100TidalHeightsAndStreamsGenerator.DataSets;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public class WaterLevelPositioningDCF3Group : GroupBase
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
            throw new NotImplementedException();

            //var localData = Array.ConvertAll(Data ?? new object[0], s => new WaterLevelDataContainer
            //{
            //    Id = ((WaterLevelDataContainer)s).Id,
            //    Grid2DData = ((WaterLevelDataContainer)s).Grid2DData,
            //    LinearData = ((WaterLevelDataContainer)s).LinearData
            //});

            //string level = GetLevel(templateNode) + "/";
            //var groupName = GetXMLTemplateAttributeValue(templateNode, "name"); ;

            //H5_GroupId = HDF5CSharp.Hdf5.CreateOrOpenGroup(parentGroupId, groupName);

            //var dataSetNodes = templateNode.SelectNodes("DataSet");
            //if (dataSetNodes != null && dataSetNodes.Count > 0)
            //{
            //    // analyze template, retrieve structure and parse Data into template format
            //    foreach (XmlNode dataSetNode in dataSetNodes)
            //    {
            //        if (dataSetNode != null)
            //        {
            //            string objectTypeName = dataSetNode.Attributes?["name"]?.Value.ToString() ?? string.Empty;

            //            if (String.IsNullOrEmpty(objectTypeName) == false)
            //            {
            //                var factory = new DataSetFactory();
            //                var dataSetInstance = factory.Create(objectTypeName);
            //                dataSetInstance.Data = localData.First().LinearData.ToArray();
            //                dataSetInstance.Write<T>(H5_GroupId, dataSetNode, attributesDictionary, level);
            //            }
            //        }
            //    }
            //}

            //HDF5CSharp.Hdf5.CloseGroup(H5_GroupId);
            //return attributesDictionary;
        }
    }
}
