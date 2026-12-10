namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    /// <summary>
    ///     This class type refers to datasets that have u and v components with a linear represenetation. There may be two dimensions but there's only one dimension 
    ///     describing the stream information. The other dimension descibes the time series
    /// </summary>
    public abstract class LinearCdfStreamImporterBase : CdfStreamImporterBase
    {
    }
}
