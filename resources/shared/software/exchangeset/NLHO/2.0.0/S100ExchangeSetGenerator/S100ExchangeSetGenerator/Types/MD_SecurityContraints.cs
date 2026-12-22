using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_SecurityContraints : MD_Constraints, IMD_SecurityContraints
    {
        public MD_ClassificationCodeEnum? Classification { get; set; }
        public string UserNote { get; set; }
        public string ClassificationSystem { get; set; }
        public string HandlingDescription { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_SecurityContraints()
        {
            Classification = null;
            UserNote = string.Empty;
            ClassificationSystem = string.Empty;
            HandlingDescription = string.Empty;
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

            var classificationNode = node.SelectSingleNode("Classification", xmlNamespaceManager);
            if (classificationNode != null && Classification != null)
            {
                classificationNode.InnerText = Classification.ToString() ?? "";
            }

            var userNoteNode = node.SelectSingleNode("UserNote", xmlNamespaceManager);
            if (userNoteNode != null && !String.IsNullOrEmpty(UserNote))
            {
                userNoteNode.InnerText = UserNote;
            }

            var classificationSystemNode = node.SelectSingleNode("ClassificationSystem", xmlNamespaceManager);
            if (classificationSystemNode != null && !String.IsNullOrEmpty(ClassificationSystem))
            {
                classificationSystemNode.InnerText = ClassificationSystem;
            }

            var handlingDescriptionNode = node.SelectSingleNode("HandlingDescription", xmlNamespaceManager);
            if (handlingDescriptionNode != null && !String.IsNullOrEmpty(HandlingDescription))
            {
                handlingDescriptionNode.InnerText = HandlingDescription;
            }

            return true;
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("MD_SecurityContraints", writer);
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

            //public MD_ClassificationCode Classification { get; set; }
            writer.WriteStartElement(NamespacePrefix, "classification", NamespaceUri);
            if (Classification != null)
            {
                writer.WriteAttributeString("codeList", @"http://standards.iso.org/iso/19115/resources/Codelists/cat/codelists.xml@MD_ClassificationCode");
                writer.WriteAttributeString("codeListValue", Classification.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteString(Classification.ToString()?.LastPart(".").ToCamelCase());
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", "http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string UserNote { get; set; }
            if (String.IsNullOrEmpty(UserNote) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "userNote", NamespaceUri);
                writer.WriteString(UserNote);
                writer.WriteEndElement();
            }

            //public string ClassificationSystem { get; set; }
            if (String.IsNullOrEmpty(ClassificationSystem) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "classificationSystem", NamespaceUri);
                writer.WriteString(ClassificationSystem);
                writer.WriteEndElement();
            }

            //public string HandlingDescription { get; set; }
            if (String.IsNullOrEmpty(HandlingDescription) == false)
            {
                writer.WriteStartElement(NamespacePrefix, "handlingDescription", NamespaceUri);
                writer.WriteString(HandlingDescription);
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

            //public MD_ClassificationCode Classification { get; set; }
            if (attributes.ContainsKey($"{basePath}/Classification") && !String.IsNullOrEmpty(attributes[$"{basePath}/Classification"]))
            {
                Classification = Enum.Parse<MD_ClassificationCodeEnum>(attributes[$"{basePath}/Classification"], true);
            }

            //public string UserNote { get; set; }
            if (attributes.ContainsKey($"{basePath}/UserNote"))
            {
                UserNote = attributes[$"{basePath}/UserNote"];
            }

            //public string ClassificationSystem { get; set; }
            if (attributes.ContainsKey($"{basePath}/ClassificationSystem"))
            {
                ClassificationSystem = attributes[$"{basePath}/ClassificationSystem"];
            }

            //public string HandlingDescription { get; set; }
            if (attributes.ContainsKey($"{basePath}/HandlingDescription"))
            {
                HandlingDescription = attributes[$"{basePath}/HandlingDescription"];
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            base.Reset();
            Classification = null;
            UserNote = string.Empty;
            ClassificationSystem = string.Empty;
            HandlingDescription = string.Empty;
        }
    }
}
