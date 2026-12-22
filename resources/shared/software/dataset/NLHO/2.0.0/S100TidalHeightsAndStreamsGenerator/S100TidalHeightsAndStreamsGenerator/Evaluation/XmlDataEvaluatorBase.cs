using S100TidalHeightsAndStreamsGenerator.Analysis;

namespace S100TidalHeightsAndStreamsGenerator.Evaluation
{
    public abstract class XmlDataEvaluatorBase : EvaluatorBase
    {
        public abstract BuilderBase? RetrieveBuilder(string fileName, bool? createRegularGrid);
    }
}
