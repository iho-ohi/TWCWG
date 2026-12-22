using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using System.Xml.Xsl;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public abstract class StationDataBuilderBase : BuilderBase
    {
        protected List<XmlDocument> _xmlDataList = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inputFileName"></param>
        /// <returns></returns>
        protected string TransformInputDocument(string inputFileName)
        {
            var inputXmlDoc = new XmlDocument();
            inputXmlDoc.Load(inputFileName);

            var xmlTransformer = new XslCompiledTransform();
            xmlTransformer.Load(XmlTransformFileName);

            var transformer = new XmlTransformer(inputXmlDoc, xmlTransformer);
            XmlDocument transformedXmlDoc = transformer.Transform();
            return transformedXmlDoc.InnerXml;
        }

        public abstract StationDataContainer[] Analyze(StationDataContainer[] instances);
        public abstract Geometry? GetBoundingBox(StationDataContainer[] instances);
        public abstract override StationDataContainer[] ParseData();
    }
}
