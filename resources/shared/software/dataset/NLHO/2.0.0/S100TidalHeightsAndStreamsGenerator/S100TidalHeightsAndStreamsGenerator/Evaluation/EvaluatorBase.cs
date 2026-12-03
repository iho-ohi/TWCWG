using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    public abstract class EvaluatorBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="xmlTemplateName"></param>
        public abstract void Initialize(string fileName, string xmlTemplateName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="productType"></param>
        /// <param name="dataCodingFormat"></param>
        /// <param name="createRegularGrid"></param>
        /// <param name="createGrid"></param>
        /// <param name="envelopeGeometry"></param>
        /// <param name="xmlTemplateName"></param>
        /// <returns></returns>
        public abstract BuilderBase? RetrieveBuilder(string fileName, Enumerations.ProductType productType, Enumerations.DataCodingFormat dataCodingFormat, bool createRegularGrid = true, bool createGrid = true, Geometry? envelopeGeometry = null, string xmlTemplateName = "");

        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateXmlDocument"></param>
        /// <param name="attributeName"></param>
        /// <returns></returns>
        public static T GetTemplateAttributeValue<T>(XmlDocument templateXmlDocument, string nodeName, string attributeName)
        {
            var attributeNode = templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='{nodeName}']");
            if (attributeNode != null && attributeNode.Attributes?.Count > 0 && attributeNode.Attributes[attributeName] != null)
            {
                return (T)Convert.ChangeType(attributeNode.Attributes[attributeName]?.Value ?? string.Empty, typeof(T));
            }

            return default!;
        }
    }
}
