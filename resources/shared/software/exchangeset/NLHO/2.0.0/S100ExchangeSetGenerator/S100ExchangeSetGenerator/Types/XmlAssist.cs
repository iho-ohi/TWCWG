using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public abstract class XmlAssist : IXmlAssist
    {
        /// <summary>
        ///     Set to true if feature catalogs are used in the exchangeset
        /// </summary>
        public virtual bool ExportFeatureCatalog { get; set; } = true;

        /// <summary>
        ///     Is set to true if the final initialization of the object has completed
        /// </summary>
        public bool IsInitialized { get; set; }

        /// <summary>
        ///     NamespacePrefix
        /// </summary>
        public string NamespacePrefix { get; set; }

        /// <summary>
        ///     NamespaceUrl
        /// </summary>
        public string NamespaceUri { get; set; }

        /// <summary>
        ///     Xml namespaces to use during XML serialization
        /// </summary>
        public Dictionary<string, string> XmlNamespaces { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected XmlAssist()
        {
            NamespaceUri = string.Empty;
            NamespacePrefix = string.Empty;
            XmlNamespaces = [];
        }

        public abstract XmlSchema? GetSchema();

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="attributes">dictionary of key value string pairs</param>

        public abstract void Parse(string basePath, Dictionary<string, string> attributes);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="xmlNamespaceManager"></param>
        /// <returns></returns>
        public abstract bool LoadDataIntoTemplateNode(ref XmlNode node, XmlNamespaceManager xmlNamespaceManager);

        /// <summary>
        ///     Method loads data into the exchangeset from an XML exchangset datacontainer
        /// </summary>
        /// <param name="xchangeSetDocument">Exchangeset loaded in a Xml Document</param>
        /// <returns>true if succesful</returns>
        public abstract void ReadXml(XmlReader reader);

        /// <summary>
        ///     Resets the data structures 
        /// </summary>
        public abstract void Reset();

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public abstract void WriteXml(XmlWriter writer);

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="elementName"></param>
        /// <param name="writer"></param>
        /// <param name="createRootElement"></param>
        public abstract void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true);

        /// <summary>
        ///     Writes namespaces to Xml
        /// </summary>
        /// <param name="writer"></param>
        protected void WriteNamespacesXml(XmlWriter writer)
        {
            if (XmlNamespaces != null && XmlNamespaces.Count > 0)
            {
                foreach (KeyValuePair<string, string> ns in XmlNamespaces)
                {
                    if (ns.Key.Contains(" "))
                    {
                        var splittedKey = ns.Key.Split(" ");

                        if (splittedKey[0].Contains(":"))
                        {
                            var subSplittedKey = splittedKey[0].Split(":");
                            writer.WriteAttributeString(subSplittedKey[0], subSplittedKey[1], splittedKey[1], ns.Value);
                        }
                        else
                        {
                            writer.WriteAttributeString(splittedKey[0], splittedKey[1], ns.Value);
                        }
                    }
                    else
                    {
                        if (ns.Key.Contains(" "))
                        {
                            var splittedKey = ns.Key.Split(" ");
                            writer.WriteAttributeString(splittedKey[0], splittedKey[1], ns.Value);
                        }
                        else
                        {
                            writer.WriteAttributeString(ns.Key, "http://www.w3.org/2000/xmlns", ns.Value);
                        }
                    }
                }
            }
        }
    }
}
