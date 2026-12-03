using S100ExchangeSetGenerator.Types;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IMD_BrowseGraphic : IXmlAssist
    {
        string FileName { get; set; }
        string FileDescription { get; set; }
        string FileType { get; set; }
        MD_Constraints[] ImageConstraints { get; set; }
        CI_OnlineResource? Linkage { get; set; }
    }
}
