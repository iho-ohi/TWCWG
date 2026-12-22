using S100ExchangeSetGenerator.Interface;
using System.Xml;

namespace S100ExchangeSetGenerator.Generators
{
    public abstract class GeneratorBase
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual IExchangesetMetadataBuilder? MetadataBuilder { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public XmlNamespaceManager? NamespaceManager { get; set; }

        /// <summary>
        ///     ProducerCode
        /// </summary>
        private string _producerCode = string.Empty;
        public virtual string ProducerCode
        {
            get { return _producerCode; }
            set
            {
                _producerCode = value;
                if (MetadataBuilder != null)
                {
                    MetadataBuilder.ProducerCode = ProducerCode;
                }
            }
        }

        /// <summary>
        ///     BasePath
        /// </summary>
        private string _basePath = string.Empty;
        public virtual string BasePath
        {
            get { return _basePath; }
            set
            {
                _basePath = value;
                if (MetadataBuilder != null)
                {
                    MetadataBuilder.BasePath = BasePath;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private bool _exportFeatureCatalog = true;
        public virtual bool ExportFeatureCatalog {
            get { return _exportFeatureCatalog; }
            set
            {
                _exportFeatureCatalog = value;
                if (MetadataBuilder != null)
                {
                    MetadataBuilder.ExportFeatureCatalog = _exportFeatureCatalog;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual string UserDecidedName { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        public virtual string Name { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        public virtual string Number { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        public virtual string Region { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        public virtual string Standard { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        public virtual string Version { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime VersionDate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual Dictionary<string, string> XmlNamespaces { get; set; } = new Dictionary<string, string>();

        /// <summary>
        ///     Resets all data structures 
        /// </summary>
        public abstract void Reset();

        /// <summary>
        ///     Method creates the folder structure as specified in the meta data
        /// </summary>
        protected void CreateFolderStructure()
        {
            if (MetadataBuilder != null)
            {
                if (!Directory.Exists(@$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}"))
                {
                    Directory.CreateDirectory(@$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}");
                }

                if (!Directory.Exists(@$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}"))
                {
                    Directory.CreateDirectory(@$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}");
                }

                if (!Directory.Exists(@$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}"))
                {
                    Directory.CreateDirectory(@$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}");
                }

                if (!Directory.Exists($@"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.SupportFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}"))
                {
                    Directory.CreateDirectory(@$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.SupportFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}");
                }

                if (!Directory.Exists($@"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.CataloguesFolderName}"))
                {
                    Directory.CreateDirectory(@$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.CataloguesFolderName}");
                }
            }
        }

        /// <summary>
        ///     Inserts generic product specific attributes
        /// </summary>
        /// <param name="dataFile"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="refreshOnlyDatasetDictionaryMetadata"></param>
        /// <param name="dataSetDiscoveryIndex"></param>
        /// <param name="catalogDiscoveryIndex"></param>
        /// <returns></returns>
        protected virtual Dictionary<string, string> InsertProductSpecificAttributes(string dataFile, Dictionary<string, string> attributesDictionary, bool refreshOnlyDatasetDictionaryMetadata = false, short dataSetDiscoveryIndex = 0, short catalogDiscoveryIndex = 0)
        {
            if (!refreshOnlyDatasetDictionaryMetadata)
            {
                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Name"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Name", Standard);
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/ProductIdentifier"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/ProductIdentifier", Standard);
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Version"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Version", Version);
                }

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Date"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));
                }

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name");

                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Name"))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Name");
                    }
                    attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Name", Standard);
                }
            }

            if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier"))
            {
                attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier");
            }
            if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/ProductIdentifier"))
            {
                attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/ProductIdentifier");
            }
            attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/ProductIdentifier", Standard);

            if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version"))
            {
                attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version");
            }

            if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Version"))
            {
                attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Version");
            }
            attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Version", Version);

            if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date"))
            {
                attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date");
            }
            if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Date"))
            {
                attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Date");
            }
            attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

            return attributesDictionary;
        }
    
        /// <summary>
        ///     Load the specified exchangeset in the Xml Document
        /// </summary>
        /// <param name="fileName">full path and name of the exchangeset</param>
        /// <returns>XmlDocument</returns>
        public abstract IS100_ExchangeCatalogue? LoadFromExchangeSet(string fileName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataFiles"></param>
        /// <param name="attributes"></param>
        /// <returns></returns>
        public abstract bool Generate(string[] dataFiles, Dictionary<string, string> attributes);

        /// <summary>
        ///     Returns true if the data file is valid to be handled by this ExchangesetGenerator
        /// </summary>
        /// <param name="dataFile"></param>
        /// <returns></returns>
        public abstract bool IsValidDataFile(string dataFile);
    }
}
