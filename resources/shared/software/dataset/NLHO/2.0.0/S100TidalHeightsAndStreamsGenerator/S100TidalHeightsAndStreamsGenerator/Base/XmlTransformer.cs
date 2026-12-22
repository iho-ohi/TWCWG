using System.Xml;
using System.Xml.Xsl;

namespace S100TidalHeightsAndStreamsGenerator.Base
{
    public class XmlTransformer
    {
        private readonly XslCompiledTransform _transformer;
        private readonly XmlDocument _xmlDocument;

        public XmlTransformer(XmlDocument xmlDocument, XslCompiledTransform transformer)
        {
            _xmlDocument = xmlDocument;
            _transformer = transformer;
        }

        /// <summary>
        /// </summary>
        /// <returns></returns>
        public XmlDocument Transform()
        {
            var buf = new MemoryStream();
            XmlWriter writer = XmlWriter.Create(buf);

            _transformer.Transform(_xmlDocument, null, writer);
            buf.Seek(0, SeekOrigin.Begin);

            var transformedXmlDoc = new XmlDocument();
            transformedXmlDoc.Load(buf);
            return transformedXmlDoc;
        }
    }
}
