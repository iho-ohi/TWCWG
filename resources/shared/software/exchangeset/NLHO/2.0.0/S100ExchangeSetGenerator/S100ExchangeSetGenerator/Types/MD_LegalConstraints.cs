using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_LegalConstraints : MD_Constraints, IMD_LegalConstraints
    {
        public MD_RestrictionCodeEnum[] AccessConstraints { get; set; }
        public MD_RestrictionCodeEnum[] UserConstraints { get; set; }
        public string[] OtherConstraints { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_LegalConstraints()
        {
            AccessConstraints = [];  
            UserConstraints = [];
            OtherConstraints = [];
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





            return true;
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("MD_LegalConstraints", writer);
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

            base.WriteXml("", writer, false);

            //public MD_RestrictionCodeEnum[] AccessConstraints { get; set; }
            if (AccessConstraints != null && AccessConstraints.Length > 0)
            {
                foreach (var accessConstraint in AccessConstraints)
                {
                    writer.WriteStartElement(NamespacePrefix, "accessConstraints", NamespaceUri);

                    writer.WriteAttributeString("codeList", @"http://standards.iso.org/iso/19115/resources/Codelists/cat/codelists.xml@MD_RestrictionCode");
                    writer.WriteAttributeString("codeListValue", accessConstraint.ToString()?.LastPart(".").ToCamelCase());
                    writer.WriteString(accessConstraint.ToString()?.LastPart(".").ToCamelCase());

                    writer.WriteEndElement();
                }
            }

            //public MD_RestrictionCodeEnum[] UserConstraints { get; set; }
            if (UserConstraints != null && UserConstraints.Length > 0)
            {
                foreach (var userConstraint in UserConstraints)
                {
                    writer.WriteStartElement(NamespacePrefix, "userConstraints", NamespaceUri);

                    writer.WriteAttributeString("codeList", @"http://standards.iso.org/iso/19115/resources/Codelists/cat/codelists.xml@MD_RestrictionCode");
                    writer.WriteAttributeString("codeListValue", userConstraint.ToString()?.LastPart(".").ToCamelCase());
                    writer.WriteString(userConstraint.ToString()?.LastPart(".").ToCamelCase());

                    writer.WriteEndElement();
                }
            }

            //public string[] OtherConstraints { get; set; }
            if (OtherConstraints != null && OtherConstraints.Length > 0)
            {
                foreach(var otherConstraint in OtherConstraints)
                {
                    writer.WriteStartElement(NamespacePrefix, "otherConstraints", NamespaceUri);
                    writer.WriteString(otherConstraint);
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
            base.Parse(basePath, attributes);

            //public MD_RestrictionCodeEnum[] AccessConstraints { get; set; }
            Dictionary<string, string>
               accessConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/AccessConstraints[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (accessConstraintsAttributes != null && accessConstraintsAttributes.Count > 0)
            {
                string accessConstraintsValue = string.Empty;
                short i = 0;
                do
                {
                    if (accessConstraintsAttributes.ContainsKey($"{basePath}/AccessConstraints[{i}]"))
                    {
                        accessConstraintsValue =
                            accessConstraintsAttributes.Where(itm => itm.Key.Contains($"{basePath}/AccessConstraints[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(accessConstraintsValue))
                        {
                            if (AccessConstraints.Length > i)
                            {
                                AccessConstraints[i] = Enum.Parse<MD_RestrictionCodeEnum>(accessConstraintsValue);
                            }
                            else
                            {
                                var localAccessConstraints = AccessConstraints.ToList();
                                localAccessConstraints.Add(Enum.Parse<MD_RestrictionCodeEnum>(accessConstraintsValue));
                                AccessConstraints = localAccessConstraints.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (accessConstraintsAttributes.ContainsKey($"{basePath}/AccessConstraints[{i}]"));
            }
            else
            {
                accessConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/AccessConstraints/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (accessConstraintsAttributes.Count > 0)
                {
                    var accessConstraintsValue =
                            accessConstraintsAttributes.Where(itm => itm.Key.Contains($"{basePath}/AccessConstraints"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(accessConstraintsValue))
                    {
                        var localAccessConstraints = AccessConstraints.ToList();
                        localAccessConstraints.Add(Enum.Parse<MD_RestrictionCodeEnum>(accessConstraintsValue));
                        AccessConstraints = localAccessConstraints.ToArray();
                    }
                }
            }

            //public MD_RestrictionCodeEnum[] UserConstraints { get; set; }
            Dictionary<string, string>
                userConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/UserConstraints[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (userConstraintsAttributes != null && userConstraintsAttributes.Count > 0)
            {
                string userConstraintsValue = string.Empty;
                short i = 0;
                do
                {
                    if (userConstraintsAttributes.ContainsKey($"{basePath}/UserConstraints[{i}]"))
                    {
                        userConstraintsValue =
                            userConstraintsAttributes.Where(itm => itm.Key.Contains($"{basePath}/UserConstraints[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(userConstraintsValue))
                        {
                            if (UserConstraints.Length > i)
                            {
                                UserConstraints[i] = Enum.Parse<MD_RestrictionCodeEnum>(userConstraintsValue);
                            }
                            else
                            {
                                var localUserConstraints = UserConstraints.ToList();
                                localUserConstraints.Add(Enum.Parse<MD_RestrictionCodeEnum>(userConstraintsValue));
                                UserConstraints = localUserConstraints.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (userConstraintsAttributes.ContainsKey($"{basePath}/UserConstraints[{i}]"));
            }
            else
            {
                userConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/UserConstraints/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (userConstraintsAttributes.Count > 0)
                {
                    var userConstraintsValue =
                           userConstraintsAttributes.Where(itm => itm.Key.Contains($"{basePath}/UserConstraints"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(userConstraintsValue))
                    {
                        var localUserConstraints = UserConstraints.ToList();
                        localUserConstraints.Add(Enum.Parse<MD_RestrictionCodeEnum>(userConstraintsValue));
                        UserConstraints = localUserConstraints.ToArray();
                    }
                }
            }

            //public string[] OtherConstraints { get; set; }
            Dictionary<string, string>
                otherConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherConstraints[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (otherConstraintsAttributes != null && otherConstraintsAttributes.Count > 0)
            {
                string otherConstraintsValue = string.Empty;
                short i = 0;
                do
                {
                    if (otherConstraintsAttributes.ContainsKey($"{basePath}/OtherConstraints[{i}]"))
                    {
                        otherConstraintsValue =
                            otherConstraintsAttributes.Where(itm => itm.Key.Contains($"{basePath}/OtherConstraints[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(otherConstraintsValue))
                        {
                            if (OtherConstraints.Length > i)
                            {
                                OtherConstraints[i] = otherConstraintsValue;
                            }
                            else
                            {
                                var localOtherConstraints = OtherConstraints.ToList();
                                localOtherConstraints.Add(otherConstraintsValue);
                                OtherConstraints = localOtherConstraints.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (otherConstraintsAttributes.ContainsKey($"{basePath}/OtherConstraints[{i}]"));
            }
            else
            {
                otherConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/OtherConstraints/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (otherConstraintsAttributes.Count > 0) {
                    var otherConstraintsValue =
                               otherConstraintsAttributes.Where(itm => itm.Key.Contains($"{basePath}/OtherConstraints"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(otherConstraintsValue))
                    {
                        var localOtherConstraints = OtherConstraints.ToList();
                        localOtherConstraints.Add(otherConstraintsValue);
                        OtherConstraints = localOtherConstraints.ToArray();
                    }
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            base.Reset();
            AccessConstraints = [];
            UserConstraints = [];
            OtherConstraints = [];
        }
    }
}
