using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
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
