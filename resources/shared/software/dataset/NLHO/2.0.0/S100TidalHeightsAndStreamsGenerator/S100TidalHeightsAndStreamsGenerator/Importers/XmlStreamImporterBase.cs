using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Xsl;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    public abstract class XmlStreamImporterBase : StreamImporterBase, IXmlStreamImporterBase
    {
        protected List<XmlDocument> _xmlDataList = new();
        private bool disposedValue;

        /// <summary>
        ///     Returns true if the supplied XML is valid
        /// </summary>
        /// <returns></returns>
        public abstract bool IsValidXml { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public override bool AddFile(string fileName)
        {
            if (!String.IsNullOrEmpty(XmlTransformFileName))
            {
                var transformedXml = TransformInputDocument(fileName);
                if (String.IsNullOrEmpty(transformedXml))
                {
                    throw new InvalidOperationException("Unable to transform the input XML file. Please check the transformation file and the input XML file.");
                }

                _xmlDataList.Add(new XmlDocument());
                _xmlDataList[^1].LoadXml(transformedXml);
            }
            else
            {
                _xmlDataList.Add(new XmlFileReader().Read(fileName));
            }

            return true;
        }

        /// <summary>
        ///     If the input file needs to be transformed
        /// </summary>
        public string XmlTransformFileName { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    _xmlDataList = new();
                }

                disposedValue = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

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
    }
}
