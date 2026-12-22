using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Exceptions;
using S100ExchangeSetGenerator.Interface;
using S100ExchangeSetGenerator.MetaData;
using S100ExchangeSetGenerator.Types;
using System;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using static S100ExchangeSetGenerator.Types.Enumerations;
using static System.Net.WebRequestMethods;

namespace S100ExchangeSetGenerator.Generators
{
    public class S102ExchangeSetGenerator : GeneratorBase
    {
        private short _numInstances;

        /// <summary>
        ///     DataCodingFormat to use in the S-102 product. Each DCF has a different handling.
        /// </summary>
        public Enumerations.DataCodingFormatEnum? DataCodingFormat { get; set; } = DataCodingFormatEnum.regularGrid;

        public S102ExchangeSetGenerator()
        {
            XmlNamespaces = new Dictionary<string, string>()
            {
                { "cit http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/cit/2.0"},
                { "gco http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gco/1.0"},
                { "gcx http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gcx/1.0"},
                { "gmd http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gmd/1.0"},
                { "mcc http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mcc/1.0"},
                { "mco http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mco/1.0"},
                { "mdb http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mdb/2.0"},
                { "mds http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mds/2.0"},
                { "mri http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mri/1.0"},
                { "gex http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gex/1.0"},
                { "lan http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/lan/1.0"},
                { "dqm http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/dqm/1.0"},
                { "mdq http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mdq/1.0"},
                { "mmi http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mmi/1.0"},
                { "XC http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/xc/5.2" },
                { "S100XC http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/xc/5.2" },
                { "S100SE http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/se/5.2" },
                { "gml http://www.w3.org/2000/xmlns/", "http://www.opengis.net/gml/3.2" },
                { "xlink http://www.w3.org/2000/xmlns/", "http://www.w3.org/1999/xlink" },
                { "xsi http://www.w3.org/2000/xmlns/", "http://www.w3.org/2001/XMLSchema-instance" }
            };

            Name = "Bathymetric Surface";
            Standard = "S-102";
            Version = "3.0.0";
            VersionDate = DateTime.ParseExact("2024-12-27", "yyyy-MM-dd", new CultureInfo("en-US"));
            Number = "215";

            MetadataBuilder = new ExchangesetMetadataBuilder()
            {
                BasePath = BasePath,
                RootFolderName = "S100_ROOT",
                SubFolderName = Standard,
                ProducerCode = string.Empty,
                Standard = Standard,
                StandardName = Name,
                ExportFeatureCatalog = ExportFeatureCatalog,
                ExchangeCatalogue = new S102_ExchangeCatalogue()
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataFile"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="refreshOnlyDatasetDictionaryMetadata"></param>
        /// <param name="dataSetDiscoveryIndex"></param>
        /// <param name="catalogDiscoveryIndex"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="PropertyNullException"></exception>
        protected override Dictionary<string, string> InsertProductSpecificAttributes(string dataFile, Dictionary<string, string> attributesDictionary, bool refreshOnlyDatasetDictionaryMetadata = false, short dataSetDiscoveryIndex = 0, short catalogDiscoveryIndex = 0)
        {
            if (attributesDictionary is null)
            {
                throw new ArgumentNullException(nameof(attributesDictionary));
            }

            if (MetadataBuilder == null)
            {
                throw new PropertyNullException(nameof(MetadataBuilder));
            }

            attributesDictionary = base.InsertProductSpecificAttributes(dataFile, attributesDictionary, refreshOnlyDatasetDictionaryMetadata, dataSetDiscoveryIndex, catalogDiscoveryIndex);

            if (!String.IsNullOrEmpty(dataFile))
            {
                var boundary = Hdf5Parser.GetBoundingBoxFromFile(dataFile);

                double minLon = boundary.minLon;
                double maxLon = boundary.maxLon;
                double minLat = boundary.minLat;
                double maxLat = boundary.maxLat;
                var fileName = dataFile.StringAfter(@"\");
                var fileNameNoExt = fileName.StringBefore(".", false);

                if (MetadataBuilder.WriteMetaDataFiles)
                {
                    if (!minLon.AboutEquals(-1.0))
                    {
                        if (!attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/WestBoundLongitude"))
                        {
                            attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/WestBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
                        }
                        else
                        {
                            attributesDictionary["/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/WestBoundLongitude"] = minLon.ToString(new CultureInfo("en-US"));
                        }
                    }

                    if (!maxLon.AboutEquals(-1.0))
                    {
                        if (!attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/EastBoundLongitude"))
                        {
                            attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/EastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
                        }
                        else
                        {
                            attributesDictionary["/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/EastBoundLongitude"] = maxLon.ToString(new CultureInfo("en-US"));
                        }
                    }

                    if (!minLat.AboutEquals(-1.0))
                    {
                        if (!attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/SouthBoundLatitude"))
                        {
                            attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/SouthBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
                        }
                        else
                        {
                            attributesDictionary["/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/SouthBoundLatitude"] = minLat.ToString(new CultureInfo("en-US"));
                        }
                    }

                    if (!maxLat.AboutEquals(-1.0))
                    {
                        if (!attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/NorthBoundLatitude"))
                        {
                            attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/NorthBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
                        }
                        else
                        {
                            attributesDictionary["/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/NorthBoundLatitude"] = maxLat.ToString(new CultureInfo("en-US"));
                        }
                    }

                    if (attributesDictionary.ContainsKey("/metadata"))
                    {
                        attributesDictionary.Remove("/metadata");
                    }
                    attributesDictionary.Add("/metadata", $"MD_{fileNameNoExt}.XML");

                    if (attributesDictionary.ContainsKey("/MD_Metadata/MetadataIdentifier/Code"))
                    {
                        attributesDictionary.Remove("/MD_Metadata/MetadataIdentifier/Code");
                    }
                    attributesDictionary.Add("/MD_Metadata/MetadataIdentifier/Code", $"{fileNameNoExt}");

                    if (attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/FileName"))
                    {
                        attributesDictionary.Remove("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/FileName");
                    }
                    attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/FileName", fileName);

                    if (attributesDictionary.ContainsKey("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/Title"))
                    {
                        attributesDictionary.Remove("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/Title");
                    }
                    attributesDictionary.Add("/MD_Metadata/IdentificationInformation[0]/AssociatedResource[0]/Name/Title", fileName);

                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/SupportFileDiscoveryMetadata[0]/FileName"))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/SupportFileDiscoveryMetadata[0]/FileName");
                    }
                    attributesDictionary.Add($"/ExchangeCatalogue/SupportFileDiscoveryMetadata[0]/FileName", $"file:/{MetadataBuilder.Standard}/{MetadataBuilder.SupportFolderName}/{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}/MD_{fileNameNoExt}.XML");
                }
                else
                {
                    if (attributesDictionary.ContainsKey("/metadata"))
                    {
                        attributesDictionary.Remove("/metadata");
                    }
                    attributesDictionary.Add("/metadata", "");
                }

                // ExchangeCatalogue/DatasetDiscoveryMetadata
                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage/OptimumDisplayScale"))
                {
                    var optimumDisplayScale = attributesDictionary["/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage/OptimumDisplayScale"];
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage/OptimumDisplayScale");
                    if (!attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/OptimumDisplayScale"))
                    {
                        attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/OptimumDisplayScale", optimumDisplayScale);
                    }
                    else
                    {
                        attributesDictionary[$"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/OptimumDisplayScale"] = optimumDisplayScale;
                    }
                }

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage/MinimumDisplayScale"))
                {
                    var minimumDisplayScale = attributesDictionary["/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage/MinimumDisplayScale"];
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage/MinimumDisplayScale");
                    if (!attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/MinimumDisplayScale"))
                    {
                        attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/MinimumDisplayScale", minimumDisplayScale);
                    }
                    else
                    {
                        attributesDictionary[$"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/MinimumDisplayScale"] = minimumDisplayScale;
                    }
                }

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage/MaximumDisplayScale"))
                {
                    var maximumDisplayScale = attributesDictionary["/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage/MaximumDisplayScale"];
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage/MaximumDisplayScale");
                    if (!attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/MaximumDisplayScale"))
                    {
                        attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/MaximumDisplayScale", maximumDisplayScale);
                    }
                    else
                    {
                        attributesDictionary[$"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/MaximumDisplayScale"] = maximumDisplayScale;
                    }
                }

                if (!minLat.AboutEquals(-1.0))
                {
                    if (!attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/SouthBoundLatitude"))
                    {
                        attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/SouthBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
                    }
                    else
                    {
                        attributesDictionary[$"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/SouthBoundLatitude"] = minLat.ToString(new CultureInfo("en-US"));
                    }
                }

                if (!maxLat.AboutEquals(-1.0))
                {
                    if (!attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/NorthBoundLatitude"))
                    {
                        attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/NorthBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
                    }
                    else
                    {
                        attributesDictionary[$"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/NorthBoundLatitude"] = maxLat.ToString(new CultureInfo("en-US"));
                    }
                }

                if (!minLon.AboutEquals(-1.0))
                {
                    if (!attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/WestBoundLongitude"))
                    {
                        attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/WestBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
                    }
                    else
                    {
                        attributesDictionary[$"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/WestBoundLongitude"] = minLon.ToString(new CultureInfo("en-US"));
                    }
                }

                if (!maxLon.AboutEquals(-1.0))
                {
                    if (!attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/EastBoundLongitude"))
                    {
                        attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/EastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
                    }
                    else
                    {
                        attributesDictionary[$"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/BoundingBox/EastBoundLongitude"] = maxLon.ToString(new CultureInfo("en-US"));
                    }
                }

                if (!attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/BoundingPolygon/PosList"))
                {
                    var posListString = $"{minLat} {minLon} {maxLat} {minLon} {maxLat} {maxLon} {minLat} {maxLon} {minLat} {minLon}";
                    attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DataCoverage[0]/BoundingPolygon/PosList", posListString);
                }

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Name");
                }
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Name"))
                {
                    attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Name");
                }
                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Name", Name);

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Version");
                }
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Version"))
                {
                    attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Version");
                }
                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Version", Version.Contains('.') ? Version : Version + ".0");

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Date");
                }
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Date"))
                {
                    attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Date");
                }
                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/ProductIdentifier");
                }
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/ProductIdentifier"))
                {
                    attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/ProductIdentifier");
                }
                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/ProductIdentifier", Standard);

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Number"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProductSpecification/Number");
                }
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Number"))
                {
                    attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Number");
                }
                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProductSpecification/Number", Number);

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/FileName"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/FileName");
                }
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/FileName"))
                {
                    attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/FileName");
                }
                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/FileName", $"file:/{MetadataBuilder.Standard}/{MetadataBuilder.DataFolderName}/{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}/{fileName}");

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/IssueDate"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/IssueDate");
                }

                DateTime issueDate = DateTime.MinValue;
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/IssueDate"))
                {
                    var issueDateString = attributesDictionary[$"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/IssueDate"];
                    if (DateTime.TryParse(issueDateString, CultureInfo.InvariantCulture, out issueDate))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/IssueDate");
                    }
                }

                if (issueDate == DateTime.MinValue)
                {
                    issueDate = Hdf5Parser.GetCreationDateTimeFromFile(dataFile);
                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/IssueDate"))
                    {
                        var issueDateString = attributesDictionary[$"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/IssueDate"];
                        issueDate = DateTime.ParseExact(issueDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/IssueDate");
                    }

                    if (issueDate == DateTime.MinValue)
                    {
                        issueDate = DateTime.Now;
                    }

                    attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/IssueDate", issueDate.ToString("yyyy-MM-dd"));
                }

                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/IssueDate", issueDate.ToString("yyyy-MM-dd"));

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/FilePath"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/FilePath");
                }
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/FilePath"))
                {
                    attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/FilePath");
                }
                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/FilePath", @$"{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}");

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DatasetID"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/DatasetID");
                }

                var version = Version.Replace(".", ":");
                if (version.Split(":", StringSplitOptions.RemoveEmptyEntries).Length == 2)
                {
                    version += ":0";
                }
                var datasetId = $"urn:mrn:iho:{Standard.Replace("-", "").ToLower()}:{version}:{ProducerCode.PadRight(4, char.Parse("0"))}:{Region.ToLower().Replace(" ", "_")}:" + DateTime.Now.ToString("yyyyMMddTHHmmssZ");
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DatasetID"))
                {
                    attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DatasetID");
                }
                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/DatasetID", datasetId);

                if (attributesDictionary.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProducerCode"))
                {
                    attributesDictionary.Remove("/ExchangeCatalogue/DatasetDiscoveryMetadata/ProducerCode");
                }
                if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProducerCode"))
                {
                    attributesDictionary.Remove($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProducerCode");
                }
                attributesDictionary.Add($"/ExchangeCatalogue/DatasetDiscoveryMetadata[{dataSetDiscoveryIndex}]/ProducerCode", ProducerCode.PadRight(4, char.Parse("0")));

                if (!refreshOnlyDatasetDictionaryMetadata)
                {
                    string identifier = string.Empty;
                    string identifierDate = string.Empty;
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/Identifier/Identifier"))
                    {
                        identifier = attributesDictionary["/ExchangeCatalogue/Identifier/Identifier"]?.Trim() ?? "";
                        if (String.IsNullOrEmpty(identifier))
                        {
                            attributesDictionary.Remove("/ExchangeCatalogue/Identifier/Identifier");
                        }
                    }

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/Identifier/Date"))
                    {
                        identifierDate = attributesDictionary["/ExchangeCatalogue/Identifier/Date"] ?? string.Empty;

                        if (String.IsNullOrEmpty(identifier))
                        {
                            attributesDictionary.Remove("/ExchangeCatalogue/Identifier/Date");
                        }
                    }

                    if (String.IsNullOrEmpty(identifier))
                    {
                        if (_numInstances == 1)
                        {
                            attributesDictionary.Add("/ExchangeCatalogue/Identifier/Identifier", $"{fileNameNoExt}");
                        }
                        else
                        {
                            attributesDictionary.Add("/ExchangeCatalogue/Identifier/Identifier", $"{fileNameNoExt}+{(_numInstances - 1).ToString("00")}");
                        }

                        if (String.IsNullOrEmpty(identifierDate))
                        {
                            identifierDate = DateTime.Now.ToString("yyyy-MM-dd");
                        }
                        attributesDictionary.Add("/ExchangeCatalogue/Identifier/Date", identifierDate);
                    }

                    // ExchangeCatalogue/ProductSpecification
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Name"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/Name");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Name", Name);

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Version"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/Version");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Version", Version.Contains('.') ? Version : Version + ".0");

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Date"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/Date");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/ProductIdentifier"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/ProductIdentifier");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/ProductIdentifier", Standard);

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/ProductSpecification/Number"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/ProductSpecification/Number");
                    }
                    attributesDictionary.Add("/ExchangeCatalogue/ProductSpecification/Number", Number);

