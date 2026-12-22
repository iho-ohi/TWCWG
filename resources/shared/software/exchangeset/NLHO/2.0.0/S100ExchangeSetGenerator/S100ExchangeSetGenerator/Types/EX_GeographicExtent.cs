using S100ExchangeSetGenerator.Interface;

namespace S100ExchangeSetGenerator.Types
{
    public abstract class EX_GeographicExtent : XmlAssist, IEX_GeographicExtent
    {
        /// <summary>
        ///     
        /// </summary>
        public bool? ExtentTypeCode { get; set; }
    }
}
