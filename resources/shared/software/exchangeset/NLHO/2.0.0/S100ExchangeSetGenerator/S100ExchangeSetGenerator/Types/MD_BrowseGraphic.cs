using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_BrowseGraphic : XmlAssist, IMD_BrowseGraphic
    {
        public string FileName { get; set; }
        public string FileDescription { get; set; }
        public string FileType { get; set; }
        public MD_Constraints[] ImageConstraints { get; set; }
        public CI_OnlineResource? Linkage { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public MD_BrowseGraphic()
        {
            FileName= string.Empty;
            FileDescription= string.Empty;
            FileType= string.Empty;
            ImageConstraints = [];
            Linkage = null;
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

            var fileNameNode = node.SelectSingleNode("FileName", xmlNamespaceManager);
            if (fileNameNode != null && !String.IsNullOrEmpty(FileName))
            {
                fileNameNode.InnerText = FileName;
            }

            var fileDescriptionNode = node.SelectSingleNode("FileDescription", xmlNamespaceManager);
            if (fileDescriptionNode != null && !String.IsNullOrEmpty(FileDescription))
            {
                fileDescriptionNode.InnerText = FileDescription;
            }

            var fileTypeNode = node.SelectSingleNode("FileType", xmlNamespaceManager);
            if (fileTypeNode != null && !String.IsNullOrEmpty(FileType))
            {
                fileTypeNode.InnerText = FileType;
            }

            var imageConstraintsNode = node.SelectSingleNode("ImageConstraints", xmlNamespaceManager);
            if (imageConstraintsNode != null && ImageConstraints != null && ImageConstraints.Length > 0 && imageConstraintsNode.ParentNode != null)
            {
                bool first = true;
                foreach (var imageConstraintsItem in ImageConstraints)
                {
                    if (!first)
                    {
                        XmlNode tempNode = imageConstraintsNode.CloneNode(true);
                        imageConstraintsItem.LoadDataIntoTemplateNode(ref tempNode, xmlNamespaceManager);
                        imageConstraintsNode.ParentNode?.InsertAfter(tempNode, imageConstraintsNode);
                    }
                    else
                    {
                        imageConstraintsItem.LoadDataIntoTemplateNode(ref imageConstraintsNode, xmlNamespaceManager);
                        first = false;
                    }
                }
            }

            var linkageNode = node.SelectSingleNode("Linkage", xmlNamespaceManager);
            if (linkageNode != null && Linkage != null)
            {
                Linkage.LoadDataIntoTemplateNode(ref linkageNode, xmlNamespaceManager);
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
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("MD_BrowseGraphic", writer);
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

            //public string FileName { get; set; }
            writer.WriteStartElement(NamespacePrefix, "fileName", NamespaceUri);
            if (string.IsNullOrEmpty(FileName))
            {
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(FileName);
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "unknown");
            }
            writer.WriteEndElement();

            //public string FileDescription { get; set; }
            if (string.IsNullOrEmpty(FileDescription))
            {
                writer.WriteStartElement(NamespacePrefix, "fileDescription", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(FileDescription);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public string FileType { get; set; }
            if (string.IsNullOrEmpty(FileType))
            {
                writer.WriteStartElement(NamespacePrefix, "fileType", NamespaceUri);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(FileType);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public MD_Constraints[] ImageConstraints { get; set; }
            if (ImageConstraints != null && ImageConstraints.Length > 0)
            {
                foreach (var imageConstraints in ImageConstraints)
                {
                    writer.WriteStartElement(NamespacePrefix, "imageConstraints", NamespaceUri);
                    imageConstraints.NamespacePrefix = "mri";
                    imageConstraints.NamespaceUri = @"http://standards.iso.org/iso/19115/-3/mri/1.0";
                    imageConstraints.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public CI_OnlineResource? Linkage { get; set; }
            if (Linkage != null)
            {
                writer.WriteStartElement(NamespacePrefix, "linkage", NamespaceUri);

                Linkage.NamespacePrefix = NamespacePrefix;
                Linkage.NamespaceUri = NamespaceUri;
                Linkage.WriteXml(writer);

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
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public string FileName { get; set; }
            if (attributes.ContainsKey($"{basePath}/FileName"))
            {
                FileName = attributes[$"{basePath}/FileName"];
            }

            //public string FileDescription { get; set; }
            if (attributes.ContainsKey($"{basePath}/FileDescription"))
            {
                FileDescription = attributes[$"{basePath}/FileDescription"];
            }

            //public string FileType { get; set; }
            if (attributes.ContainsKey($"{basePath}/FileType"))
            {
                FileType = attributes[$"{basePath}/FileType"];
            }

            //public MD_Constraints[] ImageConstraints { get; set; }
            Dictionary<string, string>
               imageConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ImageConstraints[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (imageConstraintsAttributes != null && imageConstraintsAttributes.Count > 0)
            {
                short i = 0;

                do
                {
                    imageConstraintsAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ImageConstraints[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (imageConstraintsAttributes != null && imageConstraintsAttributes.Count > 0)
                    {
                        if (ImageConstraints.Length > i)
                        {
                            ImageConstraints[i].Parse($"{basePath}/ImageConstraints[{i}]", imageConstraintsAttributes);
                        }
                        else
                        {
                            var imgConstraints = new MD_Constraints();
                            imgConstraints.Parse($"{basePath}/ImageConstraints[{i}]", imageConstraintsAttributes);

                            var localImageConstraints = ImageConstraints.ToList();
                            localImageConstraints.Add(imgConstraints);
                            ImageConstraints = localImageConstraints.ToArray();
                        }
                    }

                    i++;
                }
                while (imageConstraintsAttributes != null && imageConstraintsAttributes.Count > 0);
            }
            else
            {
                imageConstraintsAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ImageConstraints/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (imageConstraintsAttributes.Count > 0)
                {
                    var imgConstraints = new MD_Constraints();
                    imgConstraints.Parse($"{basePath}/ImageConstraints", imageConstraintsAttributes);

                    var localImageConstraints = ImageConstraints.ToList();
                    localImageConstraints.Add(imgConstraints);
                    ImageConstraints = localImageConstraints.ToArray();
                }
            }

            //public CI_OnlineResource? Linkage { get; set; }
            if (Linkage == null || !Linkage.IsInitialized)
            {
                Dictionary<string, string>
                    linkageAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/Linkage/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (linkageAttributes.Count > 0)
                {
                    Linkage = new CI_OnlineResource();
                    Linkage.Parse($"{basePath}/Linkage", linkageAttributes);
                }
            }

            IsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            FileName = string.Empty;
            FileDescription = string.Empty;
            FileType = string.Empty;
            ImageConstraints = [];
            Linkage = null;
        }
    }
}
