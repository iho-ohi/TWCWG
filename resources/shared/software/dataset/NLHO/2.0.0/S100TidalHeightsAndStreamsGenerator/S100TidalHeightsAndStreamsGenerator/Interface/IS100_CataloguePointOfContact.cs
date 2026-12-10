using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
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
