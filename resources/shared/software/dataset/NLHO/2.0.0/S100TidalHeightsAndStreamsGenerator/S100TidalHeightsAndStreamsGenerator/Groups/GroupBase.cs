using PureHDF;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public abstract class GroupBase : H5_ItemBase
    {
        public object[]? Data { get; set; }

        public abstract Dictionary<string, string> CreateAttributeValues(XmlNode templateNode, Dictionary<string, string> attributesDictionary, short timeIndex = 0);
        public abstract (string[] name, H5Group[] group, Dictionary<string, string> localAttributes) Write<T>(XmlNode templateNode, Dictionary<string, string> attributesDictionary, string parentLevel = "");

    }
}
