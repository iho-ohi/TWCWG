using Microsoft.Research.Science.Data;
using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    public class LinearStreamCdfDataEvaluator : EvaluatorBase
    {
        private readonly BuilderBase[] linearDataBuilderBaseObjects =
            new BuilderBase[]
            {
                new NiozLinearStreamDataBuilder()
            };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string fileName, string xmlTemplateName)
        {
            foreach (var builder in linearDataBuilderBaseObjects)
            {
                builder.Initialize(fileName, xmlTemplateName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public virtual BuilderBase? RetrieveBuilder(string fileName, string xmlTemplateName = "")
        {
            foreach (BuilderBase linearDataBuilderBase in linearDataBuilderBaseObjects)
            {
                var requirements = linearDataBuilderBase.Requirements();
                if (requirements[0] == "type:cdf" && requirements[3] == "subtype:streamlinear" && requirements[1].Contains("input:") && requirements[2].Contains("output:"))
                {
                    var dataSet = Microsoft.Research.Science.Data.DataSet.Open(fileName, ResourceOpenMode.ReadOnly);
                    try
                    {
                        string[] variables = requirements.Where(q => q.Contains("var:")).Select(q => q.Replace("var:", "")).ToArray();
                        bool allVariableExist = true;
                        foreach (var variable in variables)
                        {
                            if (!dataSet.Variables.Contains(variable))
                            {
                                allVariableExist = false;
                            }
                        }

                        if (allVariableExist)
                        {
                            string inputGridRegularity = requirements[1].Replace("input:", "");
                            string outputGridRegularity = requirements[2].Replace("output:", "");
                            if (inputGridRegularity == "linear" && outputGridRegularity == "linear")
                            {
                                if (String.IsNullOrEmpty(xmlTemplateName))
                                {
                                    xmlTemplateName = $"{inputGridRegularity}_{outputGridRegularity}.xml";
                                }

                                var templateXmlDocument = new XmlDocument();
                                if (xmlTemplateName.Contains(':'))
                                {
                                    templateXmlDocument.Load(xmlTemplateName);
                                }
                                else
                                {
                                    templateXmlDocument.Load($@"NetCDF_Config\{xmlTemplateName}");
                                }

                                var reader = new NetCDFReader();

                                var northDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "northData", "dimensions");
                                if (northDataDimensions != reader.Rank(dataSet, templateXmlDocument, "northData"))
                                {
                                    return default;
                                }

                                var eastDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "eastData", "dimensions");
                                if (eastDataDimensions != reader.Rank(dataSet, templateXmlDocument, "eastData"))
                                {
                                    return default;
                                }

                                var longitudeDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "longitudeData", "dimensions");
                                if (longitudeDataDimensions != reader.Rank(dataSet, templateXmlDocument, "longitudeData"))
                                {
                                    return default;
                                }

                                var latitudeDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "latitudeData", "dimensions");
                                if (latitudeDataDimensions != reader.Rank(dataSet, templateXmlDocument, "latitudeData"))
                                {
                                    return default;
                                }

                                var timeDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "timeData", "dimensions");
                                if (timeDataDimensions != reader.Rank(dataSet, templateXmlDocument, "timeData"))
                                {
                                    return default;
                                }

                                var dayDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "dayData", "dimensions");
                                if (dayDataDimensions != reader.Rank(dataSet, templateXmlDocument, "dayData"))
                                {
                                    return default;
                                }

                                var northData = reader.Read<Single[,,]>(dataSet, templateXmlDocument, "northData");
                                var eastData = reader.Read<Single[,,]>(dataSet, templateXmlDocument, "eastData");
                                var longitudeData = reader.Read<Single[,]>(dataSet, templateXmlDocument, "longitudeData");
                                var latitudeData = reader.Read<Single[,]>(dataSet, templateXmlDocument, "latitudeData");
                                var timeData = reader.Read<Int64[,]>(dataSet, templateXmlDocument, "timeData");
                                var dayData = reader.Read<Int64[,]>(dataSet, templateXmlDocument, "dayData");

                                if (northData != null && eastData != null && longitudeData != null && latitudeData != null && timeData != null && dayData != null &&
                                    northData.Rank == northDataDimensions &&
                                    eastData.Rank == eastDataDimensions &&
                                    longitudeData.Rank == longitudeDataDimensions &&
                                    latitudeData.Rank == latitudeDataDimensions &&
                                    timeData.Rank == timeDataDimensions && 
                                    dayData.Rank == dayDataDimensions)
                                {
                                    return linearDataBuilderBase;
                                }
                            }
                        }
                    }
                    catch(Exception)
                    {
                        // ignore the error
                    }
                    finally
                    {
                        dataSet.Dispose();
                    }
                }
            }

            return default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="productType"></param>
        /// <param name="dataCodingFormat"></param>
        /// <param name="createRegularGrid"></param>
        /// <param name="createGrid"></param>
        /// <param name="envelopeGeometry"></param>
        /// <param name="relativeTimeSeries"></param>
        /// <returns></returns>
        public override BuilderBase? RetrieveBuilder(string fileName, Enumerations.ProductType productType, Enumerations.DataCodingFormat dataCodingFormat, bool createRegularGrid = true, bool createGrid = false, Geometry? envelopeGeometry = null, string xmlTemplateName = "")
        {
            BuilderBase? builder = null;
            var builders = linearDataBuilderBaseObjects.Where(b => b.ProductType == productType && b.DataCodingFormat == dataCodingFormat && b.IsGrid == createGrid && b.IsRegular == createRegularGrid).ToArray();
            if (builders.Length == 1)
            {
                builder = builders[0];
                if (envelopeGeometry != null && builder != null)
                {
                    builder.FilterBoundary = envelopeGeometry;
                }
                return builder;
            }
            else
            {
                return RetrieveBuilder(fileName, xmlTemplateName);
            }
        }
    }
}
