using System.Xml.Serialization;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IXmlAssist : IXmlSerializable
    {
        /// <summary>
        ///     Set to true if feature catalogs are used in the exchangeset
        /// </summary>
        bool ExportFeatureCatalog { get; set; }

        /// <summary>
        ///     Is set to true if the final initialization of the object has completed
        /// </summary>
        bool IsInitialized { get; set; }

        /// <summary>
        ///     NamespacePrefix
        /// </summary>
        string NamespacePrefix { get; set; }

        /// <summary>
        ///     NamespaceUrl
        /// </summary>
        string NamespaceUrl { get; set; }

        /// <summary>
        ///     Xml namespaces to use during XML serialization
        /// </summary>
        Dictionary<string, string> XmlNamespaces { get; set; }

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="attributes">dictionary of key value string pairs</param>
        void Parse(string basePath, Dictionary<string, string> attributes);

    }
}
