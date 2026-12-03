using System.Xml;
using System.Xml.Serialization;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IXmlAssist : IXmlSerializable
    {
        /// <summary>
        ///      Set to true if feature catalogs are used in the exchangeset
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
        string NamespaceUri { get; set; }

        /// <summary>
        ///     Xml namespaces to use during XML serialization
        /// </summary>
        Dictionary<string, string> XmlNamespaces { get; set; }

        /// <summary>
        ///     Method loads data into the exchangeset from an XML exchangset datacontainer
        /// </summary>
        /// <param name="node">Exchangeset loaded in a Xml Document</param>
        /// <param name="xmlNamespaceManager"></param>
        /// <returns>true if succesful</returns>
        bool LoadDataIntoTemplateNode(ref XmlNode node, XmlNamespaceManager xmlNamespaceManager);

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="attributes">dictionary of key value string pairs</param>
        void Parse(string basePath, Dictionary<string, string> attributes);

        /// <summary>
        /// 
        /// </summary>
        void Reset();
    }
}
