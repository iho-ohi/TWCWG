using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_DataCoverage : IXmlAssist
    {
        /// <summary>
        ///     Uniquely identifies the coverage
        /// </summary>
        public int? ID { get; set; }

        /// <summary>
        ///     For S100 v4.0.0 compliancy
        /// </summary>
        EX_GeographicBoundingBox? GeographicBoundingBox { get; set; }

        /// <summary>
        ///     A spatial extent where data is provided; and the display scale information for the provided data (S100 v5.0.0)
        /// </summary>
        EX_BoundingPolygon? BoundingPolygon { get; set; }

        /// <summary>
        ///     Specification of the temporal extent of the coverage
        /// </summary>
        S100_TemporalExtent? TemporalExtent { get; set; }

        /// <summary>
        ///     The scale with which the data is optimally displayed
        /// </summary>
        int? OptimumDisplayScale { get; set; }

        /// <summary>
        ///     The maximum scale with which the data is displayed
        /// </summary>
        int? MaximumDisplayScale { get; set; }

        /// <summary>
        ///     The minimum scale with which the data is displayed
        /// </summary>
        int? MinimumDisplayScale { get; set; }

        /// <summary>
        ///     The resolution of gridded or georeferenced data (in metres)
        /// </summary>
        double[] ApproximateGridResolution { get; set; }
    }
}
