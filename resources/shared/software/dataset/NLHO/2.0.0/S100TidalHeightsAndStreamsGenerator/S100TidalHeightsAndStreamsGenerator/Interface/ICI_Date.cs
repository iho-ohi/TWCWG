namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ICI_Date : IXmlAssist
    {
        DateTime Date { get; set; }
        string DateType { get; set; }
    }
}
