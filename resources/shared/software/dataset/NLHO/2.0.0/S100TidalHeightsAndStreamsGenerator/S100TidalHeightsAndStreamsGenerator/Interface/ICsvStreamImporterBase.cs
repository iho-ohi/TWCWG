using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ICsvStreamImporterBase : IStreamImporterBase
    {
        XmlDocument? CsvTemplateXmlDocument { get; set; }
        char SeparatorCharacter { get; set; }
    }
}