using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    /// <summary>
    ///     No builder currently exists that supports this scenario. For future expansion!
    /// </summary>
    public class WaterLevelCsvEvaluator : CsvDataEvaluatorBase
    {
        public override void Initialize(string fileName, string xmlTemplateName)
        {
            throw new NotImplementedException();
        }

        public override BuilderBase? RetrieveBuilder(string fileName, string xmlTemplateName = "", bool createRegularGrid = true, Geometry? envelopeGeometry = null)
        {
            throw new NotImplementedException();
        }

        public override BuilderBase? RetrieveBuilder(string fileName, Enumerations.ProductType productType, Enumerations.DataCodingFormat dataCodingFormat, bool createRegularGrid = true, bool createGrid = true, Geometry? envelopeGeometry = null, string xmlTemplateName = "")
        {
            throw new NotImplementedException();
        }
    }
}
