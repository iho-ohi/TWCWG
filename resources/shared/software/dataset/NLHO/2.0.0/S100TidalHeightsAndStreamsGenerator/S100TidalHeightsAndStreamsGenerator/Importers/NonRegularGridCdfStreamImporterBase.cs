namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    /// <summary>
    ///     This class type refers to data sets that have u and v components with three dimensions. Only two dimensions contain the stream information while the 
    ///     other contains the time dimension. The two dimension descibe a grid of geographic information that represent locations in an irregular fashion.
    /// </summary>
    public abstract class NonRegularGridCdfStreamImporterBase : CdfStreamImporterBase
    {
    }
}
