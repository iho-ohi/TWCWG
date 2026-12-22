using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class CI_Address : XmlAssist, ICI_Address
    {
        public string[] DeliveryPoint { get; set; }
        public string City { get; set; }
        public string AdministrativeArea { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string[] ElectronicMailAddress { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public CI_Address()
        {
            DeliveryPoint = new string[0];
            City = string.Empty;
            AdministrativeArea = string.Empty;
            PostalCode = string.Empty;
            Country = string.Empty;
            ElectronicMailAddress = new string[0];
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
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("CI_Address", writer);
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

            if (DeliveryPoint != null && DeliveryPoint.Length > 0)
            {
                foreach (string deliveryPoint in DeliveryPoint)
                {
                    writer.WriteStartElement(NamespacePrefix, "deliveryPoint", NamespaceUrl);

                    writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                    writer.WriteString(deliveryPoint);
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                }
            }

            if (City != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "city", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(City);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            if (AdministrativeArea != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "administrativeArea", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(AdministrativeArea);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }
            if (PostalCode != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "postalCode", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(PostalCode);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }
            if (Country != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "country", NamespaceUrl);

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Country);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            if (ElectronicMailAddress != null && ElectronicMailAddress.Length > 0)
            {
                foreach (string electronicMailAddress in ElectronicMailAddress)
                {
                    writer.WriteStartElement(NamespacePrefix, "electronicMailAddress", NamespaceUrl);

                    writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                    writer.WriteString(electronicMailAddress);
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                }
            }

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string[] DeliveryPoint { get; set; }
            Dictionary<string, string>
                deliveryPointAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DeliveryPoint[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (deliveryPointAttributes != null && deliveryPointAttributes.Count > 0)
            {
                short i = 0;
                string deliveryPointValue = string.Empty;
                var localDeliveryPoint = DeliveryPoint.ToList();

                do
                {
                    if (deliveryPointAttributes.ContainsKey($"{basePath}/DeliveryPoint[{i}]"))
                    {
                        deliveryPointValue =
                            deliveryPointAttributes.Where(itm => itm.Key.Contains($"{basePath}/DeliveryPoint[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(deliveryPointValue))
                        {
                            localDeliveryPoint.Add(deliveryPointValue);
                        }

                        i++;
                    }
                }
                while (deliveryPointAttributes.ContainsKey($"{basePath}/DeliveryPoint[{i}]"));

                DeliveryPoint = localDeliveryPoint.ToArray();
            }
            else
            {
                deliveryPointAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DeliveryPoint/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (deliveryPointAttributes.Count > 0)
                {
                    var deliveryPointValue =
                           deliveryPointAttributes.Where(itm => itm.Key.Contains($"{basePath}/DeliveryPoint"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(deliveryPointValue))
                    {
                        var localDeliveryPoint = DeliveryPoint.ToList();
                        localDeliveryPoint.Add(deliveryPointValue);
                        DeliveryPoint = localDeliveryPoint.ToArray();
                    }
                }
            }

            //public string City { get; set; }
            if (attributes.ContainsKey($"{basePath}/City"))
            {
                City = attributes[$"{basePath}/City"];
            }

            //public string AdministrativeArea { get; set; }
            if (attributes.ContainsKey($"{basePath}/AdministrativeArea"))
            {
                AdministrativeArea = attributes[$"{basePath}/AdministrativeArea"];
            }

            //public string PostalCode { get; set; }
            if (attributes.ContainsKey($"{basePath}/PostalCode"))
            {
                PostalCode = attributes[$"{basePath}/PostalCode"];
            }

            //public string Country { get; set; }
            if (attributes.ContainsKey($"{basePath}/Country"))
            {
                Country = attributes[$"{basePath}/Country"];
            }

            //public string[] ElectronicMailAddress { get; set; }
            Dictionary<string, string>
                electronicMailAddressAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ElectronicMailAddress[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (electronicMailAddressAttributes != null && electronicMailAddressAttributes.Count > 0)
            {
                short i = 0;
                string electronicMailAddressValue = string.Empty;
                var localElectronicMailAddress = ElectronicMailAddress.ToList();

                do
                {
                    if (electronicMailAddressAttributes.ContainsKey($"{basePath}/ElectronicMailAddress[{i}]"))
                    {
                        electronicMailAddressValue =
                            electronicMailAddressAttributes.Where(itm => itm.Key.Contains($"{basePath}/ElectronicMailAddress[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(electronicMailAddressValue))
                        {
                            localElectronicMailAddress.Add(electronicMailAddressValue);
                        }

                        i++;
                    }
                }
                while (electronicMailAddressAttributes.ContainsKey($"{basePath}/ElectronicMailAddress[{i}]"));

                ElectronicMailAddress = localElectronicMailAddress.ToArray();
            }
            else
            {
                electronicMailAddressAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ElectronicMailAddress/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (electronicMailAddressAttributes.Count > 0)
                {
                    var electronicMailAddressValue =
                        electronicMailAddressAttributes.Where(itm => itm.Key.Contains($"{basePath}/ElectronicMailAddress"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(electronicMailAddressValue))
                    {
                        var localElectronicMailAddress = ElectronicMailAddress.ToList();
                        localElectronicMailAddress.Add(electronicMailAddressValue);
                        ElectronicMailAddress = localElectronicMailAddress.ToArray();
                    }
                }
            }

            IsInitialized = true;
        }
    }
}
