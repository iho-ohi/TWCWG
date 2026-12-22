using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
            ImageConstraints = Array.Empty<MD_Constraints>();
            Linkage = null;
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            //public string FileName { get; set; }
            writer.WriteStartElement(NamespacePrefix, "fileName", NamespaceUrl);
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
                writer.WriteStartElement(NamespacePrefix, "fileDescription", NamespaceUrl);
                writer.WriteStartElement("gco", "CharacterString", "http://standards.iso.org/iso/19115/-3/gco/1.0");
                writer.WriteString(FileDescription);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            //public string FileType { get; set; }
            if (string.IsNullOrEmpty(FileType))
            {
                writer.WriteStartElement(NamespacePrefix, "fileType", NamespaceUrl);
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
                    writer.WriteStartElement(NamespacePrefix, "imageConstraints", NamespaceUrl);
                    imageConstraints.NamespacePrefix = "mri";
                    imageConstraints.NamespaceUrl = @"http://standards.iso.org/iso/19115/-3/mri/1.0";
                    imageConstraints.WriteXml(writer);
                    writer.WriteEndElement();
                }
            }

            //public CI_OnlineResource? Linkage { get; set; }
            if (Linkage != null)
            {
                writer.WriteStartElement(NamespacePrefix, "linkage", NamespaceUrl);

                Linkage.NamespacePrefix = NamespacePrefix;
                Linkage.NamespaceUrl = NamespaceUrl;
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
                var localImageConstraints = ImageConstraints.ToList();

                do
                {
                    imageConstraintsAttributes =
                        attributes.Where(itm => itm.Key.Contains($"{basePath}/ImageConstraints[{i}]")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (imageConstraintsAttributes != null && imageConstraintsAttributes.Count > 0)
                    {
                        var imgConstraints = new MD_Constraints();
                        imgConstraints.Parse($"{basePath}/ImageConstraints[{i}]", imageConstraintsAttributes);

                        localImageConstraints.Add(imgConstraints);
                    }

                    i++;
                }
                while (imageConstraintsAttributes != null && imageConstraintsAttributes.Count > 0);

                ImageConstraints = localImageConstraints.ToArray();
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
    }
}
