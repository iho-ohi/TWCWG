using Microsoft.Research.Science.Data;
using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    public class StreamCdfGridDataEvaluator : CdfDataEvaluatorBase
    {
        private readonly BuilderBase[] streamGridDataBuilderBaseObjects =
            new BuilderBase[]
            {
                new NonRegularToNonRegularGrid2DStreamDataBuilder(),
                new NonRegularToRegularGrid2DStreamDataBuilder(),
                new RegularToRegularGrid2DStreamDataBuilder(),
                new RegularGrid1DStreamDataBuilder(),
                new RelativeRegularGrid1DStreamDataBuilder()
            };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string fileName, string xmlTemplateName)
        {
            foreach (var builder in streamGridDataBuilderBaseObjects)
            {
                if (xmlTemplateName.Contains(':'))
                {
                    builder.Initialize(fileName, xmlTemplateName);
                }
                else
                {
                    builder.Initialize(fileName, xmlTemplateName.ToUpper().Contains(".XML") ? xmlTemplateName : $"{xmlTemplateName}.xml");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName">name of the input CDF file</param>
        /// <param name="createRegularGrid">DCF2 means regular grid (true), DCF3 means irregular grid (false)</param>
        /// <param name="xmlTemplateName"></param>
        /// <param name="envelopeGeometry"></param>
        /// <returns></returns>
        public override BuilderBase? RetrieveBuilder(string fileName, string xmlTemplateName = "", bool createRegularGrid = true, Geometry? envelopeGeometry = null)
        {
            foreach (BuilderBase streamGridDataBuilderBase in streamGridDataBuilderBaseObjects)
            {
                var requirements = streamGridDataBuilderBase.Requirements();
                var relativeTimeSeries = streamGridDataBuilderBase.InputIsRelativeTimeSeries;

                if ((requirements[0] == "type:cdf" || requirements[0] == "type:csv,cdf" || requirements[0] == "type:xml,cdf" || requirements[0] == "type:xml,csv,cdf") && requirements[3] == "subtype:streamgrid" && requirements[1].Contains("input:") && requirements[2].Contains("output:"))
                {
                    var dataSet = Microsoft.Research.Science.Data.DataSet.Open(fileName, ResourceOpenMode.ReadOnly);
                    try
                    {
                        string[] variables = requirements.Where(q => q.Contains("var:")).Select(q => q.Replace("var:", "")).ToArray();

                        bool allVariablesExist = true;
                        if (allVariablesExist)
                        {
                            foreach (string variable in variables)
                            {
                                if (!dataSet.Variables.Contains(variable))
                                {
                                    allVariablesExist = false;
                                    break;
                                }
                            }
                        }

                        if (allVariablesExist)
                        {
                            string inputGridRegularity = requirements[1].Replace("input:", "");
                            string outputGridRegularity = requirements[2].Replace("output:", "");
                            string subType = requirements[3].Replace("subtype:", "");
                            string timeSeries = requirements[4].Replace("timeseries:", "");

                            if (((timeSeries == "absolute" && !relativeTimeSeries) || (timeSeries == "relative" && relativeTimeSeries)) && 
                                ((outputGridRegularity == "regular" && createRegularGrid) || (outputGridRegularity == "irregular" && !createRegularGrid)))
                            {
                                if (String.IsNullOrEmpty(xmlTemplateName))
                                {
                                    xmlTemplateName = $"{subType}_{inputGridRegularity}_{outputGridRegularity}.xml";
                                }

                                var templateXmlDocument = new XmlDocument();
                                if (xmlTemplateName.Contains(':'))
                                {
                                    templateXmlDocument.Load(xmlTemplateName);
                                }
                                else
                                {
                                    templateXmlDocument.Load($@"NetCDF_Config\{(xmlTemplateName.ToUpper().Contains(".XML") ? xmlTemplateName : $"{xmlTemplateName}.xml")}");
                                }

                                var reader = new NetCDFReader();

                                var xDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "xData", "dimensions");
                                var xDataRank = reader.Rank(dataSet, templateXmlDocument, "xData");

                                var yDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "yData", "dimensions");
                                var yDataRank = reader.Rank(dataSet, templateXmlDocument, "yData");

                                var timeDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "timeData", "dimensions");
                                var timeDataRank = reader.Rank(dataSet, templateXmlDocument, "timeData");

                                var veluDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "veluData", "dimensions");
                                var veluDataRank = reader.Rank(dataSet, templateXmlDocument, "veluData");

                                var velvDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "velvData", "dimensions");
                                var velvDataRank = reader.Rank(dataSet, templateXmlDocument, "velvData");
                                
                                if (xDataDimensions == xDataRank &&
                                    yDataDimensions == yDataRank &&
                                    timeDataDimensions == timeDataRank &&
                                    veluDataDimensions == veluDataRank &&
                                    velvDataDimensions == velvDataRank)
                                {
                                    if (xDataRank == 1 && yDataRank == 1 && velvDataRank == 2 && veluDataRank == 2 && requirements[1] == "input:linear")
                                    {
                                        if (envelopeGeometry != null && streamGridDataBuilderBase != null)
                                        {
                                            streamGridDataBuilderBase.FilterBoundary = envelopeGeometry;
                                        }
                                        return streamGridDataBuilderBase; // linear input is always assumed regular and has a limited set of dimensions
                                    }

                                    if (velvDataDimensions > 0 && veluDataDimensions > 0)
                                    {
                                        bool matrixIsIrregular = false;
                                        if (inputGridRegularity == "irregular")
                                        {
                                            var xData = reader.Read<double[,]>(dataSet, templateXmlDocument, "xData");
                                            var yData = reader.Read<double[,]>(dataSet, templateXmlDocument, "yData");

                                            if (xData != null && yData != null &&
                                                xData.Rank == xDataDimensions &&
                                                yData.Rank == yDataDimensions &&
                                                xData.Length > 0 &&
                                                yData.Length > 0 &&
                                                xData.Length == yData.Length)
                                            {
                                                var xDiff = -1.0;
                                                var yDiff = -1.0;
                                                for (int y = 1; y < yData.GetLength(0); y++) // latitudes
                                                {
                                                    for (int x = 1; x < yData.GetLength(1); x++) // longitudes
                                                    {
                                                        if ((!xDiff.AboutEquals(-1.0) && !yDiff.AboutEquals(-1.0)) &&
                                                            (!xDiff.AboutEquals(xData[y, x] - xData[y, x - 1]) || !yDiff.AboutEquals(yData[y, x] - yData[y - 1, x])))
                                                        {
                                                            matrixIsIrregular = true;
                                                            break;
                                                        }

                                                        xDiff = xData[y, x] - xData[y, x - 1];
                                                        yDiff = yData[y, x] - yData[y - 1, x];
                                                    }

                                                    if (matrixIsIrregular)
                                                    {
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                        else if (inputGridRegularity == "regular")
                                        {
                                            var xData = reader.Read<double[]>(dataSet, templateXmlDocument, "xData");
                                            var yData = reader.Read<double[]>(dataSet, templateXmlDocument, "yData");
                                            var timeData = reader.Read<double[]>(dataSet, templateXmlDocument, "timeData");
                                            var velvData = reader.Read<Single[,,]>(dataSet, templateXmlDocument, "velvData");
                                            var veluData = reader.Read<Single[,,]>(dataSet, templateXmlDocument, "veluData");

                                            if (xData != null && yData != null && timeData != null && veluData != null && velvData != null &&
                                                xData.Rank == xDataDimensions &&
                                                yData.Rank == yDataDimensions &&
                                                timeData.Rank == timeDataDimensions &&
                                                veluData.Rank == veluDataDimensions &&
                                                velvData.Rank == velvDataDimensions &&
                                                xData.Length > 0 &&
                                                yData.Length > 0 &&
                                                xData.Length == yData.Length)
                                            {
                                                var xDiff = -1.0;
                                                var yDiff = -1.0;

                                                for (int y = 1; y < yData.Length; y++) // latitudes
                                                {
                                                    if (!yDiff.AboutEquals(-1.0) && !yDiff.AboutEquals(yData[y] - yData[y - 1]))
                                                    {
                                                        matrixIsIrregular = true;
                                                        break;
                                                    }

                                                    yDiff = yData[y] - yData[y - 1];
                                                }

                                                if (!matrixIsIrregular)
                                                {
                                                    for (int x = 1; x < xData.Length; x++) // longitudes
                                                    {
                                                        if (!xDiff.AboutEquals(-1.0) && !xDiff.AboutEquals(xData[x] - xData[x - 1]))
                                                        {
                                                            matrixIsIrregular = true;
                                                            break;
                                                        }

                                                        xDiff = xData[x] - xData[x - 1];
                                                    }
                                                }
                                            }
                                        }
                                        else if (inputGridRegularity == "linear")
                                        {
                                            var xData = reader.Read<double[]>(dataSet, templateXmlDocument, "xData");
                                            var yData = reader.Read<double[]>(dataSet, templateXmlDocument, "yData");
                                            var timeData = reader.Read<double[]>(dataSet, templateXmlDocument, "timeData");
                                            var velvData = reader.Read<Single[,]>(dataSet, templateXmlDocument, "velvData");
                                            var veluData = reader.Read<Single[,]>(dataSet, templateXmlDocument, "veluData");

                                            // an exception is thrown if the data format is invalid!
                                        }

                                        if (((inputGridRegularity == "irregular" && matrixIsIrregular) || (inputGridRegularity == "regular" && !matrixIsIrregular)) &&
                                            ((outputGridRegularity == "irregular" && !createRegularGrid) || (outputGridRegularity == "regular" && createRegularGrid)))
                                        {
                                            if (envelopeGeometry != null && streamGridDataBuilderBase != null)
                                            {
                                                streamGridDataBuilderBase.FilterBoundary = envelopeGeometry;
                                            }
                                            return streamGridDataBuilderBase;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception)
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
        /// <param name="xmlTemplateName"></param>
        /// <returns></returns>
        public override BuilderBase? RetrieveBuilder(string fileName, Enumerations.ProductType productType, Enumerations.DataCodingFormat dataCodingFormat, bool createRegularGrid = true, bool createGrid = false, Geometry? envelopeGeometry = null, string xmlTemplateName = "")
        {
            BuilderBase? builder = null;
            var builders = streamGridDataBuilderBaseObjects.Where(b => b.ProductType == productType && b.DataCodingFormat == dataCodingFormat && b.IsGrid == createGrid && b.IsRegular == createRegularGrid).ToArray();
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
                return RetrieveBuilder(fileName, xmlTemplateName, createRegularGrid, envelopeGeometry);
            }
        }
    }
}
