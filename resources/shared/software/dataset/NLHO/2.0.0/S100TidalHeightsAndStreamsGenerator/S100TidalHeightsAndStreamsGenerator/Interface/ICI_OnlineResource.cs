using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ICI_OnlineResource : IXmlAssist
    {
        string Linkage { get; set; }
        string Protocol { get; set; }
        string ApplicationProfile { get; set; }
        string Name { get; set; }
        string Description { get; set; }
        CI_OnlineFunctionCodeEnum? Function { get; set; }
        string ProtocolRequest { get; set; }
    }
}
