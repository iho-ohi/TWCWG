using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.MetaData;
using S100TidalHeightsAndStreamsGenerator.Products;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    /// <summary>
    ///     This is a sample implementation of a linear stream data builder. It is used to parse the NIOZ ferry ADCP data.
    /// </summary>
    public class NiozLinearStreamDataBuilder : LinearStreamBuilderBase
    {
        private StreamDataContainer[] _internalDataStore = Array.Empty<StreamDataContainer>();
        private DataCodingFormat _dataCodingFormat = DataCodingFormat.DCF4;

        #region Properties

        public override DataCodingFormat DataCodingFormat
        {
            get { return _dataCodingFormat; }
            set { _dataCodingFormat = value; }
        }
        public override ProductType ProductType => ProductType.S111;
        public override bool IsGrid => false;
        public override bool IsRegular => false;

        /// <summary>
        ///     True if XML data is valid
        /// </summary>
        /// <param name="doc"></param>
        /// <returns></returns>
        public override bool IsValidXml
        {
            get
            {
                return false;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override Geometry? GetBoundingBox()
        {
            return GetBoundingBox(_internalDataStore);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Geometry? GetBoundingBox(Dictionary<long, StreamDataItem[,]> instances)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override StreamDataContainer[] ParseData()
        {
            if (DataImporter != null)
            {
                DataImporter.CoordinateConverter = CoordinateConverter;
                DataImporter.MetaDataValues = MetaDataValues;
                DataImporter.Hp33DataPath = Hp33DataPath;
                DataImporter.InputIsRelativeTimeSeries = InputIsRelativeTimeSeries;
                DataImporter.IsFlowSpeedInKnots = IsFlowSpeedInKnots;
                DataImporter.StartTimeDataSeries = StartTimeDataSeries;
                DataImporter.EndTimeDataSeries = EndTimeDataSeries;
                DataImporter.WriteDebugGMLFile = WriteDebugGMLFile;
                _internalDataStore = DataImporter.ParseData();
                return _internalDataStore;
            }

            return Array.Empty<StreamDataContainer>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public override string[] Requirements()
        {
            if (_templateXmlDocument == null)
            {
                return Array.Empty<string>();
            }

            var requiredVariables = new List<string>
            {
                "type:cdf", // element 0 describes the type of data
                "input:linear",
                "output:linear",
                "subtype:streamlinear"
            };

            XmlNode? northDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='northData']");
            if (northDataNode != null)
            {
                var northDataString = northDataNode.InnerText ?? "";
                if (!System.String.IsNullOrEmpty(northDataString))
                {
                    requiredVariables.Add($"var:{northDataString}");
                }
            }

            XmlNode? eastDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='eastData']");
            if (eastDataNode != null)
            {
                var eastDataString = eastDataNode.InnerText ?? "";
                if (!System.String.IsNullOrEmpty(eastDataString))
                {
                    requiredVariables.Add($"var:{eastDataString}");
                }
            }

            XmlNode? longitudeDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='longitudeData']");
            if (longitudeDataNode != null)
            {
                var longitudeDataString = longitudeDataNode.InnerText ?? "";
                if (!System.String.IsNullOrEmpty(longitudeDataString))
                {
                    requiredVariables.Add($"var:{longitudeDataString}");
                }
            }

            XmlNode? latitudeDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='latitudeData']");
            if (latitudeDataNode != null)
            {
                var latitudeDataString = latitudeDataNode.InnerText ?? "";
                if (!System.String.IsNullOrEmpty(latitudeDataString))
                {
                    requiredVariables.Add($"var:{latitudeDataString}");
                }
            }

            XmlNode? timeDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='timeData']");
            if (timeDataNode != null)
            {
                var timeDataString = timeDataNode.InnerText ?? "";
                if (!System.String.IsNullOrEmpty(timeDataString))
                {
                    requiredVariables.Add($"var:{timeDataString}");
                }
            }

            XmlNode? dayDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='dayData']");
            if (dayDataNode != null)
            {
                var dayDataNodeString = dayDataNode.InnerText ?? "";
                if (!System.String.IsNullOrEmpty(dayDataNodeString))
                {
                    requiredVariables.Add($"var:{dayDataNodeString}");
                }
            }

            return requiredVariables.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="userDecidedObjectName"></param>
        /// <param name="region"></param>
        /// <param name="producerCode"></param>
        /// <param name="agency"></param>
        /// <param name="comment"></param>
        /// <param name="metadataAttributes"></param>
        /// <returns></returns>
        public override bool Process(string basePath, string userDecidedObjectName, string region, string producerCode, string agency, string comment,  Dictionary<string, string> metadataAttributes)
        {
            if (_internalDataStore.Length == 0)
            {
                return false;
            }

            var metaDataInfo = System.String.Empty;
            if (MetaDataValues.Count > 0)
            {
                metaDataInfo = MetaDataValues.Aggregate("", (current, item) => current + ("[" + item.Key + ", " + item.Value + "] "));
            }

            var issueDateTime = DateTime.Now;
            metadataAttributes = FinalizeMetaDataAttributes(userDecidedObjectName, metaDataInfo, issueDateTime, agency, comment, metadataAttributes);

            _internalDataStore = Analyze(_internalDataStore);

            Console.WriteLine($"Analyzed and generated {_internalDataStore.Length.ToString()} stream datapoint{(_internalDataStore.Length == 1 ? "" : "s")} ..");

            var dataContainer = new DataContainer<StreamDataContainer>
            {
                Data = _internalDataStore,
                MetadataAttributes = metadataAttributes
            };

            var h5S111Product = new S111_DCF4_ProductWriter()
            {
                DataContainer = dataContainer,
                BasePath = basePath,
                FileName = $@"[StandardCode][ProducerCode]_[UserDecidedName]_[Sequence].h5",
                UserDecidedName = userDecidedObjectName.ToUpper(),
                ProducerCode = producerCode,
                Region = region,
                DataBuilder = this,
                ExportFeatureCatalog = ExportFeatureCatalog,
                ExportMDMetadata = ExportMDMetadata
            };
            h5S111Product.Progress += delegate { Console.Write("#"); };

            try
            {
                h5S111Product.CreateProductFromTemplate();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Console.WriteLine("\nReady.");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override Dictionary<string, string> GetDefaultMetaDataAttributes()
        {
            return new Dictionary<string, string>
                {
                    { "/MD_Metadata/Contact[0]/Role", "originator" },
                    { "/MD_Metadata/DateInfo[0]/Date", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")  },
                    { "/MD_Metadata/DateInfo[0]/DateType", "creation" },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Title", "Surface Current Data Product" },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Date/Date", DateTime.Now.ToString("yyyy-MM-dd") },
                    { "/MD_Metadata/IdentificationInformation[0]/Citation/Date/DateType", "creation" },
                    { "/MD_Metadata/IdentificationInformation[0]/PointOfContact/Role", "owner" },
                    { "/MD_Metadata/IdentificationInformation[0]/TopicCategory[0]", "oceans" },
                    { "/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/AssociationType", "crossReference" },
                    { "/MD_Metadata/MetadataStandard[0]/Title", "ISO-19115-3: Geographic Information - Metadata - XML schema implementation for fundamental concepts" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/Purpose", "newDataset" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/Scope", "featureCatalogue" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/Identifier/Date", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss") },
                    { "/ExchangeCatalogue/Contact/Organization", "International Hydrographic Organization" },
                    { "/ExchangeCatalogue/Contact/Address/AdministrativeArea", "4 quai Antoine 1er" },
                    { "/ExchangeCatalogue/Contact/Address/PostalCode", "B.P.445" },
                    { "/ExchangeCatalogue/Contact/Address/Country", "MONACO CEDEX" },
                    { "/ExchangeCatalogue/Contact/Phone/Number", "+377 93 10 81 00" },
                    { "/ExchangeCatalogue/Contact/Phone/NumberType", "voice" },
                    { "/ExchangeCatalogue/ExchangeCatalogueComment", "Dataset is ADCP ferry based data collected on the ‘Texelstroom’ operated by TESO (Koninklijke N.V. Texels Eigen Stoomboot Onderneming). ADCP operation, analysis and corrections were done by NIOZ (Royal Netherlands Institute for Sea Research). For more information see https://www.nioz.nl/en/expertise/wadden-delta-research-centre/facilities-technology/instruments/dynamics-of-the-marsdiep and  https://os.copernicus.org/articles/18/1805/2022/" },
                    { "/ExchangeCatalogue/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Classification", "unclassified" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment", "Dataset is ADCP ferry based data collected on the ‘Texelstroom’ operated by TESO (Koninklijke N.V. Texels Eigen Stoomboot Onderneming). ADCP operation, analysis and corrections were done by NIOZ (Royal Netherlands Institute for Sea Research). For more information see https://www.nioz.nl/en/expertise/wadden-delta-research-centre/facilities-technology/instruments/dynamics-of-the-marsdiep and  https://os.copernicus.org/articles/18/1805/2022/" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Copyright", "true" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/DataProtection", "false" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/HorizontalDatumReference", "EPSG" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/HorizontalDatumValue", "4326" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/MetadataPointOfContact/Role", "owner" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/MetadataDateStamp", DateTime.Now.ToString("yyyy-MM-dd") },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/MetadataLanguage[0]", "English" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/NotForNavigation", "true" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/ProducingAgency/Role", "owner" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/Purpose", "newDataset" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/NavigationPurpose[0]", "transit" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/CompliancyCategory", "category4" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/TypeOfCurrentData", "3" },
                    { "/ExchangeCatalogue/DatasetDiscoveryMetadata/VerticalDatum", "meanLowerLowWater" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/RevisionStatus", "new" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/EditionNumber", "1" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/DataType", "XML" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/CompressionFlag", "false" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Name", "ISO 19115-3" },
                    { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Version", "1" },
                    { "/horizontalCRS", "4326" },
                    { "/datasetDeliveryInterval", new DatasetDeliveryInterval() {Years = 1}.ToString() },
                    { "/depthTypeIndex", "2" },
                    { "/verticalCoordinateBase", "2" },
                    { "/surfaceCurrentDepth", "5.0" },
                    { "/SurfaceCurrent/commonPointRule", "4" },
                    { "/SurfaceCurrent/SurfaceCurrent_x/dataDynamicity", "4" },
                    { "/SurfaceCurrent/SurfaceCurrent_x/Group_x/timeIntervalIndex", "0" }
                };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userDecidedObjectName"></param>
        /// <param name="metaDataInfo"></param>
        /// <param name="issueDateTime"></param>
        /// <param name="agency"></param>
        /// <param name="comment"></param>
        /// <param name="abstractComment"></param>
        /// <param name="metadataAttributes"></param>
        /// <returns></returns>
        private Dictionary<string, string> FinalizeMetaDataAttributes(string userDecidedObjectName, string metaDataInfo, DateTime issueDateTime, string agency, string comment, Dictionary<string, string> metadataAttributes)
        {
            if (!System.String.IsNullOrEmpty(userDecidedObjectName))
            {
                if (!metadataAttributes.ContainsKey("/MD_Metadata/MetadataIdentifier/Description"))
                {
                    metadataAttributes.Add("/MD_Metadata/MetadataIdentifier/Description", $"S-111 ISO Metadata {userDecidedObjectName} dataset");
                }

                if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/ExchangeCatalogueDescription"))
                {
                    metadataAttributes.Add("/ExchangeCatalogue/ExchangeCatalogueDescription", $"S-111 {userDecidedObjectName} dataset");
                }

                if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/Description"))
                {
                    metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/Description", userDecidedObjectName);
                }

                if (!metadataAttributes.ContainsKey("/geographicIdentifier"))
                {
                    metadataAttributes.Add("/geographicIdentifier", userDecidedObjectName);
                }
            }

            if (!System.String.IsNullOrEmpty(metaDataInfo))
            {
                if (!metadataAttributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Abstract"))
                {
                    metadataAttributes.Add("/MD_Metadata/IdentificationInformation[0]/Abstract", metaDataInfo);
                }

                if (!metadataAttributes.ContainsKey("/SurfaceCurrent/methodCurrentsProduct"))
                {
                    metadataAttributes.Add("/SurfaceCurrent/methodCurrentsProduct", metaDataInfo);
                }
            }

            if (issueDateTime != DateTime.MinValue)
            {
                if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/IssueDate"))
                {
                    metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/IssueDate", issueDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ"));
                }

                if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/IssueDate"))
                {
                    metadataAttributes.Add("/ExchangeCatalogue/SupportFileDiscoveryMetadata/IssueDate", issueDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ"));
                }

                if (!metadataAttributes.ContainsKey("/issueTime"))
                {
                    metadataAttributes.Add("/issueTime", issueDateTime.ToString("HH:mm:ssZ"));
                }

                if (!metadataAttributes.ContainsKey("/issueDate"))
                {
                    metadataAttributes.Add("/issueDate", issueDateTime.ToString("yyyy-MM-dd"));
                }
            }

            if (!System.String.IsNullOrEmpty(comment))
            {
                if (metadataAttributes.ContainsKey("/ExchangeCatalogue/ExchangeCatalogueComment"))
                {
                    metadataAttributes.Remove("/ExchangeCatalogue/ExchangeCatalogueComment");
                }
                metadataAttributes.Add("/ExchangeCatalogue/ExchangeCatalogueComment", comment);

                if (metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment"))
                {
                    metadataAttributes.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment");
                }
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/Comment", comment);
            }

            return metadataAttributes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <param name="sizeX"></param>
        /// <param name="sizeY"></param>
        /// <param name="lowerX"></param>
        /// <param name="lowerY"></param>
        /// <param name="upperX"></param>
        /// <param name="upperY"></param>
        /// <param name="interpolationType"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override StreamDataContainer[] ReGrid(StreamDataContainer[] instances, int sizeX, int sizeY, double lowerX, double lowerY, double upperX, double upperY, InterpolationType interpolationType)
        {
            throw new NotImplementedException();
        }
    }
}
