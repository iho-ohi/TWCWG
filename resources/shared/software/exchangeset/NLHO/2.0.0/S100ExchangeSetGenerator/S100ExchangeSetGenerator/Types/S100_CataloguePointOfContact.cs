using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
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

            var organizationNode = node.SelectSingleNode("Organization", xmlNamespaceManager);
            if (organizationNode != null)
            {
                organizationNode.InnerText = Organization;
            }

            var phoneNode = node.SelectSingleNode("Phone", xmlNamespaceManager);
            if (phoneNode != null && Phone != null)
            {
                Phone.LoadDataIntoTemplateNode(ref phoneNode, xmlNamespaceManager);
            }

            var addressNode = node.SelectSingleNode("Address", xmlNamespaceManager);
            if (addressNode != null && Address != null)
            {
                Address.LoadDataIntoTemplateNode(ref addressNode, xmlNamespaceManager);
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

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    reader.Read();
                    continue;
                }

                switch (reader.LocalName)
                {
                    case "organization" when reader.NamespaceURI == NamespaceUri:
                        Organization = GcoReader.ReadCharacterStringWrapper(reader) ?? string.Empty;
                        break;

                    case "phone" when reader.NamespaceURI == NamespaceUri:
                        Phone = new CI_Telephone
                        {
                            NamespaceUri = NamespaceUri,
                            NamespacePrefix = NamespacePrefix
                        };
                        Phone.ReadXml(reader);
                        break;

                    case "address" when reader.NamespaceURI == NamespaceUri:
                        Address = new CI_Address
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        Address.ReadXml(reader);
                        break;

                    default:
                        reader.Skip();
                        break;

                }
            }

            reader.ReadEndElement();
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            writer.WriteStartElement(NamespacePrefix, "organization", NamespaceUri);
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
                writer.WriteStartElement(NamespacePrefix, "phone", NamespaceUri);

                Phone.NamespacePrefix = "cit";
                Phone.NamespaceUri = "http://standards.iso.org/iso/19115/-3/cit/2.0";
                Phone.WriteXml("", writer, false);

                writer.WriteEndElement();
            }

            if (Address != null)
            {
                writer.WriteStartElement(NamespacePrefix, "address", NamespaceUri);

                Address.NamespacePrefix = "cit";
                Address.NamespaceUri = "http://standards.iso.org/iso/19115/-3/cit/2.0";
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
            if (Phone == null || !Phone.IsInitialized)
            {
                Dictionary<string, string>
                    phoneAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Phone/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (phoneAttributes != null && phoneAttributes.Count > 0)
                {
                    Phone = new CI_Telephone();
                    Phone.Parse($"{basePath}/Phone", phoneAttributes);
                }
            }

            // public CI_Address? Address { get; set; }
            if (Address == null || !Address.IsInitialized)
            {
                Dictionary<string, string>
                    addressAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Address/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (addressAttributes != null && addressAttributes.Count > 0)
                {
                    Address = new CI_Address();
                    Address.Parse($"{basePath}/Address", addressAttributes);
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {

            Organization = string.Empty;
            Phone = null;
            Address = null;
        }
    }
}
