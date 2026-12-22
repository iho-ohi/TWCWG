using PureHDF;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public struct GeometryValueInstance
    {
        [H5Name("longitude")]
        public double longitude;
        [H5Name("latitude")]
        public double latitude;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public GeometryValueInstance(double longitude, double latitude)
        {
            this.longitude = longitude;
            this.latitude = latitude;
        }
    }
}
