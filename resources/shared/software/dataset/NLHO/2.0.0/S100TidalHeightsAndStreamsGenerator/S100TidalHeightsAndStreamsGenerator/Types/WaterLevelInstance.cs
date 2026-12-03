using PureHDF;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public struct WaterLevelInstance
    {
        [H5Name("waterLevelHeight")]
        public float height;

        [H5Name("waterLevelTrend")]
        public WaterLevelTrend trend;

        [H5Name("uncertainty")]
        public float uncertainty;

        /// <summary>
        ///     
        /// </summary>
        /// <param name="height"></param>
        /// <param name="trend"></param>
        public WaterLevelInstance(float height, WaterLevelTrend trend, float uncertainty)
        {
            this.height = height;
            this.trend = trend;
            this.uncertainty = uncertainty;
        }
    }
}
