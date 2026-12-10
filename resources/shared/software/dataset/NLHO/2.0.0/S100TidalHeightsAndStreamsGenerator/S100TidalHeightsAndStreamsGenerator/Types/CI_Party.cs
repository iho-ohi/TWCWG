using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Data;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public abstract class CI_Party : XmlAssist, ICI_Party
    {
        public string Name { get; set; }
        public CI_Contact[] ContactInfo { get; set; }
        public MD_Identifier[] PartyIdentifier { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CI_Party()
        {
            Name = string.Empty;
            ContactInfo = Array.Empty<CI_Contact>();
            PartyIdentifier = Array.Empty<MD_Identifier>();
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            if (!String.IsNullOrEmpty(Name))
            {
                writer.WriteStartElement(NamespacePrefix, "name", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Name);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            if (ContactInfo != null && ContactInfo.Length > 0)
            {
                foreach(var contactInfo in ContactInfo)
                {
                    writer.WriteStartElement(NamespacePrefix, "contactInfo", NamespaceUrl);

                    contactInfo.NamespaceUrl = NamespaceUrl;
                    contactInfo.NamespacePrefix = NamespacePrefix;
                    contactInfo.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            if (PartyIdentifier != null && PartyIdentifier.Length > 0)
            {
                foreach (var partyIdentifier in PartyIdentifier)
                {
                    writer.WriteStartElement(NamespacePrefix, "partyIdentifier", NamespaceUrl);

                    partyIdentifier.NamespaceUrl = NamespaceUrl;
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
                var localContact = ContactInfo.ToList();

                do
                {
                    contactInfoAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ContactInfo[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (contactInfoAttributes != null && contactInfoAttributes.Count > 0)
                    {
                        var ciContact = new CI_Contact();
                        ciContact.Parse($"{basePath}/ContactInfo[{i}]", contactInfoAttributes);

                        localContact.Add(ciContact);
                    }

                    i++;
                }
                while (contactInfoAttributes != null && contactInfoAttributes.Count() > 0);

                ContactInfo = localContact.ToArray();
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
                    ContactInfo = localContact.ToArray();
                }

            }

            //public MD_Identifier[] PartyIdentifier { get; set; }
            Dictionary<string, string>
               partyIdentifierAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/PartyIdentifier[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (partyIdentifierAttributes != null && partyIdentifierAttributes.Count > 0)
            {
                short i = 0;
                var localPartyIdentifier = PartyIdentifier.ToList();

                do
                {
                    partyIdentifierAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/PartyIdentifier[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (partyIdentifierAttributes != null && partyIdentifierAttributes.Count > 0)
                    {
                        var mdIdentifier = new MD_Identifier();
                        mdIdentifier.Parse($"{basePath}/PartyIdentifier[{i}]", partyIdentifierAttributes);

                        localPartyIdentifier.Add(mdIdentifier);
                    }

                    i++;
                }
                while (partyIdentifierAttributes != null && partyIdentifierAttributes.Count() > 0);

                PartyIdentifier = localPartyIdentifier.ToArray();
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
                    PartyIdentifier = localPartyIdentifier.ToArray();
                }
            }
        }
    }
}