                    // ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification
                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Name");
                    }
                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Name"))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Name");
                    }
                    attributesDictionary.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Name", Name);

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Version");
                    }
                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Version"))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Version");
                    }
                    attributesDictionary.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Version", Version.Contains('.') ? Version : Version + ".0");

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Date");
                    }
                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Date"))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Date");
                    }
                    attributesDictionary.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Date", VersionDate.ToString("yyyy-MM-dd"));

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/ProductIdentifier");
                    }
                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/ProductIdentifier"))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/ProductIdentifier");
                    }
                    attributesDictionary.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/ProductIdentifier", Standard);

                    if (attributesDictionary.ContainsKey("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number"))
                    {
                        attributesDictionary.Remove("/ExchangeCatalogue/CatalogueDiscoveryMetadata/ProductSpecification/Number");
                    }
                    if (attributesDictionary.ContainsKey($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Number"))
                    {
                        attributesDictionary.Remove($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Number");
                    }
                    attributesDictionary.Add($"/ExchangeCatalogue/CatalogueDiscoveryMetadata[{catalogDiscoveryIndex}]/ProductSpecification/Number", Number);
                }
            }

            return attributesDictionary;
        }

        /// <summary>
        ///     Based on the collection of .00x datafiles and the predefined collection of attributes, generate an exchange set with the correct data folder structure and CATALOG.XML file
        /// </summary>
        /// <param name="dataFiles">.00x data files</param>
        /// <param name="attributes">predefined collection of attributes</param>
        /// <returns>true if succesful</returns>
        public override bool Generate(string[] dataFiles, Dictionary<string, string> attributes)
        {
            if (MetadataBuilder == null)
            {
                throw new PropertyNullException(nameof(MetadataBuilder));
            }

            if (dataFiles.Length > 0)
            {
                if (dataFiles.Length == 1 && dataFiles[0].ToUpper().EndsWith(".XML"))
                {
                    // this is an exchangeset. Read the datafiles from the exchangeset 
                    var path = dataFiles[0].Replace(@"\" + dataFiles[0].LastPart(@"\"), "");
                    var document = XDocument.Load(dataFiles[0]);
                    XNamespace xc = "http://www.iho.int/s100/xc/5.2";
                    IEnumerable<string?> fileNames = document.Descendants(xc + "S100_DatasetDiscoveryMetadata")
                        .Select(m => (string)m.Element(xc + "fileName"));

                    if (fileNames.Any())
                    {
                        var dataFilesList = new List<string>();
                        foreach (string fileName in fileNames.Where(s => !String.IsNullOrEmpty(s)))
                        {
                            dataFilesList.Add(path + fileName.Replace("file:", "").Replace("/", @"\"));
                        }

                        dataFiles = [.. dataFilesList];
                    }
                }

                _numInstances = (short)dataFiles.Length;
                CreateFolderStructure();
                MetadataBuilder.Reset(); // clear the loaded DatasetDiscoveryMetadata, SupportFileDiscoveryMetadata and CatalogueDiscoveryMetadata

                attributes = InsertProductSpecificAttributes(dataFiles[0], attributes); // first product attribute value injection
                attributes = MetadataBuilder.AddFeatureCatalogueAttributes(attributes); // add feature catalog attributes
                attributes = MetadataBuilder.AddSupportFileAttributes(attributes); // add necessary support file attributes

                short i = 0;
                foreach (string dataFile in dataFiles)
                {
                    if (System.IO.File.Exists(dataFile))
                    {
                        attributes = InsertProductSpecificAttributes(dataFile, attributes, true, i);  // inject data file specific attributes
                        MetadataBuilder.ParseAttributes(attributes); // and parse the data into the CATALOG.XML its object structure

                        var fileName = dataFile.LastPart(@"\");
                        var fullFileName =
                            @$"{(String.IsNullOrEmpty(BasePath) ? "" : BasePath)}{MetadataBuilder.RootFolderName}\{MetadataBuilder.SubFolderName}\{MetadataBuilder.DataFolderName}\{MetadataBuilder.ProducerCode.PadRight(4, char.Parse("0"))}\{fileName}";

                        System.IO.File.Copy(dataFile, fullFileName);
                        i++;
                    }
                }

                // and finally save the metadata to XML files
                MetadataBuilder.SaveMetadata(
                    XmlNamespaces,
                    "http://www.iho.int/s100/xc/5.2 https://schemas.s100dev.net/schemas/S100/5.2.0/S100Catalog/20240415/S100_ExchangeCatalogue.xsd",
                    "http://standards.iso.org/iso/19115/-3/mds/2.0 https://standards.iso.org/iso/19115/-3/mds/2.0/mds.xsd");

                return true;
            }

            return false;
        }

        /// <summary>
        ///     Resets all data structures 
        /// </summary>
        public override void Reset()
        {
            MetadataBuilder?.Reset();
        }

        /// <summary>
        ///     Load the specified exchangeset in the Xml Document
        /// </summary>
        /// <param name="fileName">full path and name of the exchangeset</param>
        /// <returns>XmlDocument</returns>
        public override IS100_ExchangeCatalogue? LoadFromExchangeSet(string fileName)
        {
            if (MetadataBuilder != null && MetadataBuilder.ExchangeCatalogue != null)
            {
                XmlDocument document = new();
                document.Load(fileName);

                var nsMgr = new XmlNamespaceManager(document.NameTable);
                if (document.DocumentElement != null)
                {
                    foreach (XmlAttribute attr in document.DocumentElement.Attributes)
                    {
                        if (attr.Name == "xmlns" || attr.Name.StartsWith("xmlns:"))
                        {
                            nsMgr.AddNamespace(attr.Name, attr.Value);
                        }
                    }
                }
                NamespaceManager = nsMgr;

                var reader = new XmlNodeReader(document);
                MetadataBuilder.ExchangeCatalogue.ReadXml(reader);

                return MetadataBuilder.ExchangeCatalogue;
            }

            return null;
        }

        /// <summary>
        ///     Returns true if the data file is valid to be handled by this ExchangesetGenerator
        /// </summary>
        /// <param name="dataFile"></param>
        /// <returns>Returns true if the data file is valid</returns>
        public override bool IsValidDataFile(string dataFile)
        {
            if (dataFile.ToUpper().Trim().Contains(".H5") || dataFile.ToUpper().Trim().Contains(".HDF5"))
            {
                return Hdf5Parser.IsLoadableFile(dataFile);
            }

            return false;
        }
    }
}
