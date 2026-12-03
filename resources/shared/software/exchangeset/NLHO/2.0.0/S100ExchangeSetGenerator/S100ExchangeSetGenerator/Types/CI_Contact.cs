using S100ExchangeSetGenerator.Interface;
using System;
using System.Linq;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class CI_Contact : XmlAssist, ICI_Contact
    {
        public CI_Telephone[] Phone { get; set; }
        public CI_Address[] Address { get; set; } 
        public CI_OnlineResource[] OnlineResource { get; set; }
        public string[] HoursOfService { get; set; }
        public string ContactInstructions { get; set; }
        public string ContactType { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public CI_Contact()
        {
            Phone = [];
            Address = [];
            OnlineResource = [];
            HoursOfService = [];
            ContactInstructions = string.Empty;
            ContactType = string.Empty;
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

            var phoneNode = node.SelectSingleNode("Phone", xmlNamespaceManager);
            if (phoneNode != null && Phone != null && phoneNode.ParentNode != null)
            {
                bool first = true;
                foreach (var phoneItem in Phone)
                {
                    if (!first)
                    {
                        XmlNode tempNode = phoneNode.CloneNode(true);
                        phoneItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        phoneNode.ParentNode?.InsertAfter(tempNode, phoneNode);
                    }
                    else
                    {
                        phoneItem.LoadDataIntoTemplateNode(ref phoneNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var addressNode = node.SelectSingleNode("Address", xmlNamespaceManager);
            if (addressNode != null && Address != null && addressNode.ParentNode != null)
            {
                bool first = true;
                foreach (var addressItem in Address)
                {
                    if (!first)
                    {
                        XmlNode tempNode = addressNode.CloneNode(true);
                        addressItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        addressNode.ParentNode?.InsertAfter(tempNode, addressNode);
                    }
                    else
                    {
                        addressItem.LoadDataIntoTemplateNode(ref addressNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var onlineResourceNode = node.SelectSingleNode("OnlineResource", xmlNamespaceManager);
            if (onlineResourceNode != null && onlineResourceNode.ParentNode != null && OnlineResource != null)
            {
                bool first = true;
                foreach (var onlineResourceItem in OnlineResource)
                {
                    if (!first)
                    {
                        XmlNode tempNode = onlineResourceNode.CloneNode(true);
                        onlineResourceItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        onlineResourceNode.ParentNode?.InsertAfter(tempNode, onlineResourceNode);
                    }
                    else
                    {
                        onlineResourceItem.LoadDataIntoTemplateNode(ref onlineResourceNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var hoursOfServiceNode = node.SelectSingleNode("HoursOfService", xmlNamespaceManager);
            if (hoursOfServiceNode != null && HoursOfService != null && HoursOfService.Length > 0 && hoursOfServiceNode.ParentNode != null)
            {
                bool first = true;
                foreach (var hoursOfServiceItem in HoursOfService)
                {
                    if (!first)
                    {
                        var tempNode = hoursOfServiceNode.CloneNode(true);
                        tempNode.InnerText = hoursOfServiceItem;
                        hoursOfServiceNode.ParentNode?.InsertAfter(tempNode, hoursOfServiceNode);
                    }
                    else
                    {
                        hoursOfServiceNode.InnerText = hoursOfServiceItem;
                        first = false;
                    }
                }
            }

            var contactInstructionsNode = node.SelectSingleNode("ContactInstructions", xmlNamespaceManager);
            if (contactInstructionsNode != null && !String.IsNullOrEmpty(ContactInstructions))
            {
                contactInstructionsNode.InnerText = ContactInstructions;
            }

            var contactTypeNode = node.SelectSingleNode("ContactType", xmlNamespaceManager);
            if (contactTypeNode != null && !String.IsNullOrEmpty(ContactType))
            {
                contactTypeNode.InnerText = ContactType;
            }

            return true;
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
            WriteXml("CI_Contact", writer); 
        }

        // <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true)
        {
            if (createRootElement)
            {
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            //public CI_Telephone[] Phone { get; set; }
            if (Phone != null && Phone.Length > 0)
            {
                foreach(var phone in Phone)
                {
                    writer.WriteStartElement(NamespacePrefix, "phone", NamespaceUri);

                    phone.NamespaceUri = NamespaceUri;
                    phone.NamespacePrefix = NamespacePrefix;
                    phone.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            //public CI_Address[] Address { get; set; }
            if (Address != null && Address.Length > 0)
            {
                foreach (var address in Address)
                {
                    writer.WriteStartElement(NamespacePrefix, "address", NamespaceUri);

                    address.NamespaceUri = NamespaceUri;
                    address.NamespacePrefix = NamespacePrefix;
                    address.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            //public CI_OnlineResource[] OnlineResource { get; set; }
            if (OnlineResource != null && OnlineResource.Length > 0)
            {
                foreach (var onlineResource in OnlineResource)
                {
                    writer.WriteStartElement(NamespacePrefix, "onlineResource", NamespaceUri);

                    onlineResource.NamespaceUri = NamespaceUri;
                    onlineResource.NamespacePrefix = NamespacePrefix;
                    onlineResource.WriteXml(writer);

                    writer.WriteEndElement();
                }
            }

            //public string[] HoursOfService { get; set; }
            if (HoursOfService != null && HoursOfService.Length > 0)
            {
                foreach(var hoursOfService in HoursOfService)
                {
                    writer.WriteStartElement(NamespacePrefix, "hoursOfService", NamespaceUri);
                    writer.WriteString(hoursOfService.ToString());
                    writer.WriteEndElement();
                }
            }

            //public string ContactInstructions { get; set; }
            if (string.IsNullOrEmpty(ContactInstructions) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "contactInstructions", NamespaceUri);
                writer.WriteString(ContactInstructions.ToString());
                writer.WriteEndElement();
            }

            //public string ContactType { get; set; }
            if (string.IsNullOrEmpty(ContactType) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "contactType", NamespaceUri);
                writer.WriteString(ContactType.ToString());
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
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public CI_Telephone[] Phone { get; set; }
            Dictionary<string, string>
                phoneAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Phone[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (phoneAttributes != null && phoneAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    phoneAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Phone[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (phoneAttributes != null && phoneAttributes.Count > 0)
                    {
                        if (Phone.Length > i)
                        {
                            Phone[i].Parse($"{basePath}/Phone[{i}]", phoneAttributes);
                        }
                        else
                        {
                            var ciTelephone = new CI_Telephone();
                            ciTelephone.Parse($"{basePath}/Phone[{i}]", phoneAttributes);

                            var localPhone = Phone.ToList();
                            localPhone.Add(ciTelephone);
                            Phone = localPhone.ToArray();
                        }
                    }

                    i++;
                }
                while (phoneAttributes != null && phoneAttributes.Count > 0);
            }
            else
            {
                phoneAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Phone/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (phoneAttributes.Count > 0)
                {
                    var ciTelephone = new CI_Telephone();
                    ciTelephone.Parse($"{basePath}/Phone", phoneAttributes);

                    var localPhone = Phone.ToList();
                    localPhone.Add(ciTelephone);
                    Phone = localPhone.ToArray();
                }
            }

            //public CI_Address[] Address { get; set; }
            Dictionary<string, string>
                addressAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Address[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (addressAttributes != null && addressAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    addressAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Address[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (addressAttributes != null && addressAttributes.Count > 0)
                    {
                        if (Address.Length > i)
                        {
                            Address[i].Parse($"{basePath}/Address[{i}]", addressAttributes);
                        }
                        else
                        {
                            var ciAddress = new CI_Address();
                            ciAddress.Parse($"{basePath}/Address[{i}]", addressAttributes);

                            var localAddress = Address.ToList();
                            localAddress.Add(ciAddress);
                            Address = localAddress.ToArray();
                        }
                    }

                    i++;
                }
                while (addressAttributes != null && addressAttributes.Count > 0);
            }
            else
            {
                addressAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Address/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (addressAttributes.Count > 0)
                {
                    var ciAddress = new CI_Address();
                    ciAddress.Parse($"{basePath}/Address", addressAttributes);

                    var localAddress = Address.ToList();
                    localAddress.Add(ciAddress);
                    Address = localAddress.ToArray();
                }
            }

            //public CI_OnlineResource[] OnlineResource { get; set; }
            Dictionary<string, string>
                onlineResourceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/OnlineResource[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (onlineResourceAttributes != null && onlineResourceAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    onlineResourceAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/OnlineResource[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (onlineResourceAttributes != null && onlineResourceAttributes.Count > 0)
                    {
                        if (OnlineResource.Length > i)
                        {
                            OnlineResource[i].Parse($"{basePath}/OnlineResource[{i}]", onlineResourceAttributes);
                        }
                        else
                        {
                            var ciOnlineResource = new CI_OnlineResource();
                            ciOnlineResource.Parse($"{basePath}/OnlineResource[{i}]", onlineResourceAttributes);

                            var localOnlineResource = OnlineResource.ToList();
                            localOnlineResource.Add(ciOnlineResource);
                            OnlineResource = localOnlineResource.ToArray();
                        }
                    }

                    i++;
                }
                while (onlineResourceAttributes != null && onlineResourceAttributes.Count > 0);
            }
            else
            {
                onlineResourceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/OnlineResource/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (onlineResourceAttributes.Count > 0)
                {

                    var ciOnlineResource = new CI_OnlineResource();
                    ciOnlineResource.Parse($"{basePath}/OnlineResource", onlineResourceAttributes);

                    var localOnlineResource = OnlineResource.ToList();
                    localOnlineResource.Add(ciOnlineResource);
                    OnlineResource = localOnlineResource.ToArray();
                }
            }

            //public string[] HoursOfService { get; set; }
            Dictionary<string, string>
                hoursOfServiceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/HoursOfService[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (hoursOfServiceAttributes != null && hoursOfServiceAttributes.Count > 0)
            {
                short i = 0;
                string hoursOfServiceValue = string.Empty;

                do
                {
                    if (hoursOfServiceAttributes.ContainsKey($"{basePath}/DeliveryPoint[{i}]"))
                    {
                        hoursOfServiceValue =
                            hoursOfServiceAttributes.Where(itm => itm.Key.Contains($"{basePath}/HoursOfService[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(hoursOfServiceValue))
                        {
                            if (HoursOfService.Length > i)
                            {
                                HoursOfService[i] = hoursOfServiceValue;
                            }
                            else
                            {
                                var localHoursOfService = HoursOfService.ToList();
                                localHoursOfService.Add(hoursOfServiceValue);
                                HoursOfService = localHoursOfService.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (hoursOfServiceAttributes.ContainsKey($"{basePath}/HoursOfService[{i}]"));
            }
            else
            {
                hoursOfServiceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/HoursOfService/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (hoursOfServiceAttributes.Count > 0)
                {
                    var hoursOfServiceValue =
                           hoursOfServiceAttributes.Where(itm => itm.Key.Contains($"{basePath}/HoursOfService"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(hoursOfServiceValue))
                    {
                        var localHoursOfService = HoursOfService.ToList();
                        localHoursOfService.Add(hoursOfServiceValue);
                        HoursOfService = localHoursOfService.ToArray();
                    }
                }
            }

            //public string ContactInstructions { get; set; }
            if (attributes.ContainsKey($"{basePath}/ContactInstructions"))
            {
                ContactInstructions = attributes[$"{basePath}/ContactInstructions"];
            }

            //public string ContactType { get; set; }
            if (attributes.ContainsKey($"{basePath}/ContactType"))
            {
                ContactType = attributes[$"{basePath}/ContactType"];
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Phone = [];
            Address = [];
            OnlineResource = [];
            HoursOfService = [];
            ContactInstructions = string.Empty;
            ContactType = string.Empty;
        }
    }
}
