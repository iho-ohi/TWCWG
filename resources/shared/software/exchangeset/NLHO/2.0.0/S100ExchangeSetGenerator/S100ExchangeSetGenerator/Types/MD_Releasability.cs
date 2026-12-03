using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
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
            Addressee = [];
            Statement = string.Empty;
            DisseminationConstraints = [];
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

            var addresseeNode = node.SelectSingleNode("Addressee", xmlNamespaceManager);
            if (addresseeNode != null && Addressee != null && Addressee.Length > 0 && addresseeNode.ParentNode != null)
            {
                bool first = true;
                foreach (var addresseeItem in Addressee)
                {
                    if (!first)
                    {
                        XmlNode tempNode = addresseeNode.CloneNode(true);
                        addresseeItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        addresseeNode.ParentNode?.InsertAfter(tempNode, addresseeNode);
                    }
                    else
                    {
                        addresseeItem.LoadDataIntoTemplateNode(ref addresseeNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var statementNode = node.SelectSingleNode("Statement", xmlNamespaceManager);
            if (statementNode != null && !String.IsNullOrEmpty(Statement))
            {
                statementNode.InnerText = Statement;
            }

            var disseminationConstraintsNode = node.SelectSingleNode("DisseminationConstraints", xmlNamespaceManager);
            if (disseminationConstraintsNode != null && DisseminationConstraints != null && DisseminationConstraints.Length > 0 && disseminationConstraintsNode.ParentNode != null)
            {
                bool first = true;
                foreach (var disseminationConstraintsItem in DisseminationConstraints)
                {
                    if (!first)
                    {
                        var tempNode = disseminationConstraintsNode.CloneNode(true);
                        tempNode.InnerText = disseminationConstraintsItem.ToString() ?? "";
                        disseminationConstraintsNode.ParentNode?.InsertAfter(tempNode, disseminationConstraintsNode);
                    }
                    else
                    {
                        disseminationConstraintsNode.InnerText = disseminationConstraintsItem.ToString() ?? "";
                        first = false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <exception cref="NotImplementedException"></exception>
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            //public CI_Responsibility[] Addressee { get; set; }
            if (Addressee != null && Addressee.Length > 0)
            {
                foreach (var addressee in Addressee)
                {
                    writer.WriteStartElement(NamespacePrefix, "addressee", NamespaceUri);
                    addressee.NamespacePrefix = "mri";
                    addressee.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/mri/1.0";
                    addressee.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public string Statement { get; set; }
            if (string.IsNullOrEmpty(Statement))
            {
                writer.WriteStartElement(NamespacePrefix, "statement", NamespaceUri);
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
                    writer.WriteStartElement(NamespacePrefix, "disseminationConstraints", NamespaceUri);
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

                do
                {
                    addresseeAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Addressee[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (addresseeAttributes != null && addresseeAttributes.Count > 0)
                    {
                        if (Addressee.Length > i)
                        {
                            Addressee[i].Parse($"{basePath}/Addressee[{i}]", addresseeAttributes);
                        }
                        else
                        {
                            var ciResponsibility = new CI_Responsibility();
                            ciResponsibility.Parse($"{basePath}/Addressee[{i}]", addresseeAttributes);

                            var localAddressee = Addressee.ToList();
                            localAddressee.Add(ciResponsibility);
                            Addressee = localAddressee.ToArray();
                        }
                    }

                    i++;
                }
                while (addresseeAttributes != null && addresseeAttributes.Count > 0);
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

                do
                {
                    if (disseminationConstraintsAttributes.ContainsKey($"{basePath}/DisseminationConstraints[{i}]"))
                    {
                        disseminationConstraints =
                            disseminationConstraintsAttributes.Where(itm => itm.Key.Contains($"{basePath}/DisseminationConstraints[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(disseminationConstraints))
                        {
                            var restrictionCodeEnum = Enum.Parse<MD_RestrictionCodeEnum>(disseminationConstraints, true);

                            if (DisseminationConstraints.Length > i)
                            {
                                DisseminationConstraints[i] = restrictionCodeEnum;
                            }
                            else
                            {
                                var localDisseminationConstraints = DisseminationConstraints.ToList();
                                localDisseminationConstraints.Add(restrictionCodeEnum);
                                DisseminationConstraints = localDisseminationConstraints.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (disseminationConstraintsAttributes.ContainsKey($"{basePath}/DisseminationConstraints[{i}]"));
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

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            Addressee = [];
            Statement = string.Empty;
            DisseminationConstraints = [];
        }
    }
}
