namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ICI_Series : IXmlAssist
    {
        string Name { get; set; }
        string IssueIdentification { get; set; }
        string Page { get; set; }
    }
}