using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
            Phone = Array.Empty<CI_Telephone>();
            Address = Array.Empty<CI_Address>();
            OnlineResource = Array.Empty<CI_OnlineResource>();
            HoursOfService = Array.Empty<string>();
            ContactInstructions = string.Empty;
            ContactType = string.Empty;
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            //public CI_Telephone[] Phone { get; set; }
            if (Phone != null && Phone.Length > 0)
            {
                foreach(var phone in Phone)
                {
                    writer.WriteStartElement(NamespacePrefix, "phone", NamespaceUrl);

                    phone.NamespaceUrl = NamespaceUrl;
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
                    writer.WriteStartElement(NamespacePrefix, "address", NamespaceUrl);

                    address.NamespaceUrl = NamespaceUrl;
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
                    writer.WriteStartElement(NamespacePrefix, "onlineResource", NamespaceUrl);

                    onlineResource.NamespaceUrl = NamespaceUrl;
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
                    writer.WriteStartElement(NamespacePrefix, "hoursOfService", NamespaceUrl);
                    writer.WriteString(hoursOfService.ToString());
                    writer.WriteEndElement();
                }
            }

            //public string ContactInstructions { get; set; }
            if (string.IsNullOrEmpty(ContactInstructions) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "contactInstructions", NamespaceUrl);
                writer.WriteString(ContactInstructions.ToString());
                writer.WriteEndElement();
            }

            //public string ContactType { get; set; }
            if (string.IsNullOrEmpty(ContactType) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "contactType", NamespaceUrl);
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
                var localPhone = Phone.ToList();

                do
                {
                    phoneAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Phone[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (phoneAttributes != null && phoneAttributes.Count > 0)
                    {
                        var ciTelephone = new CI_Telephone();
                        ciTelephone.Parse($"{basePath}/Phone[{i}]", phoneAttributes);

                        localPhone.Add(ciTelephone);
                    }

                    i++;
                }
                while (phoneAttributes != null && phoneAttributes.Count() > 0);

                Phone = localPhone.ToArray();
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
                var localAddress = Address.ToList();

                do
                {
                    addressAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Address[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (addressAttributes != null && addressAttributes.Count > 0)
                    {
                        var ciAddress = new CI_Address();
                        ciAddress.Parse($"{basePath}/Address[{i}]", addressAttributes);

                        localAddress.Add(ciAddress);
                    }

                    i++;
                }
                while (addressAttributes != null && addressAttributes.Count > 0);

                Address = localAddress.ToArray();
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
                var localOnlineResource = OnlineResource.ToList();

                do
                {
                    onlineResourceAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/OnlineResource[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (onlineResourceAttributes != null && onlineResourceAttributes.Count > 0)
                    {
                        var ciOnlineResource = new CI_OnlineResource();
                        ciOnlineResource.Parse($"{basePath}/OnlineResource[{i}]", onlineResourceAttributes);

                        localOnlineResource.Add(ciOnlineResource);
                    }

                    i++;
                }
                while (onlineResourceAttributes != null && onlineResourceAttributes.Count() > 0);

                OnlineResource = localOnlineResource.ToArray();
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
                var localHoursOfService = HoursOfService.ToList();

                do
                {
                    if (hoursOfServiceAttributes.ContainsKey($"{basePath}/DeliveryPoint[{i}]"))
                    {
                        hoursOfServiceValue =
                            hoursOfServiceAttributes.Where(itm => itm.Key.Contains($"{basePath}/HoursOfService[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(hoursOfServiceValue))
                        {
                            localHoursOfService.Add(hoursOfServiceValue);
                        }

                        i++;
                    }
                }
                while (hoursOfServiceAttributes.ContainsKey($"{basePath}/HoursOfService[{i}]"));

                HoursOfService = localHoursOfService.ToArray();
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
    }
}
