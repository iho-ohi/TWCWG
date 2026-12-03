using S100TidalHeightsAndStreamsGenerator.Hdf5;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.DataSets
{
    public abstract class DataSetBase : H5_ItemBase
    {
        public object[]? Data { get; set; }

        public abstract (string name, object dataset) Write<T>(XmlNode templateNode, Dictionary<string, string> attributesDictionary, string parentLevel = "");
    }
}
