using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IStreamImporterBase : IDisposable
    {
        float NO_DATA { get; set; }
        double X_MULT_FACTOR { get; set; }
        double Y_MULT_FACTOR { get; set; }
        Dictionary<string, string> MetaDataValues { get; set; }
        IConverterBase? CoordinateConverter { get; set; }
        string Hp33DataPath { get; set; }
        string ReferenceTidalStation { get; set; }
        bool InputIsRelativeTimeSeries { get; set; }
        bool IsFlowSpeedInKnots { get; set; }
        DateTime StartTimeDataSeries { get; set; }
        DateTime EndTimeDataSeries { get; set; }
        bool WriteDebugGMLFile { get; set; }

        bool AddFile(string fileName);
        StreamDataContainer[] ParseData();
    }
}