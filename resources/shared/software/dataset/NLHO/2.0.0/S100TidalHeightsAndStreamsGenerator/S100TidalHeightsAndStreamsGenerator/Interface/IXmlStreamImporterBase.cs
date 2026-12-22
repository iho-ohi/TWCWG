using S100TidalHeightsAndStreamsGenerator.Importers;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IXmlStreamImporterBase : IStreamImporterBase
    {
        bool IsValidXml { get; }
    }
}