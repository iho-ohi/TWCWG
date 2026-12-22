using S100TidalHeightsAndStreamsGenerator.Interface;
using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public abstract class WaterLevelDataBuilderBase : BuilderBase
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual IWaterLevelImporterBase? DataImporter { get; set; } = null;

        /// <summary>
        ///     If set to non-null this property contains the coordinate converter to use
        /// </summary>
        public override IConverterBase? CoordinateConverter { get; set; } = null;

        /// <summary>
        ///     Analysis phase that at the very least generates the internal grids. 
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public abstract WaterLevelDataContainer[] Analyze(WaterLevelDataContainer[] instances);

        /// <summary>
        ///     Method regrids the input datagrids based on a target-x and -y size and interpolation type
        /// </summary>
        /// <param name="instances"></param>
        /// <param name="sizeX"></param>
        /// <param name="sizeY"></param>
        /// <param name="interpolationType"></param>
        /// <returns></returns>
        public abstract WaterLevelDataContainer[] ReGrid(WaterLevelDataContainer[] instances, int sizeX, int sizeY, double lowerX, double lowerY, double upperX, double upperY, InterpolationType interpolationType);

        /// <summary>
        ///     Round data to 1 digit rounding
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public abstract WaterLevelDataContainer[] RoundValues(WaterLevelDataContainer[] instances);        
    }
}
