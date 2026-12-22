using PureHDF;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Hdf5;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Reflection;

namespace S100TidalHeightsAndStreamsGenerator.Products
{
    public abstract class ProductBase : H5_ItemBase
    {
        public virtual BuilderBase? DataBuilder { get; set; }
        public virtual IExchangesetMetadataBuilder? MetadataBuilder { get; set; }

        public virtual List<H5_ItemBase> Root { get; set; } = new List<H5_ItemBase>();
        public virtual long H5_FileId { get; set; }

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
        public virtual string Name { get; set; } = string.Empty;
        public virtual string Number { get; set; } = string.Empty;
        public virtual string Region { get; set; } = string.Empty;
        public virtual string FileName { get; set; } = string.Empty;
        public virtual string TemplateName { get; set; } = string.Empty;
        public virtual string[]? ValidFeatureTypes { get; set; }
        public virtual string Standard { get; set; } = string.Empty;
        public virtual string Version { get; set; } = string.Empty;
        public virtual DateTime VersionDate { get; set; }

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
        ///     UserDecidedName
        /// </summary>
        public virtual string UserDecidedName { get; set; } = string.Empty;

        /// <summary>
        ///     ExportFeatureCatalog
        /// </summary>
        private bool _exportFeatureCatalog = true;
        public bool ExportFeatureCatalog
        {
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
        ///     ExportMDMetadata
        /// </summary>
        public virtual bool ExportMDMetadata { get; set; } = false;

        /// <summary>
        /// 
        /// </summary>
        public virtual Dictionary<string, string> XmlNamespaces { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fi"></param>
        /// <returns></returns>
        protected static string? FieldNameMapper(FieldInfo fi)
        {
            var attr = fi.GetCustomAttribute<H5NameAttribute>();
            if (attr != null)
            {
                return attr.Name;
            }

            if (fi.Name.StartsWith('<') && fi.Name.EndsWith(">k__BackingField"))
            {
                return fi.Name[1..fi.Name.IndexOf('>')];
            }

            return fi.Name;
        }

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

                if (!Directory.Exists($@"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}"))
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
        /// <param name="attributesDictionary"></param>
        /// <param name="refreshOnlyDatasetDictionaryMetadata"></param>
        /// <returns></returns>
        protected virtual Dictionary<string, string> InsertProductSpecificAttributes(Dictionary<string, string> attributesDictionary, bool refreshOnlyDatasetDictionaryMetadata = false)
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

                if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name"))
                {
                    attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name", Standard);
                }
            }

            if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier"))
            {
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier", Standard);
            }

            if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version"))
            {
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version", Version);
            }

            if (!attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date"))
            {
                attributesDictionary.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));
            }

            return attributesDictionary;
        }

        /// <summary>
        ///     Main entry in the converter. Starts the conversion given a template based on the standard and DCF
        /// </summary>
        /// <returns>the product</returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public abstract ProductBase CreateProductFromTemplate();
    }
}
