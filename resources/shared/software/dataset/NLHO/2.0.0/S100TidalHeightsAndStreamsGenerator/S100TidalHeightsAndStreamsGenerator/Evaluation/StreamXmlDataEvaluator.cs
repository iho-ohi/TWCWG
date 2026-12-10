using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    public class StreamXmlDataEvaluator : XmlDataEvaluatorBase
    {
        private readonly BuilderBase[] streamXmlDataBaseObjects =
            new BuilderBase[]
            {
                new HP33TidalStreamsStationDataBuilder(),
                new RdamTimeSeriesPreparedStationDataBuilder(),
                new RegularToRegularGrid2DStreamDataBuilder()
            };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string fileName, string xmlTemplateName)
        {
            if (!String.IsNullOrEmpty(fileName))
            {
                foreach (var builder in streamXmlDataBaseObjects)
                {
                    builder.Initialize(fileName, "");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public override BuilderBase? RetrieveBuilder(string fileName, bool? createRegularGrid)
        {
            foreach (BuilderBase builder in streamXmlDataBaseObjects)
            {
                var requirements = builder.Requirements();
                if (requirements[0].BeginsWith("type:xml") && requirements[1].Contains("input:"))
                {
                    if (builder.IsValidXml)
                    {
                        if (requirements[3] == "subtype:station_stream")
                        {
                            if (createRegularGrid == null && requirements[2] == "output:station")
                            {
                                return builder;
                            }
                        }
                        else if (requirements[3] == "subtype:streamgrid")
                        {
                            if (createRegularGrid == true && requirements[2] == "output:regular")
                            {
                                return builder;
                            }
                        }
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
        /// <returns></returns>
        public override BuilderBase? RetrieveBuilder(string fileName, Enumerations.ProductType productType, Enumerations.DataCodingFormat dataCodingFormat, bool createRegularGrid = true, bool createGrid = true, Geometry? envelopeGeometry = null, string xmlTemplateName = "")
        {
            foreach (var builder in streamXmlDataBaseObjects)
            {
                if (builder.ProductType == productType && builder.DataCodingFormat == dataCodingFormat && builder.IsGrid == createGrid && builder.IsRegular == createRegularGrid)
                {
                    return builder;
                }
            }

            return default;
        }
    }
}
