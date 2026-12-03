using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ICI_Contact : IXmlAssist
    {
        CI_Telephone[] Phone { get; set; }
        CI_Address[] Address { get; set; }
        CI_OnlineResource[] OnlineResource { get; set; }
        string[] HoursOfService { get; set; }
        string ContactInstructions { get; set; }
        string ContactType { get; set; }
    }
}