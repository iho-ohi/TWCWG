using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_Scope : XmlAssist, IMD_Scope
    {
        public MD_ScopeCodeEnum? Level { get; set; } 
        public EX_Extent? Extent { get; set; }
        public MD_ScopeDescription[] LevelDescription { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_Scope()
        {
            Level = null;
            Extent = null;
            LevelDescription = [];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override XmlSchema? GetSchema() => null;

        /// <summary>
        ///     Method loads data into the exchangeset from an XML exchangset datacontainer
        /// </summary>
        /// <param name="node">Exchangeset loaded in a Xml Document</param>
        /// <param name="xmlNamespaceManager"></param>
        /// <returns>true if succesful</returns>
        public override bool LoadDataIntoTemplateNode(ref XmlNode node, XmlNamespaceManager xmlNamespaceManager)
        {
            ArgumentNullException.ThrowIfNull(node);

            var levelNode = node.SelectSingleNode("Level", xmlNamespaceManager);
            if (levelNode != null && Level != null)
            {
                levelNode.InnerText = Level.ToString() ?? "";
            }

            var extentNode = node.SelectSingleNode("Extent", xmlNamespaceManager);
            if (extentNode != null && Extent != null)
            {
                Extent.LoadDataIntoTemplateNode(ref extentNode, xmlNamespaceManager);
            }

            var levelDescriptionNode = node.SelectSingleNode("LevelDescription", xmlNamespaceManager);
            if (levelDescriptionNode != null && LevelDescription != null && LevelDescription.Length > 0 && levelDescriptionNode.ParentNode != null)
            {
                bool first = true;
                foreach (var digitalSignature in LevelDescription)
                {
                    if (!first)
                    {
                        XmlNode tempNode = levelDescriptionNode.CloneNode(true);
                        digitalSignature.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        levelDescriptionNode.ParentNode?.InsertAfter(tempNode, levelDescriptionNode);
                    }
                    else
                    {
                        digitalSignature.LoadDataIntoTemplateNode(ref levelDescriptionNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void ReadXml(XmlReader reader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("MD_Scope", writer);
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="elementName"></param>
        /// <param name="writer"></param>
        /// <param name="createRootElement"></param>
        public override void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true)
        {
            if (createRootElement)
            {
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            //public MD_ScopeCodeEnum? Level { get; set; }
            if (Level != null)
            {
                writer.WriteStartElement(NamespacePrefix, "level", NamespaceUri);
                writer.WriteString(Level.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public EX_Extent? Extent { get; set; }
            if (Extent != null)
            {
                writer.WriteStartElement(NamespacePrefix, "extent", NamespaceUri);

                Extent.NamespacePrefix = NamespacePrefix;
                Extent.NamespaceUri = NamespaceUri;
                Extent.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public MD_ScopeDescription[] LevelDescription { get; set; }
            if (LevelDescription != null && LevelDescription.Length > 0)
            {
                foreach(MD_ScopeDescription levelDescription in LevelDescription)
                {
                    writer.WriteStartElement(NamespacePrefix, "extent", NamespaceUri);

                    levelDescription.NamespacePrefix = NamespacePrefix;
                    levelDescription.NamespaceUri = NamespaceUri;
                    levelDescription.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        ///      Parses input dictionary
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public MD_ScopeCodeEnum? Level { get; set; }
            if (attributes.ContainsKey($"{basePath}/Level") && !String.IsNullOrEmpty(attributes[$"{basePath}/Level"]))
            {
                Level = Enum.Parse<MD_ScopeCodeEnum>(attributes[$"{basePath}/Level"], true);
            }

            //public EX_Extent? Extent { get; set; }
            if (Extent == null || !Extent.IsInitialized)
            {
                Dictionary<string, string>
                    extentAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (extentAttributes != null && extentAttributes.Count > 0)
                {
                    Extent = new EX_Extent();
                    Extent.Parse($"{basePath}/Extent", extentAttributes);
                }
            }

            //public MD_ScopeDescription[] LevelDescription { get; set; }
            Dictionary<string, string>
               levelDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/LevelDescription[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (levelDescriptionAttributes != null && levelDescriptionAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    levelDescriptionAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/LevelDescription[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (levelDescriptionAttributes != null && levelDescriptionAttributes.Count > 0)
                    {
                        if (LevelDescription.Length > i)
                        {
                            LevelDescription[i].Parse($"{basePath}/LevelDescription[{i}]", levelDescriptionAttributes);
                        }
                        else
                        {
                            var levelDescription = new MD_ScopeDescription();
                            levelDescription.Parse($"{basePath}/LevelDescription[{i}]", levelDescriptionAttributes);

                            var localDigitalSignatureValues = LevelDescription.ToList();
                            localDigitalSignatureValues.Add(levelDescription);
                            LevelDescription = localDigitalSignatureValues.ToArray();
                        }
                    }

                    i++;
                }
                while (levelDescriptionAttributes != null && levelDescriptionAttributes.Count > 0);
            }
            else
            {
                levelDescriptionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/LevelDescription/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (levelDescriptionAttributes.Count > 0)
                {
                    var levelDescription = new MD_ScopeDescription();
                    levelDescription.Parse($"{basePath}/LevelDescription", levelDescriptionAttributes);

                    var localDigitalSignatureValues = LevelDescription.ToList();
                    localDigitalSignatureValues.Add(levelDescription);
                    LevelDescription = localDigitalSignatureValues.ToArray();
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Level = null;
            Extent = null;
            LevelDescription = [];
        }
    }
}
