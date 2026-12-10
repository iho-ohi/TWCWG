using S100ExchangeSetGenerator.Types;

namespace S100ExchangeSetGenerator.Interface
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