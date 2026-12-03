using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    public abstract class CsvStreamImporterBase : StreamImporterBase, ICsvStreamImporterBase
    {
        protected Dictionary<string, string[]> _csvDataFiles = new();
        private bool disposedValue;

        /// <summary>
        ///     XmlDocument contains the field defintions and conversion instructions for the CDF file(s)
        /// </summary>
        public XmlDocument? CsvTemplateXmlDocument { get; set; } = null;

        /// <summary>
        ///     The character to use for separating values in the input file
        /// </summary>
        public char SeparatorCharacter { get; set; } = '\t';

        /// <summary>
        /// /
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override bool AddFile(string fileName)
        {
            if (!_csvDataFiles.ContainsKey(fileName))
            {
                string[] lines = File.ReadAllLines(fileName);
                if (lines.Length > 0)
                {
                    string[] strippedHeaderLines = lines.Where(q => q.StartsWith('-') || q.StartsWith('+') || q.StartsWith('0')).ToArray();
                    if (strippedHeaderLines.Length > 0)
                    {
                        _csvDataFiles.Add(fileName, strippedHeaderLines);
                    }
                }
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
                    _csvDataFiles.Clear();
                    _csvDataFiles = new();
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
