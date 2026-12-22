using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class S100_CataloguePointOfContact : XmlAssist, IS100_CataloguePointOfContact
    {
        /// <summary>
        ///     The organization distributing this exchange catalogue
        /// </summary>
        public string Organization { get; set; }

        /// <summary>
        ///     The phone number of the organization
        /// </summary>
        public CI_Telephone? Phone { get; set; }

        /// <summary>
        ///     The address of the organization
        /// </summary>
        public CI_Address? Address { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public S100_CataloguePointOfContact()
        {
            Organization = string.Empty;
            Phone = null;
            Address = null;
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
        ///     Writes XML
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("S100_CataloguePointOfContact", writer);
        }

        /// <summary>
        ///     Writes XML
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

            writer.WriteStartElement(NamespacePrefix, "organization", NamespaceUrl);
            if (String.IsNullOrEmpty(Organization) == false)
            {
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Organization);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            if (Phone != null)
            {
                writer.WriteStartElement(NamespacePrefix, "phone", NamespaceUrl);

                Phone.NamespacePrefix = "cit";
                Phone.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                Phone.WriteXml("", writer, false);

                writer.WriteEndElement();
            }

            if (Address != null)
            {
                writer.WriteStartElement(NamespacePrefix, "address", NamespaceUrl);

                Address.NamespacePrefix = "cit";
                Address.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                Address.WriteXml("", writer, false);

                writer.WriteEndElement();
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
            // public string Organization { get; set; }
            if (attributes.ContainsKey($"{basePath}/Organization"))
            {
                Organization = attributes[$"{basePath}/Organization"];
            }

            // public CI_Telephone? Phone { get; set; }
            if (Phone == null || Phone.IsInitialized == false)
            {
                Dictionary<string, string>
                    phoneAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Phone/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (phoneAttributes != null && phoneAttributes.Count() > 0)
                {
                    Phone = new CI_Telephone();
                    Phone.Parse($"{basePath}/Phone", phoneAttributes);
                }
            }

            // public CI_Address? Address { get; set; }
            if (Address == null || Address.IsInitialized == false)
            {
                Dictionary<string, string>
                    addressAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Address/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (addressAttributes != null && addressAttributes.Count() > 0)
                {
                    Address = new CI_Address();
                    Address.Parse($"{basePath}/Address", addressAttributes);
                }
            }

            IsInitialized = true;
        }
    }
}
