using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Analysis;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    public abstract class CsvDataEvaluatorBase : EvaluatorBase
    {
        public abstract BuilderBase? RetrieveBuilder(string fileName, string xmlTemplateName = "", bool createRegularGrid = true, Geometry? envelopeGeometry = null);
    }
}
