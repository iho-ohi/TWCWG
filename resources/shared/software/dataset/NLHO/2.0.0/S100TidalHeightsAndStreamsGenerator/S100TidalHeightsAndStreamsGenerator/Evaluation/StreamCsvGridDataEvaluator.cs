using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    public class StreamCsvGridDataEvaluator : CsvDataEvaluatorBase
    {
        private readonly BuilderBase[] streamGridDataBuilderBaseObjects =
            new BuilderBase[]
            {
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
        /// <param name="fileName"></param>
        /// <param name="xmlTemplateName"></param>
        /// <param name="createRegularGrid"></param>
        /// <param name="envelopeGeometry"></param>
        /// <returns></returns>
        public override BuilderBase? RetrieveBuilder(string fileName, string xmlTemplateName = "", bool createRegularGrid = true, Geometry? envelopeGeometry = null)
        {

            foreach (BuilderBase streamGridDataBuilderBase in streamGridDataBuilderBaseObjects)
            {
                var requirements = streamGridDataBuilderBase.Requirements();
                var relativeTimeSeries = streamGridDataBuilderBase.InputIsRelativeTimeSeries;

                if ((requirements[0] == "type:csv" || requirements[0] == "type:csv,cdf" || requirements[0] == "type:xml,csv,cdf") && requirements[3] == "subtype:streamgrid" && requirements[1].Contains("input:") && requirements[2].Contains("output:"))
                {
                    try
                    {
                        string inputGridRegularity = requirements[1].Replace("input:", "");
                        string outputGridRegularity = requirements[2].Replace("output:", "");
                        string subType = requirements[3].Replace("subtype:", "");
                        string timeSeries = requirements[4].Replace("timeseries:", "");

                        if (((timeSeries == "absolute" && !relativeTimeSeries) || (timeSeries == "relative" && relativeTimeSeries)) &&
                            ((outputGridRegularity == "regular" && createRegularGrid) || (outputGridRegularity == "irregular" && !createRegularGrid)))
                        {
                            if (inputGridRegularity == "regular")
                            {
                                // does not yet exist!
                            }
                            else if (inputGridRegularity == "irregular")
                            {
                                // does not yet exist!
                            }
                            else if (inputGridRegularity == "linear")
                            {
                                if (envelopeGeometry != null && streamGridDataBuilderBase != null)
                                {
                                    streamGridDataBuilderBase.FilterBoundary = envelopeGeometry;
                                }
                                return streamGridDataBuilderBase;
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // ignore the error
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
