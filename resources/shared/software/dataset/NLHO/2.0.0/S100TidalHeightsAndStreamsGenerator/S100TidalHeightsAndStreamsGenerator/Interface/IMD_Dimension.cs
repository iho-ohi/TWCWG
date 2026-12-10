using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_Dimension : IXmlAssist
    {
        MD_DimensionNameTypeCodeEnum DimensionName { get; set; }
        int DimensionSize { get; set; }
        string Resolution { get; set; }
        string DimensionTitle { get; set; }
        string DimensionDescription { get; set; }
    }
}