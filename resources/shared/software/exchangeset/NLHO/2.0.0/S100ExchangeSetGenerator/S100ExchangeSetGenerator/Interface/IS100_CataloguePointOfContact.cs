using S100ExchangeSetGenerator.Types;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IS100_CataloguePointOfContact : IXmlAssist
    {
        /// <summary>
        ///     The organization distributing this exchange catalogue
        /// </summary>
        string Organization { get; set; }

        /// <summary>
        ///     The phone number of the organization
        /// </summary>
        CI_Telephone? Phone { get; set; }

        /// <summary>
        ///     The address of the organization
        /// </summary>
        CI_Address? Address { get; set; }
    }
}
