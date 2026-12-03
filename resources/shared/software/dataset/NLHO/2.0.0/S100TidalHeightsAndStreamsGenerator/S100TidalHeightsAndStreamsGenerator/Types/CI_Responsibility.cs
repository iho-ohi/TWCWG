using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class CI_Responsibility : XmlAssist, ICI_Responsibility
    {
        /// <summary>
        /// 
        /// </summary>
        public CI_RoleCodeEnum? Role { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public EX_Extent[] Extent { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CI_Party[] Party { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CI_Responsibility() : base()
        {
            Role = null;
            Extent = new EX_Extent[0];
            Party = new CI_Party[0];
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
            WriteXml("CI_Responsibility", writer);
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

            if (Role != null)
            {
                writer.WriteStartElement(NamespacePrefix, "role", NamespaceUrl);

                writer.WriteStartElement(NamespacePrefix, "CI_RoleCode", NamespaceUrl);
                writer.WriteAttributeString("codeList", @"http://standards.iso.org/iso/19115/resources/CodeLists/cat/codelists.xml#CI_RoleCode");
                writer.WriteAttributeString("codeListValue", Role.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteString(Role.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            if (Extent != null && Extent.Length > 0)
            {
                foreach (EX_Extent extent in Extent)
                {
                    writer.WriteStartElement(NamespacePrefix, "extent", NamespaceUrl);

                    extent.NamespacePrefix = NamespacePrefix;
                    extent.NamespaceUrl = NamespaceUrl;
                    extent.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (Party != null && Party.Length > 0)
            {
                foreach (CI_Party party in Party)
                {
                    writer.WriteStartElement(NamespacePrefix, "party", NamespaceUrl);

                    party.NamespacePrefix = NamespacePrefix;
                    party.NamespaceUrl = NamespaceUrl;
                    party.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="basePath">base path</param>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public CI_RoleCodeEnum? Role { get; set; }
            if (attributes.ContainsKey($"{basePath}/Role"))
            {
                Role = Enum.Parse<CI_RoleCodeEnum>(attributes[$"{basePath}/Role"], true);
            }

            //public EX_Extent[] Extent { get; set; }
            Dictionary<string, string>
               extentAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (extentAttributes != null && extentAttributes.Count() > 0)
            {
                short i = 0;
                do
                {
                    extentAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (extentAttributes != null && extentAttributes.Count() > 0)
                    {
                        var extent = new EX_Extent();
                        extent.Parse($"{basePath}/Extent[{i}]", extentAttributes);

                        var localExtent = Extent.ToList();
                        localExtent.Add(extent);
                        Extent = localExtent.ToArray();
                    }

                    i++;
                }
                while (extentAttributes != null && extentAttributes.Count() > 0);
            }
            else
            {
                extentAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (extentAttributes.Count > 0)
                {
                    var extent = new EX_Extent();
                    extent.Parse($"{basePath}/Extent", extentAttributes);

                    var localExtent = Extent.ToList();
                    localExtent.Add(extent);
                    Extent = localExtent.ToArray();
                }
            }

            //public CI_Party[] Party { get; set; }
            Dictionary<string, string>
              organisationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/CI_Organisation[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (organisationAttributes != null && organisationAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    organisationAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/CI_Organisation[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (organisationAttributes != null && organisationAttributes.Count > 0)
                    {
                        if (Party.Length > i)
                        {
                            Party[i].Parse($"{basePath}/CI_Organisation[{i}]", organisationAttributes);
                        }
                        else
                        {
                            var ciOrganisation = new CI_Organisation();
                            ciOrganisation.Parse($"{basePath}/CI_Organisation[{i}]", organisationAttributes);

                            var localParty = Party.ToList();
                            localParty.Add(ciOrganisation);
                            Party = localParty.ToArray();
                        }
                    }

                    i++;
                }
                while (organisationAttributes != null && organisationAttributes.Count > 0);
            }
            else
            {
                organisationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/CI_Organisation/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (organisationAttributes.Count > 0)
                {
                    var ciOrganisation = new CI_Organisation();
                    ciOrganisation.Parse($"{basePath}/CI_Organisation", organisationAttributes);

                    var localParty = Party.ToList();
                    localParty.Add(ciOrganisation);
                    Party = localParty.ToArray();
                }
            }

            Dictionary<string, string>
                individualAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/CI_Individual[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (individualAttributes != null && individualAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    individualAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/CI_Individual[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (individualAttributes != null && individualAttributes.Count > 0)
                    {
                        if (Party.Length > i)
                        {
                            Party[i].Parse($"{basePath}/CI_Organisation[{i}]", individualAttributes);
                        }
                        else
                        {
                            var ciIndividual = new CI_Individual();
                            ciIndividual.Parse($"{basePath}/CI_Individual[{i}]", individualAttributes);

                            var localIndividual = Party.ToList();
                            localIndividual.Add(ciIndividual);
                            Party = localIndividual.ToArray();
                        }
                    }

                    i++;
                }
                while (individualAttributes != null && individualAttributes.Count > 0);
            }
            else
            {
                individualAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/CI_Individual/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (individualAttributes.Count > 0)
                {
                    var ciIndividual = new CI_Individual();
                    ciIndividual.Parse($"{basePath}/CI_Individual", individualAttributes);

                    var localIndividual = Party.ToList();
                    localIndividual.Add(ciIndividual);
                    Party = localIndividual.ToArray();
                }
            }

            IsInitialized = true;
        }
    }
}
