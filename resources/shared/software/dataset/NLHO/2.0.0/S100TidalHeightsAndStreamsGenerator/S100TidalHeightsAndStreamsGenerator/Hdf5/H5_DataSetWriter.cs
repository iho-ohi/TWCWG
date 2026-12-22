using S100TidalHeightsAndStreamsGenerator.Exceptions;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Hdf5
{
    public class H5_DatasetWriter : H5_ItemBase
    {
        public long H5_DataSetId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public H5_DatasetWriter() 
        {
            H5_DataSetId = -1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        /// <returns></returns>
        public Dictionary<string, object> Write(XmlNode templateNode, Dictionary<string, string> attributesDictionary)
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
                        // attributes??
                    }
                }

                string name = GetXMLTemplateAttributeValue(templateNode, "name");
                string value = GetXMLTemplateAttributeValue(templateNode, "value");
                string commaSeparator = GetXMLTemplateAttributeValue(templateNode, "separator");
                                
                if (!String.IsNullOrEmpty(value))
                {
                    var dictionary = new Dictionary<string, object>();

                    // value is embedded in the template. Use this for the dataset
                    if (!String.IsNullOrEmpty(commaSeparator))
                    {
                        string[] values = value.Split(new[] { commaSeparator }, StringSplitOptions.RemoveEmptyEntries);
                        dictionary.Add(name, values);
                    }
                    else
                    {
                        dictionary.Add(name, value);
                    }

                    return dictionary;
                }
                else
                {
                    //retrieve dataset type and create dataset
                    string objectType = templateNode.Attributes["type"]?.Value ?? string.Empty;
                    if (!String.IsNullOrEmpty(objectType))
                    {
                        var rowNodes = templateNode.SelectNodes(@"Rows/Row");
                        if (rowNodes != null &&
                            rowNodes.Count > 0 &&
                            CreateDataSetType(objectType) is Hdf5DatasetBase dataSet)
                        {
                            foreach (XmlNode rowNode in rowNodes)
                            {
                                var itemNodes = rowNode.SelectNodes(@"Item");
                                if (itemNodes != null && itemNodes.Count > 0)
                                {
                                    dataSet.Analyse(itemNodes);
                                }
                            }

                            Dictionary<string, object> dictionary = dataSet.Write(name, attributes);
                            return dictionary;
                        }
                    }
                }
            }

            throw new DatasetCreationException("Could not create dataset for a template with no attributes!");
        }
    }
}
