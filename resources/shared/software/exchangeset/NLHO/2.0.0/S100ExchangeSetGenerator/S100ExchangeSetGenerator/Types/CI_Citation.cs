using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class CI_Citation : XmlAssist, ICI_Citation
    {
        public string Title { get; set; }
        public string AlternateTitle { get; set; }
        public CI_Date? Date { get; set; }
        public string Edition { get; set; }
        public DateTime EditionDate { get; set; }
        public MD_Identifier Identifier { get; set; }
        public CI_Responsibility CitedResponsibleParty { get; set; }
        public CI_PresentationFormCodeEnum? PresentationForm { get; set; }


        public string Filename { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CI_Citation()
        {
            AlternateTitle = string.Empty;
            Title = string.Empty;
            Filename = string.Empty;
            Date = null;
            Edition = string.Empty;
            EditionDate = DateTime.MinValue;
            Identifier = new MD_Identifier();
            CitedResponsibleParty = new CI_Responsibility();
            PresentationForm = null;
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

            var titleNode = node.SelectSingleNode("Title", xmlNamespaceManager);
            if (titleNode != null && !String.IsNullOrEmpty(Title))
            {
                titleNode.InnerText = Title;
            }

            var alternateTitleNode = node.SelectSingleNode(AlternateTitle);
            if (alternateTitleNode != null && !String.IsNullOrEmpty(AlternateTitle))
            {
                alternateTitleNode.InnerText = Title;
            }

            var dateNode = node.SelectSingleNode("Date", xmlNamespaceManager);
            if (dateNode != null && Date != null)
            {
                Date.LoadDataIntoTemplateNode(ref dateNode, xmlNamespaceManager);
            }

            var editionNode = node.SelectSingleNode("Edition", xmlNamespaceManager);
            if (editionNode != null && !String.IsNullOrEmpty(Edition))
            {
                editionNode.InnerText = Edition;
            }

            var editionDateNode = node.SelectSingleNode("EditionDate", xmlNamespaceManager);
            if (editionDateNode != null && EditionDate != DateTime.MinValue)
            {
                editionDateNode.InnerText = EditionDate.ToString("yyyy-MM-dd");
            }

            var identifierNode = node.SelectSingleNode("Identifier", xmlNamespaceManager);
            if (identifierNode != null && Identifier != null)
            {
                Identifier.LoadDataIntoTemplateNode(ref identifierNode, xmlNamespaceManager);
            }

            var citedResponsiblePartyNode = node.SelectSingleNode("CitedResponsibleParty", xmlNamespaceManager);
            if (citedResponsiblePartyNode != null && CitedResponsibleParty != null)
            {
                CitedResponsibleParty.LoadDataIntoTemplateNode(ref citedResponsiblePartyNode, xmlNamespaceManager);
            }

            var presentationFormNode = node.SelectSingleNode("PresentationForm", xmlNamespaceManager);
            if (presentationFormNode !=null && PresentationForm != null)
            {
                presentationFormNode.InnerText = PresentationForm.ToString() ?? "";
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
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("CI_Citation", writer);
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

            if (Title != string.Empty)
            {
                writer.WriteStartElement(NamespacePrefix, "title", NamespaceUri);

                if (Filename != string.Empty)
                {
                    writer.WriteStartElement("gcx", "FileName", "http://standards.iso.org/iso/19115/-3/gcx/1.0");
                    writer.WriteAttributeString("src", Filename);
                }

                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0"); 
                writer.WriteString(Title);
                writer.WriteEndElement();

                if (Filename != string.Empty)
                {
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }

            if (Date != null)
            {
                writer.WriteStartElement(NamespacePrefix, "date", NamespaceUri);

                Date.NamespacePrefix = NamespacePrefix;
                Date.NamespaceUri = NamespaceUri;
                Date.WriteXml(writer);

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
            //public string Title { get; set; }
            if (attributes.ContainsKey($"{basePath}/Title"))
            {
                Title = attributes[$"{basePath}/Title"];
            }

            //public string FileName { get; set; }
            if (attributes.ContainsKey($"{basePath}/FileName"))
            {
                Filename = attributes[$"{basePath}/FileName"];
            }

            //public CI_Date Date { get; set; }
            if (Date == null || !Date.IsInitialized)
            {
                Dictionary<string, string>
                    dateAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Date/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (dateAttributes.Count > 0)
                {
                    Date = new CI_Date();
                    Date.Parse($"{basePath}/Date", dateAttributes);
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            AlternateTitle = string.Empty;
            Title = string.Empty;
            Filename = string.Empty;
            Date = null;
            Edition = string.Empty;
            EditionDate = DateTime.MinValue;
            Identifier = new MD_Identifier();
            CitedResponsibleParty = new CI_Responsibility();
            PresentationForm = null;
        }
    }
}
