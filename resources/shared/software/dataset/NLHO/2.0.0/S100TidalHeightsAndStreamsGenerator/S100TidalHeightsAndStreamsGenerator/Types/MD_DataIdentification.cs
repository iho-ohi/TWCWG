 using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_DataIdentification : MD_Identification, IMD_DataIdentification
    {
        public PT_Locale DefaultLocale { get; set; }
        public PT_Locale[] OtherLocale { get; set; }
        public string EnvironmentDescription { get; set; }
        public string SupplementalInformation { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_DataIdentification() : base()
        {
            DefaultLocale = new PT_Locale();
            OtherLocale = new PT_Locale[0];
            EnvironmentDescription= string.Empty;   
            SupplementalInformation = string.Empty;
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
            WriteXml("MD_DataIdentification", writer);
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

            base.WriteXml(elementName, writer, false);

            if (DefaultLocale != null)
            {
                DefaultLocale.NamespaceUrl = NamespaceUrl;
                DefaultLocale.NamespacePrefix = NamespacePrefix;
                DefaultLocale.WriteXml(writer);
            }

            if (OtherLocale != null && OtherLocale.Length > 0)
            {
                foreach (var otherLocale in OtherLocale)
                {
                    otherLocale.NamespacePrefix = NamespacePrefix;
                    otherLocale.NamespaceUrl = NamespaceUrl;
                    otherLocale.WriteXml(writer);
                }
            }

            if (String.IsNullOrEmpty(EnvironmentDescription) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "environmentDescription", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(EnvironmentDescription);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            if (String.IsNullOrEmpty(SupplementalInformation) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "supplementalInformation", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", @"http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(SupplementalInformation);
                writer.WriteEndElement();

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
            base.Parse(basePath, attributes);

            //public PT_Locale DefaultLocale { get; set; }
            if (!DefaultLocale.IsInitialized)
            {
                Dictionary<string, string>
                  defaultLocaleAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DefaultLocale/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (defaultLocaleAttributes.Count > 0)
                {
                    DefaultLocale.Parse($"{basePath}/DefaultLocale", defaultLocaleAttributes);
                }
            }

            //public PT_Locale[] OtherLocale { get; set; }
            Dictionary<string, string>
               otherLocaleAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherLocale[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (otherLocaleAttributes != null && otherLocaleAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    otherLocaleAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherLocale[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (otherLocaleAttributes != null && otherLocaleAttributes.Count > 0)
                    {
                        var otherLocale = new PT_Locale();
                        otherLocale.Parse($"{basePath}/OtherLocale[{i}]", otherLocaleAttributes);

                        var localOtherLocale = OtherLocale.ToList();
                        localOtherLocale.Add(otherLocale);
                        OtherLocale = localOtherLocale.ToArray();
                    }

                    i++;
                }
                while (otherLocaleAttributes != null && otherLocaleAttributes.Count > 0);
            }
            else
            {
                otherLocaleAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherLocale/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (otherLocaleAttributes.Count > 0)
                {
                    var otherLocale = new PT_Locale();
                    otherLocale.Parse($"{basePath}/OtherLocale", otherLocaleAttributes);

                    var localOtherLocale = OtherLocale.ToList();
                    localOtherLocale.Add(otherLocale);
                    OtherLocale = localOtherLocale.ToArray();
                }
            }

            //public string EnvironmentDescription { get; set; }
            if (attributes.ContainsKey($"{basePath}/EnvironmentDescription"))
            {
                EnvironmentDescription = attributes[$"{basePath}/EnvironmentDescription"];
            }

            //public string SupplementalInformation { get; set; }
            if (attributes.ContainsKey($"{basePath}/SupplementalInformation"))
            {
                SupplementalInformation = attributes[$"{basePath}/SupplementalInformation"];
            }

            IsInitialized = true;
        }
    }
}
