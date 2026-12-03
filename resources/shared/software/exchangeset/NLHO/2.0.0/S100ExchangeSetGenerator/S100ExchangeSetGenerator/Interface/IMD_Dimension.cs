using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Interface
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