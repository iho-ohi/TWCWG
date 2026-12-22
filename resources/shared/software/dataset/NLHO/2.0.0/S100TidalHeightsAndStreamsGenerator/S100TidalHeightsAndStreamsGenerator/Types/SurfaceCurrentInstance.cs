using PureHDF;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public struct SurfaceCurrentInstance
    {
        [H5Name("surfaceCurrentSpeed")]
        public float speed;

        [H5Name("surfaceCurrentDirection")]
        public float direction;

        /// <summary>
        ///     
        /// </summary>
        /// <param name="height"></param>
        /// <param name="trend"></param>
        public SurfaceCurrentInstance(float speed, float direction)
        {
            this.speed = speed;
            this.direction = direction;
        }
    }
}
