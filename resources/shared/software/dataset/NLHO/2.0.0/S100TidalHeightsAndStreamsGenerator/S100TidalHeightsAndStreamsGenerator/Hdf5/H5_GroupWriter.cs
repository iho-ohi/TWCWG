using PureHDF;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Hdf5
{
    public class H5_GroupWriter : H5_ItemBase
    {
        public long H5_GroupId { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public H5_GroupWriter()
        {
            H5_GroupId = -1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public (string name, H5Group group) Write(XmlNode templateNode, Dictionary<string, string> attributesDictionary)
        {
            if (templateNode is null)
            {
                throw new ArgumentNullException(nameof(templateNode));
            }

            if (attributesDictionary is null)
            {
                throw new ArgumentNullException(nameof(attributesDictionary));
            }

            string level = GetLevel(templateNode) + "/";

            string baseGroupName = "";
            if (templateNode.Attributes != null && templateNode.Attributes.Count > 0)
            {
                baseGroupName = GetXMLTemplateAttributeValue(templateNode, "name");

                Dictionary<string, H5Attribute> processedAttributes = ParseXMLTemplate(templateNode, attributesDictionary, level);
                var mainGroup = new H5Group();
                foreach (var attribute in processedAttributes)
                {
                    mainGroup.Attributes.Add(attribute.Key, attribute.Value);
                }

                var groupNodes = templateNode.SelectNodes(@"Group");
                if (groupNodes != null && groupNodes.Count > 0)
                {
                    foreach (XmlNode groupNode in groupNodes)
                    {
                        var h5GroupWriter = new H5_GroupWriter();
                        (var name, var nestedGroup) = h5GroupWriter.Write(groupNode, attributesDictionary);
                        mainGroup[name] = nestedGroup;
                    }
                }

                var dataSetNodes = templateNode.SelectNodes(@"DataSet");
                if (dataSetNodes != null && dataSetNodes.Count > 0)
                {
                    foreach (XmlNode dataSetNode in dataSetNodes)
                    {
                        var h5dataSetWriter = new H5_DatasetWriter();
                        var dictionary = h5dataSetWriter.Write(dataSetNode, attributesDictionary);
                        mainGroup[dictionary.First().Key] = dictionary.First().Value;
                    }
                }

                return (baseGroupName, mainGroup);
            }

            throw new GroupCreationException("Could not create group for a template with no attributes!");
        }
    }
}
