using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IWaterLevelImporterBase : IDisposable
    {
        float NO_DATA { get; set; }
        double X_MULT_FACTOR { get; set; }
        double Y_MULT_FACTOR { get; set; }
        bool InputIsRelativeTimeSeries { get; set; }
        DateTime StartTimeDataSeries { get; set; }
        DateTime EndTimeDataSeries { get; set; }
        bool WriteDebugGMLFile { get; set; }
        Dictionary<string, string> MetaDataValues { get; set; }
        IConverterBase? CoordinateConverter { get; set; }

        bool AddFile(string fileName);
        WaterLevelDataContainer[] ParseData();
    }
}