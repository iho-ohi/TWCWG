using Microsoft.Research.Science.Data;
using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Data;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Data;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    public class WaterLevelCdfDataEvaluator : CdfDataEvaluatorBase
    {
        private readonly BuilderBase[] waterLevelGridDataBuilderBaseObjects = 
            new BuilderBase[]
            {
                new NonRegularToNonRegularGrid2DWaterLevelDataBuilder(),
                new NonRegularToRegularGrid2DWaterLevelDataBuilder(),
                new RegularToRegularGrid2DWaterLevelDataBuilder(),
                new RegularGrid1DWaterLevelDataBuilder(),
                new RelativeRegularGrid1DWaterLevelDataBuilder()
            };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string fileName, string xmlTemplateName)
        {
            foreach(BuilderBase builder in waterLevelGridDataBuilderBaseObjects)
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
        /// <param name="envelopeGeometry"></param>
        /// <param name="xmlTemplateName"></param>
        /// <param name="createRegularGrid">DCF2 means regular grid (true), DCF3 means irregular grid (false)</param>
        public override BuilderBase? RetrieveBuilder(string fileName, string xmlTemplateName = "", bool createRegularGrid = true, Geometry? envelopeGeometry = null)
        {
            foreach (BuilderBase waterLevelDataBuilderBase in waterLevelGridDataBuilderBaseObjects)
            {
                var requirements = waterLevelDataBuilderBase.Requirements();
                var relativeTimeSeries = waterLevelDataBuilderBase.InputIsRelativeTimeSeries;

                if (requirements[0] == "type:cdf" && requirements[3] == "subtype:waterlevelgrid" && requirements[1].Contains("input:") && requirements[2].Contains("output:"))
                {
                    var dataSet = Microsoft.Research.Science.Data.DataSet.Open(fileName, ResourceOpenMode.ReadOnly);
                    try
                    {
                        string[] variables = requirements.Where(q => q.Contains("var:")).Select(q => q.Replace("var:", "")).ToArray();
                        if (variables.Length > 0)
                        {
                            // first test if necessary variables exists in the dataset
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

                                // if variables exist, test if output regularity matches with the builder its properties and if it can create the specified regularity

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

                                    var sepDataDimensions = GetTemplateAttributeValue<int>(templateXmlDocument, "sepData", "dimensions");
                                    var sepDataRank = reader.Rank(dataSet, templateXmlDocument, "sepData");

                                    // if regularity  matches check if the array ranks matches the ranks the builder needs. A conversion XML file exists for this to map deviant filenames to the name the builder uses

                                    if (xDataDimensions == xDataRank &&
                                        yDataDimensions == yDataRank &&
                                        sepDataDimensions == sepDataRank)
                                    {
                                        if (xDataRank == 1 && yDataRank == 1 && sepDataRank == 2 && requirements[1] == "input:linear")
                                        {
                                            if (envelopeGeometry != null && waterLevelDataBuilderBase != null)
                                            {
                                                waterLevelDataBuilderBase.FilterBoundary = envelopeGeometry;
                                            }
                                            return waterLevelDataBuilderBase; // linear grid is always regular and has a limited set of dimensions
                                        }

                                        // now check if the input regularity matches that of what the builder needs. It checks the input file and sees if a regular or non reguluar matrix is present in the input file

                                        if (sepDataDimensions > 0)
                                        {
                                            bool matrixIsIrregular = false;
                                            if (inputGridRegularity == "irregular")
                                            {
                                                // if the specified input regularity is irregular see if this is indeed the case in the input file

                                                var xData = reader.Read<double[,]>(dataSet, templateXmlDocument, "xData");
                                                var yData = reader.Read<double[,]>(dataSet, templateXmlDocument, "yData");
                                                var xDataMissingValue = reader.MissingValue<double>(dataSet, templateXmlDocument, "xData");
                                                var yDataMissingValue = reader.MissingValue<double>(dataSet, templateXmlDocument, "yData");

                                                if (xData != null && yData != null &&
                                                    xData.Rank == xDataDimensions &&
                                                    yData.Rank == yDataDimensions &&
                                                    xData.GetLength(1) > 0 &&
                                                    yData.GetLength(0) > 0)
                                                {
                                                    var xDiff = -1.0;
                                                    var yDiff = -1.0;
                                                    for (int y = 1; y < yData.GetLength(0); y++) // latitudes
                                                    {
                                                        for (int x = 1; x < xData.GetLength(1); x++) // longitudes
                                                        {
                                                            if (!xData[y, x].AboutEquals(xDataMissingValue) && !xData[y, x - 1].AboutEquals(xDataMissingValue) &&
                                                                !yData[y, x].AboutEquals(yDataMissingValue) && !yData[y - 1, x].AboutEquals(yDataMissingValue))
                                                            {
                                                                if ((xDiff != -1.0 && yDiff != -1.0) &&
                                                                    (xDiff != xData[y, x] - xData[y, x - 1]) || (yDiff != yData[y, x] - yData[y - 1, x]))
                                                                {
                                                                    matrixIsIrregular = true;
                                                                    break;
                                                                }

                                                                xDiff = xData[y, x] - xData[y, x - 1];
                                                                yDiff = yData[y, x] - yData[y - 1, x];
                                                            }
                                                        }

                                                        if (matrixIsIrregular)
                                                        {
                                                            break;
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    throw new InvalidOperationException("Input data is in the wrong format.");
                                                }
                                            }
                                            else if (inputGridRegularity == "regular")
                                            {
                                                // if the specified input regularity is regular see if this is indeed the case in the input file

                                                var xData = reader.Read<double[]>(dataSet, templateXmlDocument, "xData");
                                                var yData = reader.Read<double[]>(dataSet, templateXmlDocument, "yData");

                                                if (xData != null && yData != null &&
                                                    xData.Rank == xDataDimensions &&
                                                    yData.Rank == yDataDimensions &&
                                                    xData.Length > 0 &&
                                                    yData.Length > 0)
                                                {
                                                    var xDiff = -1.0;
                                                    var yDiff = -1.0;

                                                    for (int y = 1; y < yData.Length; y++) // latitudes
                                                    {
                                                        if (yDiff != -1.0 && Math.Round(yDiff, 10) != Math.Round(yData[y] - yData[y - 1], 10))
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
                                                            if (xDiff != -1.0 && Math.Round(xDiff, 10) != Math.Round(xData[x] - xData[x - 1], 10))
                                                            {
                                                                matrixIsIrregular = true;
                                                                break;
                                                            }

                                                            xDiff = xData[x] - xData[x - 1];
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    throw new InvalidOperationException("Input data is in the wrong format."); // just
                                                }
                                            }

                                            if (((inputGridRegularity == "irregular" && matrixIsIrregular) || (inputGridRegularity == "regular" && !matrixIsIrregular)) &&
                                                ((outputGridRegularity == "irregular" && !createRegularGrid) || (outputGridRegularity == "regular" && createRegularGrid)))
                                            {
                                                // now if the input file matches the specification return the specific builder

                                                if (envelopeGeometry != null && waterLevelDataBuilderBase != null)
                                                {
                                                    waterLevelDataBuilderBase.FilterBoundary = envelopeGeometry;
                                                }
                                                return waterLevelDataBuilderBase;
                                            }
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
        public override BuilderBase? RetrieveBuilder(string fileName, Enumerations.ProductType productType, Enumerations.DataCodingFormat dataCodingFormat, bool createRegularGrid = true, bool createGrid = true, Geometry? envelopeGeometry = null, string xmlTemplateName = "")
        {
            BuilderBase? builder = null;
            var builders = waterLevelGridDataBuilderBaseObjects.Where(b => b.ProductType == productType && b.DataCodingFormat == dataCodingFormat && b.IsGrid == createGrid && b.IsRegular == createRegularGrid).ToArray();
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
