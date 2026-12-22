using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_Identification : IXmlAssist
    {
        CI_Citation Citation { get; set; }
        string Abstract { get; set; }
        string Purpose { get; set; }
        string[] Credit { get; set; }
        string[] Status { get; set; }
        CI_Responsibility[] PointOfContact { get; set; }
        string[] SpatialRepresentationType { get; set; }
        MD_Resolution[] SpatialResolution { get; set; }
        TM_Duration[] TemporalResolution { get; set; }
        string[] TopicCategory { get; set; }
        EX_Extent[] Extent { get; set; }
        MD_Usage[] ResourceSpecificUsage { get; set; }

        MD_AssociatedResource[] AssociatedResource { get; set; }
        MD_Identifier ProcessingLevel { get; set; }
    }
}
