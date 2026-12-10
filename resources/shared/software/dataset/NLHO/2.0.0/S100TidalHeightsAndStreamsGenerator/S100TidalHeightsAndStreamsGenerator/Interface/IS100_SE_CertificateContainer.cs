using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_SE_CertificateContainer : IXmlAssist
    {
        /// <summary>
        ///     The identity of the Scheme Administrator is container in the "id" attribute of the schemeAdministrator element. The scheme Administrator certificate is NOT included in the catalogue metadata as it is independently verified by the implementing system
        /// </summary>
        string SchemeAdministrator { get; set; }

        /// <summary>
        ///     Conforms to the X.509 encoding. Contains a digitally signed identifier of an entity
        /// </summary>
        S100_SE_Certificate[] Certificates { get; set; }
    }
}
