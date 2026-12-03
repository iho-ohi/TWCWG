using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Exceptions;
using S100ExchangeSetGenerator.Interface;
using S100ExchangeSetGenerator.Types;
using System.Text;
using System.Xml;

namespace S100ExchangeSetGenerator.MetaData
{
    public class ExchangesetMetadataBuilder : IExchangesetMetadataBuilder
    {
        public string StandardName { get; set; } = string.Empty;
        public string BasePath { get; set; } = Path.GetTempPath();
        public string RootFolderName { get; set; } = "S100_ROOT";
        public string SubFolderName { get; set; } = string.Empty;
        public string DataFolderName { get; set; } = "DATASET_FILES";
        public string SupportFolderName { get; set; } = "SUPPORT_FILES";
        public string CataloguesFolderName { get; set; } = "CATALOGUES";
        public string CatalogueFileName { get; set; } = "CATALOG.XML";
        public string ProducerCode { get; set; } = "0000";
        public string Standard { get; set; } = string.Empty;
        public bool WriteMetaDataFiles { get; set; }

        private bool _exportFeatureCatalog = true;
        public bool ExportFeatureCatalog
        {
            get { return _exportFeatureCatalog; }
            set
            {
                _exportFeatureCatalog = value;
                if (ExchangeCatalogue != null)
                {
                    ExchangeCatalogue.ExportFeatureCatalog = _exportFeatureCatalog;
                }
            }
        }

        public IS100_ExchangeCatalogue? ExchangeCatalogue { get; set; } = null;
        public IMD_Metadata[] MD_Metadata { get; set; } = [];

        #region Public functions

        /// <summary>
        ///     Adds attributes for catalogue files
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns></returns>
        public virtual Dictionary<string, string> AddFeatureCatalogueAttributes(Dictionary<string, string> attributes)
        {
            if (attributes is null)
            {
                throw new ArgumentNullException(nameof(attributes));
            }

            if (ExportFeatureCatalog)
            {
                /// initializes feature catalogues
                var featureCatalogueBuilder = new FeatureCatalogueBuilder()
                {
                    BasePath = $@"{BasePath}\{RootFolderName}\{SubFolderName}\{CataloguesFolderName}",
                    Standard = Standard,
                    StandardName = StandardName,
                    ProducerCode = ProducerCode
                };
                attributes = featureCatalogueBuilder.Process(attributes);
            }

            return attributes;
        }

