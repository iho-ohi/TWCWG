using Microsoft.Research.Science.Data;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    public abstract class CdfStreamImporterBase : StreamImporterBase, ICdfStreamImporterBase
    {
        protected List<Microsoft.Research.Science.Data.DataSet> _cdfDataList = new(); // multiple files can exists but they need to be the same field definition wise
        private bool disposedValue;

        /// <summary>
        ///     XmlDocument contains the field defintions and conversion instructions for the CDF file(s)
        /// </summary>
        public XmlDocument? CdfTemplateXmlDocument { get; set; } = null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public override bool AddFile(string fileName)
        {
            if (_cdfDataList.FirstOrDefault(q => q.URI.Contains(fileName)) == default)
            {
                _cdfDataList.Add(Microsoft.Research.Science.Data.DataSet.Open(fileName, ResourceOpenMode.ReadOnly));
            }

            return true;
        }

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
                    foreach (var cdfData in _cdfDataList)
                    {
                        cdfData?.Dispose();
                    }

                    _cdfDataList = new();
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
    }
}
