using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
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
            Extent = [];
            Party = [];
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

            var roleNode = node.SelectSingleNode("Role", xmlNamespaceManager);
            if (roleNode != null && Role != null)
            {
                roleNode.InnerText = Role.ToString() ?? "";
            }

            var extentNode = node.SelectSingleNode("Extent", xmlNamespaceManager);
            if (extentNode != null && Extent.Length > 0 && extentNode.ParentNode != null)
            {
                bool first = true;
                foreach (var extentItem in Extent)
                {
                    if (!first)
                    {
                        XmlNode tempNode = extentNode.CloneNode(true);
                        extentItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        extentNode.ParentNode?.InsertAfter(tempNode, extentNode);
                    }
                    else
                    {
                        extentItem.LoadDataIntoTemplateNode(ref extentNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var partyNode = node.SelectSingleNode("Party", xmlNamespaceManager);
            if (partyNode != null && Party.Length > 0 && partyNode.ParentNode != null)
            {
                bool first = true;
                foreach (var partyItem in Party)
                {
                    if (!first)
                    {
                        XmlNode tempNode = partyNode.CloneNode(true);
                        partyItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        partyNode.ParentNode?.InsertAfter(tempNode, partyNode);
                    }
                    else
                    {
                        partyItem.LoadDataIntoTemplateNode(ref partyNode, xmlNamespaceManager);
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
        public override void ReadXml(XmlReader reader)
        {
            if (reader.IsEmptyElement)
            {
                reader.Read();
                return;
            }

            reader.ReadStartElement();
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
                return;
            }

            reader.ReadStartElement("CI_Responsibility", "http://standards.iso.org/iso/19115/-3/cit/2.0");

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    reader.Read();
                    continue;
                }

                switch (reader.LocalName)
                {
                    case "role":
                        ReadRoleCode(reader);
                        break;

                    case "party":
                        var organisations = Party.ToList();
                        var organisation = new CI_Organisation
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        organisation.ReadXml(reader);
                        organisations.Add(organisation);
                        Party = organisations.ToArray();
                        break;

                }
            }

            reader.ReadEndElement();
            reader.ReadEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        private void ReadRoleCode(XmlReader reader)
        {
            reader.ReadStartElement("role", "http://standards.iso.org/iso/19115/-3/cit/2.0");

            if (reader.NodeType == XmlNodeType.Element
                && reader.LocalName == "CI_RoleCode"
                && reader.NamespaceURI == "http://standards.iso.org/iso/19115/-3/cit/2.0")
            {
                var roleCode = reader.ReadElementContentAsString();
                if (!String.IsNullOrEmpty(roleCode))
                {
                    Role = Enum.Parse<CI_RoleCodeEnum>(roleCode.ToLower());
                }
            }
            else
            {
                reader.Skip();
            }

            reader.ReadEndElement();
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            if (Role != null)
            {
                writer.WriteStartElement(NamespacePrefix, "role", NamespaceUri);

                writer.WriteStartElement(NamespacePrefix, "CI_RoleCode", NamespaceUri);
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
                    writer.WriteStartElement(NamespacePrefix, "extent", NamespaceUri);

                    extent.NamespacePrefix = NamespacePrefix;
                    extent.NamespaceUri = NamespaceUri;
                    extent.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (Party != null && Party.Length > 0)
            {
                foreach (CI_Party party in Party)
                {
                    writer.WriteStartElement(NamespacePrefix, "party", NamespaceUri);

                    party.NamespacePrefix = NamespacePrefix;
                    party.NamespaceUri = NamespaceUri;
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
            if (attributes.ContainsKey($"{basePath}/Role") && !String.IsNullOrEmpty(attributes[$"{basePath}/Role"]))
            {
                Role = Enum.Parse<CI_RoleCodeEnum>(attributes[$"{basePath}/Role"], true);
            }

            //public EX_Extent[] Extent { get; set; }
            Dictionary<string, string>
               extentAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (extentAttributes != null && extentAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    extentAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Extent[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (extentAttributes != null && extentAttributes.Count > 0)
                    {
                        if (Extent.Length > i)
                        {
                            Extent[i].Parse($"{basePath}/Extent[{i}]", extentAttributes);
                        }
                        else
                        {
                            var extent = new EX_Extent();
                            extent.Parse($"{basePath}/Extent[{i}]", extentAttributes);

                            var localExtent = Extent.ToList();
                            localExtent.Add(extent);
                            Extent = [.. localExtent];
                        }
                    }

                    i++;
                }
                while (extentAttributes != null && extentAttributes.Count > 0);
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
                    Extent = [.. localExtent];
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
                            Party = [.. localParty];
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
                    Party = [.. localParty];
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
                            Party = [.. localIndividual];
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
                    Party = [.. localIndividual];
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Role = null;
            Extent = [];
            Party = [];
        }
    }
}
