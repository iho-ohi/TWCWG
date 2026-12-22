using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    /// <summary>
    ///     No builder currently exists that supports this scenario. For future expansion!
    /// </summary>
    public class WaterLevelXmlEvaluator : XmlDataEvaluatorBase
    {
        public override void Initialize(string fileName, string xmlTemplateName)
        {
            throw new NotImplementedException();
        }

        public override BuilderBase? RetrieveBuilder(string fileName, bool? createRegularGrid)
        {
            throw new NotImplementedException();
        }

        public override BuilderBase? RetrieveBuilder(string fileName, Enumerations.ProductType productType, Enumerations.DataCodingFormat dataCodingFormat, bool createRegularGrid = true, bool createGrid = true, Geometry? envelopeGeometry = null, string xmlTemplateName = "")
        {
            throw new NotImplementedException();
        }
    }
}
