using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
            LevelDescription = Array.Empty<MD_ScopeDescription>();
        }

        public override XmlSchema? GetSchema()
        {
            throw new NotImplementedException();
        }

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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            //public MD_ScopeCodeEnum? Level { get; set; }
            if (Level != null)
            {
                writer.WriteStartElement(NamespacePrefix, "level", NamespaceUrl);
                writer.WriteString(Level.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            //public EX_Extent? Extent { get; set; }
            if (Extent != null)
            {
                writer.WriteStartElement(NamespacePrefix, "extent", NamespaceUrl);

                Extent.NamespacePrefix = NamespacePrefix;
                Extent.NamespaceUrl = NamespaceUrl;
                Extent.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public MD_ScopeDescription[] LevelDescription { get; set; }
            if (LevelDescription != null && LevelDescription.Length > 0)
            {
                foreach(MD_ScopeDescription levelDescription in LevelDescription)
                {
                    writer.WriteStartElement(NamespacePrefix, "extent", NamespaceUrl);

                    levelDescription.NamespacePrefix = NamespacePrefix;
                    levelDescription.NamespaceUrl = NamespaceUrl;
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
            if (attributes.ContainsKey($"{basePath}/Level"))
            {
                Level = Enum.Parse<MD_ScopeCodeEnum>(attributes[$"{basePath}/Level"], true);
            }

            //public EX_Extent? Extent { get; set; }
            if (Extent == null || Extent.IsInitialized == false)
            {
                Dictionary<string, string>
                    extentAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (extentAttributes != null && extentAttributes.Count() > 0)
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
                var localDigitalSignatureValues = LevelDescription.ToList();

                do
                {
                    levelDescriptionAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/LevelDescription[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (levelDescriptionAttributes != null && levelDescriptionAttributes.Count > 0)
                    {
                        var levelDescription = new MD_ScopeDescription();
                        levelDescription.Parse($"{basePath}/LevelDescription[{i}]", levelDescriptionAttributes);

                        localDigitalSignatureValues.Add(levelDescription);
                    }

                    i++;
                }
                while (levelDescriptionAttributes != null && levelDescriptionAttributes.Count > 0);

                LevelDescription = localDigitalSignatureValues.ToArray();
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
    }
}
