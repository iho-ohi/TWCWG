using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ICdfStreamImporterBase : IStreamImporterBase
    {
        XmlDocument? CdfTemplateXmlDocument { get; set; }
    }
}