using PureHDF;
using System.Runtime.InteropServices;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public struct SurfaceCurrentWithTimeInstance
    {
        [H5Name("surfaceCurrentSpeed")]
        public float speed;

        [H5Name("surfaceCurrentDirection")]
        public float direction;

        [H5Name("surfaceCurrentTime")]
        public string timestamp;

        /// <summary>
        ///     
        /// </summary>
        /// <param name="height"></param>
        /// <param name="trend"></param>
        /// <param name="direction"></param>
        public SurfaceCurrentWithTimeInstance(float speed, float direction, string timestamp)
        {
            this.speed = speed;
            this.direction = direction;
            this.timestamp = timestamp;
        }
    }
}
