using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_AssociatedResource : IXmlAssist
    {
        CI_Citation Name { get; set; }
        string AssociationType { get; set; }
    }
}
