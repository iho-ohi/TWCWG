using S100TidalHeightsAndStreamsGenerator.Interface;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Importers
{
    public abstract class StreamImporterBase : IStreamImporterBase
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual float NO_DATA { get; set; } = -9999f;

        /// <summary>
        /// 
        /// </summary>
        public double X_MULT_FACTOR { get; set; } = 1.0; // for condensing the resulting grid at x dimension

        /// <summary>
        /// 
        /// </summary>
        public double Y_MULT_FACTOR { get; set; } = 1.0; // for condensing the resulting grid at y dimension

        /// <summary>
        ///     Key/value store for meta data
        /// </summary>
        public Dictionary<string, string> MetaDataValues { get; set; } = new Dictionary<string, string>();

        /// <summary>
        ///     If set to non-null this property contains the coordinate converter to use
        /// </summary>
        public virtual IConverterBase? CoordinateConverter { get; set; } = null;

        /// <summary>
        /// 
        /// </summary>
        public virtual string Hp33DataPath { get; set; } = string.Empty;

        /// <summary>
        ///     If flow speed units in the CDF file is in knots set this to true. If set to false meters per second is assumed
        /// </summary>
        public virtual bool IsFlowSpeedInKnots { get; set; } = false;

        /// <summary>
        ///     InputIsRelativeTimeSeries is set to true if the input data contains -6H > 0 > +6H time series data
        /// </summary>
        public virtual bool InputIsRelativeTimeSeries { get; set; }

        /// <summary>
        ///     An optional field that can be used to specify the starting time using the data template
        /// </summary>
        public virtual DateTime StartTimeDataSeries { get; set; } = DateTime.MinValue;

        /// <summary>
        ///     An optional field that can be used to specify the ending time using the data template
        /// </summary>
        public virtual DateTime EndTimeDataSeries { get; set; } = DateTime.MinValue;

        /// <summary>
        ///     if timeseries are relative a reference tidal station is needed to calculate absolute time series
        /// </summary>
        public virtual string ReferenceTidalStation { get; set; } = string.Empty;

        /// <summary>
        ///     Is set to true if the import process needs to generate a GML data set for debugging purposes
        /// </summary>
        public bool WriteDebugGMLFile { get; set; } = false;

        public abstract bool AddFile(string fileName);
        public abstract void Dispose();
        public abstract StreamDataContainer[] ParseData();
    }
}