        /// <summary>
        ///     Adds attributes for support files
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns></returns>
        public virtual Dictionary<string, string> AddSupportFileAttributes(Dictionary<string, string> attributes)
        {
            if (attributes is null)
            {
                throw new ArgumentNullException(nameof(attributes));
            }

            /// initializes support files
            var supportFileBuilder = new SupportFileBuilder()
            {
                BasePath = $@"{BasePath}\{RootFolderName}\{SubFolderName}\{SupportFolderName}",
                Standard = Standard,
                StandardName = StandardName
            };

            return supportFileBuilder.Process(attributes, !WriteMetaDataFiles); ;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public virtual bool LoadExchangeSet(string fileName)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(fileName);

           // var xmlReader = new XmlNodeReader(xmlDoc);

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public virtual bool LoadMetadataSet(string fileName)
        {
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void Reset()
        {
            if (ExchangeCatalogue == null)
            {
                throw new PropertyNullException(nameof(ExchangeCatalogue));
            }

            ExchangeCatalogue.OtherLocale = [];
            ExchangeCatalogue.DatasetDiscoveryMetadata = [];
            ExchangeCatalogue.CatalogueDiscoveryMetadata = [];
            ExchangeCatalogue.SupportFileDiscoveryMetadata = [];
        }

        /// <summary>
        ///     Does an incremental build of the exchange set using specified attributes
        /// </summary>
        /// <param name="attributes"></param>
        public virtual void ParseAttributes(Dictionary<string, string> attributes)
        {
            if (attributes is null)
            {
                throw new ArgumentNullException(nameof(attributes));
            }

            if (ExchangeCatalogue == null)
            {
                throw new PropertyNullException(nameof(ExchangeCatalogue));
            }

            ExchangeCatalogue.Parse("/ExchangeCatalogue", attributes);

            var localMdMetaData = MD_Metadata.ToList();
            var newMdMetaData = new MD_Metadata
            {
                NamespacePrefix = "mdb",
                NamespaceUri = @"http://standards.iso.org/iso/19115/-3/mdb/2.0"
            };
            newMdMetaData.Parse("/MD_Metadata", attributes);
            localMdMetaData.Add(newMdMetaData);

            MD_Metadata = localMdMetaData.ToArray();
        }

        /// <summary>
        ///     Serializes each metadata object to XML and saves this to disk
        /// </summary>
        /// <param name="namespaces"></param>
        /// <param name="s1xxSchemaLocation"></param>
        /// <param name="isoSchemaLocation"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public virtual void SaveMetadata(Dictionary<string, string> namespaces, string s1xxSchemaLocation, string isoSchemaLocation)
        {
            if (ExchangeCatalogue == null)
            {
                throw new PropertyNullException(nameof(ExchangeCatalogue));
            }

            Dictionary<string, string> localNamespaces = new();
            localNamespaces.AddRange(namespaces);
            localNamespaces.Add("xsi:schemaLocation http://www.w3.org/2001/XMLSchema-instance", s1xxSchemaLocation);

            var exchangeCatalogueStringWriter = new StringWriterWithEncoding(Encoding.UTF8);

            var xmlWriter = XmlWriter.Create(exchangeCatalogueStringWriter,
                new XmlWriterSettings
                {
                    Encoding = Encoding.UTF8,
                    Indent = true,
                    OmitXmlDeclaration = false,
                    NewLineHandling = NewLineHandling.None
                });

            // XML declaration
            xmlWriter.WriteStartDocument(false);

            // Schematron processing instruction
            xmlWriter.WriteProcessingInstruction(
                "xml-model",
                "href=\"https://schemas.s100dev.net/schemas/S100/5.2.0/S100Catalog/20240415/S100_XC.sch\" " +
                "type=\"application/xml\" " +
                "schematypens=\"http://purl.oclc.org/dsdl/schematron\""
            );

            ExchangeCatalogue.ExportFeatureCatalog = ExportFeatureCatalog;
            ExchangeCatalogue.XmlNamespaces = localNamespaces;
            ExchangeCatalogue.WriteXml(xmlWriter);

            xmlWriter.Flush();
            xmlWriter.Close();

            string xmlStringExchangeCatalogue = exchangeCatalogueStringWriter.ToString();
            // write to disk

            using (var fileExchangeCatalogue = new StreamWriter(@$"{BasePath}\{RootFolderName}\{CatalogueFileName}"))
            {
                try
                {
                    fileExchangeCatalogue.Write(xmlStringExchangeCatalogue);
                    fileExchangeCatalogue.Flush();
                    fileExchangeCatalogue.Close();
                }
                catch (Exception)
                {
                    return;
                }            
            }

            localNamespaces = new();
            localNamespaces.AddRange(namespaces);
            localNamespaces.Add("xsi:schemaLocation http://www.w3.org/2001/XMLSchema-instance", isoSchemaLocation);

            if (WriteMetaDataFiles)
            {
                foreach (IMD_Metadata mdMetadata in MD_Metadata)
                {
                    var metadataStringWriter = new StringWriterWithEncoding(Encoding.UTF8);
                    xmlWriter = XmlWriter.Create(metadataStringWriter, new XmlWriterSettings
                    {
                        Encoding = Encoding.UTF8,
                        Indent = true,
                        OmitXmlDeclaration = false,
                        NewLineHandling = NewLineHandling.None
                    });

                    mdMetadata.XmlNamespaces = localNamespaces;
                    mdMetadata.WriteXml(xmlWriter);

                    xmlWriter.Flush();
                    xmlWriter.Close();

                    string xmlStringMetadata = metadataStringWriter.ToString();
                    // write to disk

                    using (var fileMetaData = new StreamWriter(@$"{BasePath}\{RootFolderName}\{SubFolderName}\{SupportFolderName}\{ProducerCode.PadRight(4, char.Parse("0"))}\MD_{mdMetadata.IdentificationInformation[0].AssociatedResource[0].Name.Filename.Replace(".hdf5", "", StringComparison.OrdinalIgnoreCase).Replace(".h5", "", StringComparison.OrdinalIgnoreCase)}.XML"))
                    {
                        try
                        {
                            fileMetaData.Write(xmlStringMetadata);
                            fileMetaData.Flush();
                            fileMetaData.Close();
                        }
                        catch (Exception)
                        {
                            return;
                        }
                    }
                }
            }
        }

        #endregion
    }
}
