using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_Releasability : XmlAssist, IMD_Releasability
    {
        public CI_Responsibility[] Addressee { get; set; }
        public string Statement { get; set; }
        public MD_RestrictionCodeEnum[] DisseminationConstraints { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_Releasability()
        {
            Addressee = Array.Empty<CI_Responsibility>();
            Statement = string.Empty;
            DisseminationConstraints = Array.Empty<MD_RestrictionCodeEnum>();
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
            WriteXml("MD_Releasability", writer);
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

            //public CI_Responsibility[] Addressee { get; set; }
            if (Addressee != null && Addressee.Length > 0)
            {
                foreach (var addressee in Addressee)
                {
                    writer.WriteStartElement(NamespacePrefix, "addressee", NamespaceUrl);
                    addressee.NamespacePrefix = "mri";
                    addressee.NamespaceUrl = @"http://standards.iso.org/iso/19115/-3/mri/1.0";
                    addressee.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public string Statement { get; set; }
            if (string.IsNullOrEmpty(Statement))
            {
                writer.WriteStartElement(NamespacePrefix, "statement", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(Statement);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public MD_RestrictionCodeEnum[] DisseminationConstraints { get; set; }
            if (DisseminationConstraints != null && DisseminationConstraints.Length > 0)
            {
                foreach (MD_RestrictionCodeEnum disseminationConstraints in DisseminationConstraints)
                {
                    writer.WriteStartElement(NamespacePrefix, "disseminationConstraints", NamespaceUrl);
                    writer.WriteString(disseminationConstraints.ToString().LastPart(".").ToCamelCase());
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
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public CI_Responsibility[] Addressee { get; set; }
            Dictionary<string, string>
               addresseeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Addressee[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (addresseeAttributes != null && addresseeAttributes.Count > 0)
            {
                short i = 0;
                var localAddressee = Addressee.ToList();

                do
                {
                    addresseeAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Addressee[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (addresseeAttributes != null && addresseeAttributes.Count > 0)
                    {
                        var ciResponsibility = new CI_Responsibility();
                        ciResponsibility.Parse($"{basePath}/Addressee[{i}]", addresseeAttributes);

                        localAddressee.Add(ciResponsibility);
                    }

                    i++;
                }
                while (addresseeAttributes != null && addresseeAttributes.Count > 0);

                Addressee = localAddressee.ToArray();
            }
            else
            {
                addresseeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Addressee/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (addresseeAttributes.Count > 0)
                {
                    var ciResponsibility = new CI_Responsibility();
                    ciResponsibility.Parse($"{basePath}/Addressee", addresseeAttributes);

                    var localAddressee = Addressee.ToList();
                    localAddressee.Add(ciResponsibility);
                    Addressee = localAddressee.ToArray();
                }
            }

            //public string Statement { get; set; }
            if (attributes.ContainsKey($"{basePath}/Statement"))
            {
                Statement = attributes[$"{basePath}/Statement"];
            }

            //public MD_RestrictionCodeEnum[] DisseminationConstraints { get; set; }
            Dictionary<string, string>
                disseminationConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DisseminationConstraints[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (disseminationConstraintsAttributes != null && disseminationConstraintsAttributes.Count > 0)
            {
                short i = 0;
                string disseminationConstraints = string.Empty;
                var localDisseminationConstraints = DisseminationConstraints.ToList();

                do
                {
                    if (disseminationConstraintsAttributes.ContainsKey($"{basePath}/DisseminationConstraints[{i}]"))
                    {
                        disseminationConstraints =
                            disseminationConstraintsAttributes.Where(itm => itm.Key.Contains($"{basePath}/DisseminationConstraints[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(disseminationConstraints))
                        {
                            var restrictionCodeEnum = Enum.Parse<MD_RestrictionCodeEnum>(disseminationConstraints, true);
                            localDisseminationConstraints.Add(restrictionCodeEnum);
                        }

                        i++;
                    }
                }
                while (disseminationConstraintsAttributes.ContainsKey($"{basePath}/DisseminationConstraints[{i}]"));

                DisseminationConstraints = localDisseminationConstraints.ToArray();
            }
            else
            {
                disseminationConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/DisseminationConstraints/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (disseminationConstraintsAttributes.Count > 0)
                {
                    var disseminationConstraints =
                            disseminationConstraintsAttributes.Where(itm => itm.Key.Contains($"{basePath}/DisseminationConstraints"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(disseminationConstraints))
                    {
                        var restrictionCodeEnum = Enum.Parse<MD_RestrictionCodeEnum>(disseminationConstraints, true);
                        var localDisseminationConstraints = DisseminationConstraints.ToList();
                        localDisseminationConstraints.Add(restrictionCodeEnum);
                        DisseminationConstraints = localDisseminationConstraints.ToArray();
                    }
                }
            }

            IsInitialized = true;
        }
    }
}
