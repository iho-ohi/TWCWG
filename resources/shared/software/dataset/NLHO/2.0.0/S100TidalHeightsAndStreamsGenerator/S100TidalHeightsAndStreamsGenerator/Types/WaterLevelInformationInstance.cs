using PureHDF;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public struct WaterLevelInformationInstance
    {
        [H5Name("code")]
        public string code;

        [H5Name("name")]
        public string name;

        [H5Name("uom.name")]
        public string uomName;

        [H5Name("fillValue")]
        public string fillValue;

        [H5Name("datatype")]
        public string datatype;

        [H5Name("lower")]
        public string lower;

        [H5Name("upper")]
        public string upper;

        [H5Name("closure")]
        public string closure;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="name"></param>
        /// <param name="uomName"></param>
        /// <param name="fillValue"></param>
        /// <param name="dataType"></param>
        /// <param name="lower"></param>
        /// <param name="upper"></param>
        /// <param name="closure"></param>
        public WaterLevelInformationInstance(string code, string name, string uomName, string fillValue, string dataType, string lower, string upper, string closure)
        {
            this.code = code;
            this.name = name;
            this.uomName = uomName;
            this.fillValue = fillValue;
            this.datatype = dataType;
            this.lower = lower;
            this.upper = upper;
            this.closure = closure;
        }
    }
}
