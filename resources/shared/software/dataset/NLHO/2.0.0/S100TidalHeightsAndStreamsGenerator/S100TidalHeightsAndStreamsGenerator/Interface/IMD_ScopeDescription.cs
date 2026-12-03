namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_ScopeDescription : IXmlAssist
    {
        string Attributes { get; set; }
        string Features { get; set; }
        string FeatureInstances { get; set; }
        string AttributeInstances { get; set; }
        string Dataset { get; set; }
        string Other { get; set; }
    }
}