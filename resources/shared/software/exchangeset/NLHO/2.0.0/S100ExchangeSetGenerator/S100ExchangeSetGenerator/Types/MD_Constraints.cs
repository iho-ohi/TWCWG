using S100ExchangeSetGenerator.Interface;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_Constraints : XmlAssist, IMD_Constraints
    {
        public string[] UseLimitation { get; set; }
        public MD_Scope? ConstraintApplicationScope { get; set; }
        public MD_BrowseGraphic[] Graphic { get; set; }
        public CI_Citation[] Reference { get; set; }
        public MD_Releasability? Releasability { get; set; }
        public CI_Responsibility[] ResponsibleParty { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_Constraints()
        {
            UseLimitation = [];
            ConstraintApplicationScope = null;
            Graphic = [];
            Reference = [];
            Releasability = null;
            ResponsibleParty = [];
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

            var useLimitationNode = node.SelectSingleNode("UseLimitation", xmlNamespaceManager);
            if (useLimitationNode != null && UseLimitation != null && UseLimitation.Length > 0 && useLimitationNode.ParentNode != null)
            {
                bool first = true;
                foreach (var useLimitationItem in UseLimitation)
                {
                    if (!first)
                    {
                        var tempNode = useLimitationNode.CloneNode(true);
                        tempNode.InnerText = useLimitationItem;
                        useLimitationNode.ParentNode?.InsertAfter(tempNode, useLimitationNode);
                    }
                    else
                    {
                        useLimitationNode.InnerText = useLimitationItem;
                        first = false;
                    }
                }
            }

            var constraintApplicationScopeNode = node.SelectSingleNode("ConstraintApplicationScope", xmlNamespaceManager);
            if (constraintApplicationScopeNode != null && ConstraintApplicationScope != null)
            {
                ConstraintApplicationScope.LoadDataIntoTemplateNode(ref constraintApplicationScopeNode, xmlNamespaceManager);
            }

            var graphicNode = node.SelectSingleNode("Graphic", xmlNamespaceManager);
            if (graphicNode != null && Graphic != null && Graphic.Length > 0 && graphicNode.ParentNode != null)
            {
                bool first = true;
                foreach (var graphicItem in Graphic)
                {
                    if (!first)
                    {
                        XmlNode tempNode = graphicNode.CloneNode(true);
                        graphicItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        graphicNode.ParentNode?.InsertAfter(tempNode, graphicNode);
                    }
                    else
                    {
                        graphicItem.LoadDataIntoTemplateNode(ref graphicNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var referenceNode = node.SelectSingleNode("Reference", xmlNamespaceManager);
            if (referenceNode != null && Reference != null && Reference.Length > 0 && referenceNode.ParentNode != null)
            {
                bool first = true;
                foreach (var referenceItem in Reference)
                {
                    if (!first)
                    {
                        XmlNode tempNode = referenceNode.CloneNode(true);
                        referenceItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        referenceNode.ParentNode?.InsertAfter(tempNode, referenceNode);
                    }
                    else
                    {
                        referenceItem.LoadDataIntoTemplateNode(ref referenceNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var releasabilityNode = node.SelectSingleNode("Releasability", xmlNamespaceManager);
            if (releasabilityNode != null && Releasability != null)
            {
                Releasability.LoadDataIntoTemplateNode(ref releasabilityNode, xmlNamespaceManager);
            }

            var responsiblePartyNode = node.SelectSingleNode("ResponsibleParty", xmlNamespaceManager);
            if (responsiblePartyNode != null && ResponsibleParty != null && ResponsibleParty.Length > 0 && responsiblePartyNode.ParentNode != null)
            {
                bool first = true;
                foreach (var responsiblePartyItem in ResponsibleParty)
                {
                    if (!first)
                    {
                        XmlNode tempNode = responsiblePartyNode.CloneNode(true);
                        responsiblePartyItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        responsiblePartyNode.ParentNode?.InsertAfter(tempNode, responsiblePartyNode);
                    }
                    else
                    {
                        responsiblePartyItem.LoadDataIntoTemplateNode(ref responsiblePartyNode, xmlNamespaceManager);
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
            WriteXml("MD_Constraints", writer);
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

            //public string[] UseLimitation { get; set; }
            if (UseLimitation != null && UseLimitation.Length > 0)
            {
                foreach (var useLimitation in UseLimitation)
                {
                    writer.WriteStartElement(NamespacePrefix, "useLimitation", NamespaceUri);
                    writer.WriteString(useLimitation);
                    writer.WriteEndElement();
                }
            }

            //public MD_Scope? ConstraintApplicationScope { get; set; }
            if (ConstraintApplicationScope != null)
            {
                writer.WriteStartElement(NamespacePrefix, "constraintApplicationScope", NamespaceUri);

                ConstraintApplicationScope.NamespacePrefix = NamespacePrefix;
                ConstraintApplicationScope.NamespaceUri = NamespaceUri;
                ConstraintApplicationScope.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public MD_BrowseGraphic[] Graphic { get; set; }
            if (Graphic != null && Graphic.Length > 0)
            {
                foreach (var graphic in Graphic)
                {
                    writer.WriteStartElement(NamespacePrefix, "graphic", NamespaceUri);
                    graphic.NamespacePrefix = NamespacePrefix;
                    graphic.NamespaceUri = NamespaceUri;
                    graphic.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public CI_Citation[] Reference { get; set; }
            if (Reference != null && Reference.Length > 0)
            {
                foreach (var reference in Reference)
                {
                    writer.WriteStartElement(NamespacePrefix, "reference", NamespaceUri);
                    reference.NamespacePrefix = NamespacePrefix;
                    reference.NamespaceUri = NamespaceUri;
                    reference.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_Releasability? Releasability { get; set; }
            if (Releasability != null)
            {
                writer.WriteStartElement(NamespacePrefix, "releasability", NamespaceUri);

                Releasability.NamespacePrefix = NamespacePrefix;
                Releasability.NamespaceUri = NamespaceUri;
                Releasability.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public CI_Responsibility[] ResponsibleParty { get; set; }
            if (ResponsibleParty != null && ResponsibleParty.Length > 0)
            {
                foreach (var responsibleParty in ResponsibleParty)
                {
                    writer.WriteStartElement(NamespacePrefix, "responsibleParty", NamespaceUri);
                    responsibleParty.NamespacePrefix = NamespacePrefix;
                    responsibleParty.NamespaceUri = NamespaceUri;
                    responsibleParty.WriteXml(writer);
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
            //public string[] UseLimitation { get; set; }
            Dictionary<string, string>
               useLimitationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/UseLimitation[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (useLimitationAttributes != null && useLimitationAttributes.Count > 0)
            {
                string useLimitationValue = string.Empty;
                short i = 0;
                do
                {
                    if (useLimitationAttributes.ContainsKey($"{basePath}/UseLimitation[{i}]"))
                    {
                        useLimitationValue =
                            useLimitationAttributes.Where(itm => itm.Key.Contains($"{basePath}/UseLimitation[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(useLimitationValue))
                        {
                            if (UseLimitation.Length > i)
                            {
                                UseLimitation[i] = useLimitationValue;
                            }
                            else
                            {
                                var localUseLimitation = UseLimitation.ToList();
                                localUseLimitation.Add(useLimitationValue);
                                UseLimitation = localUseLimitation.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (useLimitationAttributes.ContainsKey($"{basePath}/UseLimitation[{i}]"));
            }
            else
            {
                useLimitationAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/UseLimitation/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (useLimitationAttributes.Count > 0)
                {
                    var useLimitationValue =
                            useLimitationAttributes.Where(itm => itm.Key.Contains($"{basePath}/UseLimitation"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(useLimitationValue))
                    {
                        var localUseLimitation = UseLimitation.ToList();
                        localUseLimitation.Add(useLimitationValue);
                        UseLimitation = localUseLimitation.ToArray();
                    }
                }
            }

            //public MD_Scope? ConstraintApplicationScope { get; set; }
            if (ConstraintApplicationScope == null || !ConstraintApplicationScope.IsInitialized)
            {
                Dictionary<string, string>
                    constraintApplicationScopeAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ConstraintApplicationScope/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (constraintApplicationScopeAttributes.Count > 0)
                {
                    ConstraintApplicationScope = new MD_Scope();
                    ConstraintApplicationScope.Parse($"{basePath}/ConstraintApplicationScope", constraintApplicationScopeAttributes);
                }
            }

            //public MD_BrowseGraphic[] Graphic { get; set; }
            Dictionary<string, string>
               graphicAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Graphic[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (graphicAttributes != null && graphicAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    graphicAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Graphic[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (graphicAttributes != null && graphicAttributes.Count > 0)
                    {
                        if (Graphic.Length > i)
                        {
                            Graphic[i].Parse($"{basePath}/OtherLocale[{i}]", graphicAttributes);
                        }
                        else
                        {
                            var browseGraphicLocal = new MD_BrowseGraphic();
                            browseGraphicLocal.Parse($"{basePath}/Graphic[{i}]", graphicAttributes);

                            var localGraphic = Graphic.ToList();
                            localGraphic.Add(browseGraphicLocal);
                            Graphic = localGraphic.ToArray();
                        }
                    }

                    i++;
                }
                while (graphicAttributes != null && graphicAttributes.Count > 0);
            }
            else
            {
                graphicAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Graphic/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (graphicAttributes.Count > 0)
                {
                    var browseGraphicLocal = new MD_BrowseGraphic();
                    browseGraphicLocal.Parse($"{basePath}/Graphic", graphicAttributes);

                    var localGraphic = Graphic.ToList();
                    localGraphic.Add(browseGraphicLocal);
                    Graphic = localGraphic.ToArray();
                }
            }

            //public CI_Citation[] Reference { get; set; }
            Dictionary<string, string>
                referenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Reference[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (referenceAttributes != null && referenceAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    referenceAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Reference[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (referenceAttributes != null && referenceAttributes.Count > 0)
                    {
                        if (Reference.Length > i)
                        {
                            Reference[i].Parse($"{basePath}/Reference[{i}]", referenceAttributes);
                        }
                        else
                        {
                            var citationLocal = new CI_Citation();
                            citationLocal.Parse($"{basePath}/Reference[{i}]", referenceAttributes);

                            var localReference = Reference.ToList();
                            localReference.Add(citationLocal);
                            Reference = localReference.ToArray();
                        }
                    }

                    i++;
                }
                while (referenceAttributes != null && referenceAttributes.Count > 0);
            }
            else
            {
                referenceAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Reference/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (referenceAttributes.Count > 0)
                {
                    var citationLocal = new CI_Citation();
                    citationLocal.Parse($"{basePath}/Reference", referenceAttributes);

                    var localReference = Reference.ToList();
                    localReference.Add(citationLocal);
                    Reference = localReference.ToArray();
                }
            }

            //public MD_Releasability? Releasability { get; set; }
            if (Releasability == null || !Releasability.IsInitialized)
            {
                Dictionary<string, string>
                    releasabilityAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Releasability/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (releasabilityAttributes.Count > 0)
                {
                    Releasability = new MD_Releasability();
                    Releasability.Parse($"{basePath}/Releasability", releasabilityAttributes);
                }
            }

            //public CI_Responsibility[] ResponsibleParty { get; set; }
            Dictionary<string, string>
               responsiblePartyAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ResponsibleParty[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (responsiblePartyAttributes != null && responsiblePartyAttributes.Count > 0)
            {
                short i = 0;
                do
                {
                    responsiblePartyAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ResponsibleParty[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (responsiblePartyAttributes != null && responsiblePartyAttributes.Count > 0)
                    {
                        if (ResponsibleParty.Length > i)
                        {
                            ResponsibleParty[i].Parse($"{basePath}/ResponsibleParty[{i}]", responsiblePartyAttributes);
                        }
                        else
                        {
                            var responsibilityLocal = new CI_Responsibility();
                            responsibilityLocal.Parse($"{basePath}/ResponsibleParty[{i}]", responsiblePartyAttributes);

                            var localResponsibleParty = ResponsibleParty.ToList();
                            localResponsibleParty.Add(responsibilityLocal);
                            ResponsibleParty = localResponsibleParty.ToArray();
                        }
                    }

                    i++;
                }
                while (responsiblePartyAttributes != null && responsiblePartyAttributes.Count > 0);
            }
            else
            {
                responsiblePartyAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ResponsibleParty/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (responsiblePartyAttributes.Count > 0)
                {
                    var responsibilityLocal = new CI_Responsibility();
                    responsibilityLocal.Parse($"{basePath}/ResponsibleParty", responsiblePartyAttributes);

                    var localResponsibleParty = ResponsibleParty.ToList();
                    localResponsibleParty.Add(responsibilityLocal);
                    ResponsibleParty = localResponsibleParty.ToArray();
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            UseLimitation = [];
            ConstraintApplicationScope = null;
            Graphic = [];
            Reference = [];
            Releasability = null;
            ResponsibleParty = [];
        }
    }
}
