using S100TidalHeightsAndStreamsGenerator.Interface;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public abstract class EX_GeographicExtent : XmlAssist, IEX_GeographicExtent
    {
        /// <summary>
        ///     
        /// </summary>
        public bool? ExtentTypeCode { get; set; }
    }
}
