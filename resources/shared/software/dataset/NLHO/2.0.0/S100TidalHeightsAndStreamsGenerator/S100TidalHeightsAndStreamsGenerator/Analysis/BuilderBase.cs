using Microsoft.Research.Science.Data;
using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.CoordinateConverters;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Globalization;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public struct VariableDefinition
    {
        public string Name { get; set; }
        public int Rank { get; set; }
        public Type? TypeOfData { get; set; }
    }

    public abstract class BuilderBase : IDisposable
    {
        protected XmlDocument? _templateXmlDocument = null;
        private bool disposedValue;

        #region Properties

        /// <summary>
        ///     Set to true if feature catalogs are used in the exchangeset
        /// </summary>
        public bool ExportFeatureCatalog { get; set; } = true;

        /// <summary>
        ///     Set to true if the MD_Metadata is to be exported
        /// </summary>
        public bool ExportMDMetadata { get; set; } = false;

        /// <summary>
        ///     The character to use for separating values in the input file
        /// </summary>
        public virtual char SeparatorCharacter { get; set; } = '\t';

        /// <summary>
        ///     If set to non-null this property contains the coordinate converter to use
        /// </summary>
        public virtual IConverterBase? CoordinateConverter { get; set; } = null;

        /// <summary>
        ///     InputIsRelativeTimeSeries is set to true if the input data contains -6H > 0 > +6H time series data
        /// </summary>
        public virtual bool InputIsRelativeTimeSeries { get; set; }

        /// <summary>
        ///     if timeseries are relative a reference tidal station is needed to calculate absolute time series
        /// </summary>
        public virtual string ReferenceTidalStation { get; set; } = string.Empty;

        /// <summary>
        ///     An optional field that can be used to specify the starting time using the data template
        /// </summary>
        public virtual DateTime StartTimeDataSeries { get; set; } = DateTime.MinValue;

        /// <summary>
        ///     An optional field that can be used to specify the ending time using the data template
        /// </summary>
        public virtual DateTime EndTimeDataSeries { get; set; } = DateTime.MinValue;

        /// <summary>
        ///     Boundary to filter the dataset on. Null means no boundary
        /// </summary>
        public virtual Geometry? FilterBoundary { get; set; } = null;

        /// <summary>
        ///     Key/value store for meta data
        /// </summary>
        public virtual Dictionary<string, string> MetaDataValues { get; set; } = new Dictionary<string, string>();

        /// <summary>
        ///     For XML data sources. Signals if XML input is valid
        /// </summary>
        public virtual bool IsValidXml { get; } = false;

        /// <summary>
        ///     Is used to enable MSL to LAT reduction
        /// </summary>
        public virtual bool IsMSL { get; set; } = true;

        /// <summary>
        ///     If flow speed units in the CDF file is in knots set this to true. If set to false meters per second is assumed
        /// </summary>
        public virtual bool IsFlowSpeedInKnots { get; set; } = false;

        /// <summary>
        ///     If set to true, all data values are in the end rounded to a significance specified by the S104/S111 standard
        /// </summary>
        public virtual bool Rounding { get; set; } = true;

        /// <summary>
        ///     Returns true if the Builder creates a grid
        /// </summary>
        public abstract bool IsGrid { get; }

        /// <summary>
        ///     Returns true if the Builder creates a regular grid
        /// </summary>
        public abstract bool IsRegular { get; }

        /// <summary>
        ///      Producttype the Builder is creating
        /// </summary>
        public abstract ProductType ProductType { get; }

        /// <summary>
        ///     DataCodingFormat the Builder is creating
        /// </summary>
        public abstract DataCodingFormat DataCodingFormat { get; set; }

        // this only applies actually to XML based tidal stream station builders!
        public string Hp33DataPath { get; set; } = string.Empty;
        public bool UseCenterPoint { get; set; } = false;
        public bool UseNearestTidalStation { get; set; } = false;
        public bool UseInternalTidalStation { get; set; } = true;
        public string CustomReferenceTidalStation { get; set; } = string.Empty;
        public bool UseMultipleTidalStations { get; set; } = false;
        public string XmlTransformFileName { get; set; } = string.Empty;
        public bool WriteDebugGMLFile { get; set; } = false;

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlTemplateName"></param>
        public virtual void Initialize(string xmlTemplateName)
        {
            if (_templateXmlDocument != null)
            {
                var coordinateSystemNode = _templateXmlDocument.SelectSingleNode("//Variables/CoordinateSystem");
                if (coordinateSystemNode != null)
                {
                    CoordinateConverter = GetCoordinateConverter(coordinateSystemNode.InnerText);
                }

                var separatorNode = _templateXmlDocument.SelectSingleNode("//Variables/SeparatorCharacter");
                if (separatorNode != null)
                {
                    SeparatorCharacter = separatorNode.InnerText[0];
                }

                var timeSeriesNode = _templateXmlDocument.SelectSingleNode("//Variables/TimeStamps");
                if (timeSeriesNode != null)
                {
                    InputIsRelativeTimeSeries = timeSeriesNode.InnerText.ToUpper().Equals("RELATIVE");

                    if (InputIsRelativeTimeSeries)
                    {
                        var referenceTidalStationNode = _templateXmlDocument.SelectSingleNode("//Variables/ReferenceTidalStation");
                        if (referenceTidalStationNode != null)
                        {
                            ReferenceTidalStation = referenceTidalStationNode.InnerText;
                        }

                        var startTimeNode = _templateXmlDocument.SelectSingleNode("//Variables/StartTime");
                        if (startTimeNode != null)
                        {
                            var startTimeDataSeriesString = startTimeNode.InnerText;
                            if (!String.IsNullOrEmpty(startTimeDataSeriesString))
                            {
                                StartTimeDataSeries = DateTime.ParseExact(startTimeDataSeriesString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                            }
                        }

                        var endTimeNode = _templateXmlDocument.SelectSingleNode("//Variables/EndTime");
                        if (endTimeNode != null)
                        {
                            var endTimeDataSeriesString = endTimeNode.InnerText;
                            if (!String.IsNullOrEmpty(endTimeDataSeriesString))
                            {
                                EndTimeDataSeries = DateTime.ParseExact(endTimeDataSeriesString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                            }
                        }

                        if (StartTimeDataSeries != DateTime.MinValue)
                        {
                            if (EndTimeDataSeries != DateTime.MinValue)
                            {
                                if (EndTimeDataSeries < StartTimeDataSeries)
                                {
                                    var tempDate = StartTimeDataSeries;
                                    StartTimeDataSeries = EndTimeDataSeries;
                                    EndTimeDataSeries = tempDate;
                                }
                            }
                            else 
                            {
                                EndTimeDataSeries = StartTimeDataSeries.AddDays(1);
                            }
                        }
                        else if (EndTimeDataSeries != DateTime.MinValue)
                        {
                            StartTimeDataSeries = EndTimeDataSeries.AddDays(-1);
                        }

                        var flowSpeedNode = _templateXmlDocument.SelectSingleNode("//Variables/FlowSpeedUnit");
                        if (flowSpeedNode != null)
                        {
                            var flowSpeedString = flowSpeedNode.InnerText;
                            if (!String.IsNullOrEmpty(flowSpeedString))
                            {
                                IsFlowSpeedInKnots = flowSpeedString.ToUpper().Equals("KNOTS");
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inputFileName"></param>
        /// <param name="xmlTemplateName"></param>
        public abstract void Initialize(string inputFileName, string xmlTemplateName);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract object ParseData();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract string[] Requirements();

        /// <summary>
        /// /
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="userDecidedObjectName"></param>
        /// <param name="region"></param>
        /// <param name="producerCode"></param>
        /// <param name="agency"></param>
        /// <param name="comment"></param>
        /// <param name="metadataAttributes"></param>
        /// <returns></returns>
        public abstract bool Process(string basePath, string userDecidedObjectName, string region, string producerCode, string agency, string comment, Dictionary<string, string> metadataAttributes);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract Dictionary<string, string> GetDefaultMetaDataAttributes();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inputFileName"></param>
        /// <returns></returns>
        public virtual VariableDefinition[] GetVariables(string inputFileName)
        {
            var variables = new List<VariableDefinition>();

            if (inputFileName.ToUpper().Contains(".NC") || inputFileName.ToUpper().Contains(".CDF"))
            {
                var cdfData = Microsoft.Research.Science.Data.DataSet.Open(inputFileName, ResourceOpenMode.ReadOnly);
                foreach (Variable variable in cdfData.Variables.Where(v => v != null))
                {
                    variables.Add(new VariableDefinition { Name = variable.Name, Rank = variable.Rank, TypeOfData = variable.TypeOfData });
                }

                cdfData.Dispose();
            }
            else if (inputFileName.ToUpper().Contains(".XML"))
            {
                //TBD
            }
            else if (inputFileName.ToUpper().Contains(".TXT") || inputFileName.ToUpper().Contains(".CSV"))
            {
                string[] lines = File.ReadAllLines(inputFileName);
                if (lines.Length > 0)
                {
                    string[] strippedHeaderLines = lines.Where(q => q.StartsWith('-') || q.StartsWith('+') || q.StartsWith('0')).ToArray();
                    if (strippedHeaderLines.Length > 0)
                    {
                        var splittedLine = strippedHeaderLines[0].Split(SeparatorCharacter, StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < splittedLine.Length; i++)
                        {
                            variables.Add(new VariableDefinition { Name = i.ToString(), Rank = 0, TypeOfData = null });
                        }
                    }
                }
            }

            return variables.ToArray();
        }

        /// <summary>
        ///     To create a version 2.0 document inject dummy signatures. Mind you the datasets won't validate with these values. For that you need to inject the 
        ///     real signatures. 
        /// </summary>
        /// <param name="metadataAttributes"></param>
        /// <returns></returns>
        public virtual Dictionary<string, string> InjectDummySignatures(Dictionary<string, string> metadataAttributes)
        {
            metadataAttributes.AddRange(new Dictionary<string, string>
            {
                { "/ExchangeCatalogue/CertificateContainer[0]/SchemeAdministrator", "IHO" },
                { "/ExchangeCatalogue/CertificateContainer[0]/Certificates[0]/Id", "urn:mrn:iho:AA00:1810" },
                { "/ExchangeCatalogue/CertificateContainer[0]/Certificates[0]/Issuer", "urn:mrn:iho:AA00:1810" },
                { "/ExchangeCatalogue/CertificateContainer[0]/Certificates[0]/Certificate", "MIIE1zCCBHsCCQDie5CcRlrBDzALBglghkgBZQMEAwIwfjELMAkGA1UEBhMCTUMxHTAbBgNVBAgMFFNDSEVNRV9BRE1JTklTVFJBVE9SMTAwLgYDVQQKDCdJbnRlcm5hdGlvbmFsIEh5ZHJvZ3JhcGhpYyBPcmdhbmlzYXRpb24xHjAcBgNVBAMMFXVybjptcm46aWhvOkFBMDA6MTgxMDAeFw0yMzA2MjgxNDE3MTRaFw0zMzA1MDYxNDE3MTRaMHsxCzAJBgNVBAYTAk1DMRowGAYDVQQIDBFJSE9fREFUQV9QUk9EVUNFUjEwMC4GA1UECgwnSW50ZXJuYXRpb25hbCBIeWRyb2dyYXBoaWMgT3JnYW5pc2F0aW9uMR4wHAYDVQQDDBV1cm46bXJuOmlobzpBQTAwOjE4MTAwggNCMIICNQYHKoZIzjgEATCCAigCggEBAITRRda4DLYLrpnvV+4O15QTH8wQXXPfSiuuUNCJcEDbNdkrEytT5uJguFUrejEEO6w8P4ohUEqIQqIHudVOv9ITnsLjRMWiV/HEhzC7g+UYYXWC1e6C1DNWrJIx+UvphVwiVQUAaDY6g61On+5aojUbbtPmQqAClby+FQYNwJod6uZrVzlfYrfkBo5xlTxv6FQazzEycwIRxjtQ+Y1A2G8KFOHOlLfWnGqvNCcy+WOi2QzxGMTtqzddESHMX64ekNKz9xYts+xZFN1cqqjU/xM1coL+Gnks0UzPvvaEzDchcdCnWoYS6TdVR8hz5ZsyND1PGcdtQDGRgRLYDj/rJjkCHQCDYloE6rFiB1D0RU4aOWw+3LEAaXf1Uz9FRlJxAoIBAC/KLT1n/IJUxhhDdxExhNn4AjAUjm3Z1edSzGRNHgwHsV2jHEEs2UQd4Bryw1AoWh9KibFPMCfFT+vopE/y4nIOzYoc8MklYKUf1y2HV9aUyU54R20FJIzgpS8f8xpRs+dz6NWxvQDi++l7l4jArzxq1fJt6LHAEn//9WGh5GH2Av1U2vk3Z5YjhqTlR2D9wlCsNxv4qfZkDVQ/Huj8ql3A0kSNQNq0mn6KoP3hnQX6VusYyIXEbAem+l9bsxnYITGiBPsdcDR7yXS5VVAMZpgYLuE3jgaspVzgBldEhsm3XHr0D+7mqN/Ic8XYBYoUss7GUT0/rIbg+QRSP2atAGYDggEFAAKCAQBc4oX2/IrdsEmoFyun2IuC5PvBssE8aHZ5JUBnPZGTCQLZ5h+jQc3CaSdEEKPMhHQVecBy38zR8890x73C0qJ8F8uLMF2+9M3rhVtijHjtMg/cLSmfkV+KV2jFEhfbGqKEMbx7eHBoEqI94julaHLxCvGOsJQXdX03qpUUayRnEUB6bFTdNnF7rIDAck0fZZyPT0lgO1hsTw/mDSUadpQ9khPw1MpH08a2I+gYK5FXJgrbyAECwF4pBt+QF3rNJrj4Z+8vFyN3BNRUibokQ7bOao1QKyNx4NiGyVs5ALapK1wqkxim/1rvA2wK7G+DkR+go/DU0umvygdm163PZumpMAsGCWCGSAFlAwQDAgNJADBGAiEAlw5RHrImboTAoUUuO3OYzxH9gj2jaBW/WFoC8LEUNYUCIQDlWbC9y+5wvFych4Z6IXSLkWSl3r/cMhwoBpvmzV9dzg==" },
                { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/CertificateRef", "NLHO" },
                { "/ExchangeCatalogue/CatalogueDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Certificate", "302C021433796C6647CC1C55A67DC72FA7C6E157A6594B2B02145D3768B44F3A6ABA11A77178B738AD3B6A0DE344" },
                { "/ExchangeCatalogue/DatasetDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/CertificateRef", "NLHO" },
                { "/ExchangeCatalogue/DatasetDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Certificate", "302C021433796C6647CC1C55A67DC72FA7C6E157A6594B2B02145D3768B44F3A6ABA11A77178B738AD3B6A0DE344" },
                { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/CertificateRef", "NLHO" },
                { "/ExchangeCatalogue/SupportFileDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Certificate", "302C021433796C6647CC1C55A67DC72FA7C6E157A6594B2B02145D3768B44F3A6ABA11A77178B738AD3B6A0DE344" }
            });

            return metadataAttributes;
        }

        /// <summary>
        ///     This method should be converted to factory pattern. For now since there's only one situation that needs a coordinate converter this is done by the builder but this should
        ///     be changed in an architectural sound solution. 
        /// </summary>
        /// <param name="coordinateSystem"></param>
        /// <returns></returns>
        private static IConverterBase? GetCoordinateConverter(string coordinateSystem)
        {
            switch (coordinateSystem.ToUpper())
            {
                case "ETRS89 / UTM ZONE 31N":
                    return new ETRS89Zone31NConverter();
            }

            return null;
        }

        /// <summary>
        ///     Default meta data for each builder
        /// </summary>
        /// <param name="metadataAttributes"></param>
        /// <param name="geometry"></param>
        /// <returns></returns>
        protected static Dictionary<string, string> InjectBoundingBoxInMetaDataAttributes(Dictionary<string, string> metadataAttributes, Geometry geometry)
        {
            double minLon = geometry.Coordinates.Min(p => p.X);
            double maxLon = geometry.Coordinates.Max(p => p.X);
            double minLat = geometry.Coordinates.Min(p => p.Y);
            double maxLat = geometry.Coordinates.Max(p => p.Y);

            if (!metadataAttributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/WestBoundLongitude"))
            {
                metadataAttributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/WestBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/EastBoundLongitude"))
            {
                metadataAttributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/EastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/SouthBoundLatitude"))
            {
                metadataAttributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/SouthBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/NorthBoundLatitude"))
            {
                metadataAttributes.Add("/MD_Metadata/IdentificationInformation[0]/Extent[0]/EX_GeographicBoundingBox/NorthBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[0]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[0]", minLat.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[1]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[1]", maxLat.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[2]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[2]", maxLat.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[3]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[3]", minLat.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[4]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Latitude[4]", minLat.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[0]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[0]", minLon.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[1]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[1]", minLon.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[2]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[2]", maxLon.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[3]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[3]", maxLon.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[4]"))
            {
                metadataAttributes.Add("/ExchangeCatalogue/DatasetDiscoveryMetadata/DataCoverage[0]/BoundingPolygon/Longitude[4]", minLon.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/westBoundLongitude"))
            {
                metadataAttributes.Add("/westBoundLongitude", minLon.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/eastBoundLongitude"))
            {
                metadataAttributes.Add("/eastBoundLongitude", maxLon.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/southBoundLatitude"))
            {
                metadataAttributes.Add("/southBoundLatitude", minLat.ToString(new CultureInfo("en-US")));
            }

            if (!metadataAttributes.ContainsKey("/northBoundLatitude"))
            {
                metadataAttributes.Add("/northBoundLatitude", maxLat.ToString(new CultureInfo("en-US")));
            }

            return metadataAttributes;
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
                    //foreach (var cdfData in _cdfDataList)
                    //{
                    //    cdfData?.Dispose();
                    //}
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~BuilderBase()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
