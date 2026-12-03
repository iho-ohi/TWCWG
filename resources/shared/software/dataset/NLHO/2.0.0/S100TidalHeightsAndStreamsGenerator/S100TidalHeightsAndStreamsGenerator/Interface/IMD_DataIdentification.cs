using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_DataIdentification : IMD_Identification
    {
        PT_Locale DefaultLocale { get; set; }
        PT_Locale[] OtherLocale { get; set; }
        string EnvironmentDescription { get; set; }
        string SupplementalInformation { get; set; }
    }
}
