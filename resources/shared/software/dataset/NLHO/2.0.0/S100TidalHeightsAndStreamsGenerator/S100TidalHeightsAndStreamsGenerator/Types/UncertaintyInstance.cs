using PureHDF;
using System.Runtime.InteropServices;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public struct UncertaintyInstance
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 35)]
        [H5Name("name")]
        public string name;
        [H5Name("value")]
        public double value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public UncertaintyInstance(string name, double value)
        {
            this.name = name;
            this.value = value;
        }
    }
}
