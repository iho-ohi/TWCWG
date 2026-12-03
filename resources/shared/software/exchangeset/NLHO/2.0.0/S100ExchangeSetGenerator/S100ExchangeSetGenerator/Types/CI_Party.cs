using S100ExchangeSetGenerator.Interface;
using System.Data;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public abstract class CI_Party : XmlAssist, ICI_Party
    {
        public string Name { get; set; }
        public CI_Contact[] ContactInfo { get; set; }
        public MD_Identifier[] PartyIdentifier { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected CI_Party()
        {
            Name = string.Empty;
            ContactInfo = [];
            PartyIdentifier = [];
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

            var nameNode = node.SelectSingleNode("Name", xmlNamespaceManager);
            if (nameNode != null && !String.IsNullOrEmpty(Name))
            {
                nameNode.InnerText = Name;
            }

            var contactInfoNode = node.SelectSingleNode("ContactInfo", xmlNamespaceManager);
            if (contactInfoNode != null && ContactInfo != null && contactInfoNode.ParentNode != null)
            {
                bool first = true;
                foreach (var contactInfoItem in ContactInfo)
                {
                    if (!first)
                    {
                        XmlNode tempNode = contactInfoNode.CloneNode(true);
                        contactInfoItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        contactInfoNode.ParentNode?.InsertAfter(tempNode, contactInfoNode);
                    }
                    else
                    {
                        contactInfoItem.LoadDataIntoTemplateNode(ref contactInfoNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var partyIdentifierNode = node.SelectSingleNode("PartyIdentifier", xmlNamespaceManager);
            if (partyIdentifierNode != null && PartyIdentifier != null && partyIdentifierNode.ParentNode != null)
            {
                bool first = true;
                foreach (var partyItem in PartyIdentifier)
                {
                    if (!first)
                    {
                        XmlNode tempNode = partyIdentifierNode.CloneNode(true);
                        partyItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        partyIdentifierNode.ParentNode?.InsertAfter(tempNode, partyIdentifierNode);
                    }
                    else
                    {
                        partyItem.LoadDataIntoTemplateNode(ref partyIdentifierNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("CI_Organisation", writer);
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="elementName"></param>
        /// <param name="writer"></param>
        /// <param name="createRootElement"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true)
        {
            if (createRootElement)
            {
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            if (!String.IsNullOrEmpty(Name))
            {
                writer.WriteStartElement(NamespacePrefix, "name", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Name);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            if (ContactInfo != null && ContactInfo.Length > 0)
            {
                foreach (var contactInfo in ContactInfo)
                {
                    writer.WriteStartElement(NamespacePrefix, "contactInfo", NamespaceUri);

                    contactInfo.NamespaceUri = NamespaceUri;
                    contactInfo.NamespacePrefix = NamespacePrefix;
                    contactInfo.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (PartyIdentifier != null && PartyIdentifier.Length > 0)
            {
                foreach (var partyIdentifier in PartyIdentifier)
                {
                    writer.WriteStartElement(NamespacePrefix, "partyIdentifier", NamespaceUri);

                    partyIdentifier.NamespaceUri = NamespaceUri;
                    partyIdentifier.NamespacePrefix = NamespacePrefix;
                    partyIdentifier.WriteXml(writer);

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
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string Name { get; set; }
            if (attributes.ContainsKey($"{basePath}/Name"))
            {
                Name = attributes[$"{basePath}/Name"];
            }

            //public CI_Contact[] ContactInfo { get; set; }
            Dictionary<string, string>
               contactInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ContactInfo[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (contactInfoAttributes != null && contactInfoAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    contactInfoAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ContactInfo[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (contactInfoAttributes != null && contactInfoAttributes.Count > 0)
                    {
                        if (ContactInfo.Length > i)
                        {
                            ContactInfo[i].Parse($"{basePath}/ContactInfo[{i}]", contactInfoAttributes);
                        }
                        else
                        {
                            var ciContact = new CI_Contact();
                            ciContact.Parse($"{basePath}/ContactInfo[{i}]", contactInfoAttributes);

                            var localContact = ContactInfo.ToList();
                            localContact.Add(ciContact);
                            ContactInfo = [.. localContact];
                        }
                    }

                    i++;
                }
                while (contactInfoAttributes != null && contactInfoAttributes.Count > 0);
            }
            else
            {
                contactInfoAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ContactInfo/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (contactInfoAttributes.Count > 0)
                {
                    var ciContact = new CI_Contact();
                    ciContact.Parse($"{basePath}/ContactInfo", contactInfoAttributes);

                    var localContact = ContactInfo.ToList();
                    localContact.Add(ciContact);
                    ContactInfo = [.. localContact];
                }

            }

            //public MD_Identifier[] PartyIdentifier { get; set; }
            Dictionary<string, string>
               partyIdentifierAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/PartyIdentifier[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (partyIdentifierAttributes != null && partyIdentifierAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    partyIdentifierAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/PartyIdentifier[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (partyIdentifierAttributes != null && partyIdentifierAttributes.Count > 0)
                    {
                        if (PartyIdentifier.Length > i)
                        {
                            PartyIdentifier[i].Parse($"{basePath}/PartyIdentifier[{i}]", partyIdentifierAttributes);
                        }
                        else
                        {
                            var mdIdentifier = new MD_Identifier();
                            mdIdentifier.Parse($"{basePath}/PartyIdentifier[{i}]", partyIdentifierAttributes);

                            var localPartyIdentifier = PartyIdentifier.ToList();
                            localPartyIdentifier.Add(mdIdentifier);
                            PartyIdentifier = localPartyIdentifier.ToArray();
                        }
                    }

                    i++;
                }
                while (partyIdentifierAttributes != null && partyIdentifierAttributes.Count > 0);
            }
            else
            {
                partyIdentifierAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/PartyIdentifier/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (partyIdentifierAttributes.Count > 0)
                {
                    var mdIdentifier = new MD_Identifier();
                    mdIdentifier.Parse($"{basePath}/PartyIdentifier", partyIdentifierAttributes);

                    var localPartyIdentifier = PartyIdentifier.ToList();
                    localPartyIdentifier.Add(mdIdentifier);
                    PartyIdentifier = [.. localPartyIdentifier];
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Name = string.Empty;
            ContactInfo = [];
            PartyIdentifier = [];
        }
    }
}