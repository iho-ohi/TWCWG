using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
            UseLimitation = Array.Empty<string>();
            ConstraintApplicationScope = null;
            Graphic = Array.Empty<MD_BrowseGraphic>();
            Reference = Array.Empty<CI_Citation>();
            Releasability = null;
            ResponsibleParty = Array.Empty<CI_Responsibility>();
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            //public string[] UseLimitation { get; set; }
            if (UseLimitation != null && UseLimitation.Length > 0)
            {
                foreach (var useLimitation in UseLimitation)
                {
                    writer.WriteStartElement(NamespacePrefix, "useLimitation", NamespaceUrl);
                    writer.WriteString(useLimitation);
                    writer.WriteEndElement();
                }
            }

            //public MD_Scope? ConstraintApplicationScope { get; set; }
            if (ConstraintApplicationScope != null)
            {
                writer.WriteStartElement(NamespacePrefix, "constraintApplicationScope", NamespaceUrl);

                ConstraintApplicationScope.NamespacePrefix = NamespacePrefix;
                ConstraintApplicationScope.NamespaceUrl = NamespaceUrl;
                ConstraintApplicationScope.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public MD_BrowseGraphic[] Graphic { get; set; }
            if (Graphic != null && Graphic.Length > 0)
            {
                foreach (var graphic in Graphic)
                {
                    writer.WriteStartElement(NamespacePrefix, "graphic", NamespaceUrl);
                    graphic.NamespacePrefix = NamespacePrefix;
                    graphic.NamespaceUrl = NamespaceUrl;
                    graphic.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public CI_Citation[] Reference { get; set; }
            if (Reference != null && Reference.Length > 0)
            {
                foreach (var reference in Reference)
                {
                    writer.WriteStartElement(NamespacePrefix, "reference", NamespaceUrl);
                    reference.NamespacePrefix = NamespacePrefix;
                    reference.NamespaceUrl = NamespaceUrl;
                    reference.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public MD_Releasability? Releasability { get; set; }
            if (Releasability != null)
            {
                writer.WriteStartElement(NamespacePrefix, "releasability", NamespaceUrl);

                Releasability.NamespacePrefix = NamespacePrefix;
                Releasability.NamespaceUrl = NamespaceUrl;
                Releasability.WriteXml(writer);

                writer.WriteEndElement();
            }

            //public CI_Responsibility[] ResponsibleParty { get; set; }
            if (ResponsibleParty != null && ResponsibleParty.Length > 0)
            {
                foreach (var responsibleParty in ResponsibleParty)
                {
                    writer.WriteStartElement(NamespacePrefix, "responsibleParty", NamespaceUrl);
                    responsibleParty.NamespacePrefix = NamespacePrefix;
                    responsibleParty.NamespaceUrl = NamespaceUrl;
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

            if (useLimitationAttributes != null && useLimitationAttributes.Count() > 0)
            {
                string useLimitationValue = string.Empty;
                short i = 0;
                var localUseLimitation = UseLimitation.ToList();
                do
                {
                    if (useLimitationAttributes.ContainsKey($"{basePath}/UseLimitation[{i}]"))
                    {
                        useLimitationValue =
                            useLimitationAttributes.Where(itm => itm.Key.Contains($"{basePath}/UseLimitation[{i}]"))?.First().Value ?? "";

                        if (String.IsNullOrEmpty(useLimitationValue) == false)
                        {
                            localUseLimitation.Add(useLimitationValue);
                        }

                        i++;
                    }
                }
                while (useLimitationAttributes.ContainsKey($"{basePath}/UseLimitation[{i}]"));
                UseLimitation = localUseLimitation.ToArray();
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
            if (ConstraintApplicationScope == null || ConstraintApplicationScope.IsInitialized == false)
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
                var localGraphic = Graphic.ToList();
                do
                {
                    graphicAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Graphic[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (graphicAttributes != null && graphicAttributes.Count > 0)
                    {
                        var browseGraphicLocal = new MD_BrowseGraphic();
                        browseGraphicLocal.Parse($"{basePath}/OtherLocale[{i}]", graphicAttributes);

                        localGraphic.Add(browseGraphicLocal);
                    }

                    i++;
                }
                while (graphicAttributes != null && graphicAttributes.Count > 0);
                Graphic = localGraphic.ToArray();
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
                var localReference = Reference.ToList();
                do
                {
                    referenceAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/Reference[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (referenceAttributes != null && referenceAttributes.Count > 0)
                    {
                        var citationLocal = new CI_Citation();
                        citationLocal.Parse($"{basePath}/Reference[{i}]", referenceAttributes);

                        localReference.Add(citationLocal);
                    }

                    i++;
                }
                while (referenceAttributes != null && referenceAttributes.Count > 0);
                Reference = localReference.ToArray();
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
                var localResponsibleParty = ResponsibleParty.ToList();
                do
                {
                    responsiblePartyAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ResponsibleParty[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (responsiblePartyAttributes != null && responsiblePartyAttributes.Count > 0)
                    {
                        var responsibilityLocal = new CI_Responsibility();
                        responsibilityLocal.Parse($"{basePath}/ResponsibleParty[{i}]", responsiblePartyAttributes);

                        localResponsibleParty.Add(responsibilityLocal);
                    }

                    i++;
                }
                while (responsiblePartyAttributes != null && responsiblePartyAttributes.Count > 0);
                ResponsibleParty = localResponsibleParty.ToArray();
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
    }
}
