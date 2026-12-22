namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ICI_Address :IXmlAssist
    {
        string[] DeliveryPoint { get; set; }
        string City { get; set; }
        string AdministrativeArea { get; set; }
        string PostalCode { get; set; }
        string Country { get; set; }
        string[] ElectronicMailAddress { get; set; }
    }
}
