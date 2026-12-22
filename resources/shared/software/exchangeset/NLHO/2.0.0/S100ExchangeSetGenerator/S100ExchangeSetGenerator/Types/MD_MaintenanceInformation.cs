using NetTopologySuite.Utilities;
using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Types
{
    public class MD_MaintenanceInformation : XmlAssist, IMD_MaintenanceInformation
    {
        /// <summary>
        ///     Frequency with which changes and additions are made to the resource after the initial resource is completed
        /// </summary>
        public MD_MaintenanceFrequencyCodeEnum? MaintenanceAndUpdateFrequency { get; set; }

        /// <summary>
        ///     Date information associated wtih maintenance of the resource
        /// </summary>
        public DateTime MaintenanceDate { get; set; }

        /// <summary>
        ///     Maintenance period other than those defined
        /// </summary>
        public TM_PeriodDuration? UserDefinedMaintenanceFrequency { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MD_Scope[] MaintenanceScope { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public string[] MaintenanceNote { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CI_Responsibility[] Contact { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public MD_MaintenanceInformation()
        {
            MaintenanceAndUpdateFrequency = null;
            MaintenanceDate = DateTime.MinValue;
            UserDefinedMaintenanceFrequency = null;
            MaintenanceScope = [];
            MaintenanceNote = [];
            Contact = [];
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

            var maintenanceAndUpdateFrequencyNode = node.SelectSingleNode("MaintenanceAndUpdateFrequency", xmlNamespaceManager);
            if (maintenanceAndUpdateFrequencyNode != null && MaintenanceAndUpdateFrequency != null)
            {
                maintenanceAndUpdateFrequencyNode.InnerText = MaintenanceAndUpdateFrequency.ToString() ?? "";
            }

            var maintenanceDate = node.SelectSingleNode("MaintenanceDate", xmlNamespaceManager);
            if (maintenanceDate != null && MaintenanceDate != DateTime.MinValue)
            {
                maintenanceDate.InnerText = MaintenanceDate.ToString();
            }

            var userDefinedMaintenanceFrequencyNode = node.SelectSingleNode("UserDefinedMaintenanceFrequency", xmlNamespaceManager);
            if (userDefinedMaintenanceFrequencyNode  != null && UserDefinedMaintenanceFrequency != null)
            {
                UserDefinedMaintenanceFrequency.LoadDataIntoTemplateNode(ref userDefinedMaintenanceFrequencyNode, xmlNamespaceManager);
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public override void ReadXml(XmlReader reader)
        {
            if (reader.IsEmptyElement)
            {
                reader.Read();
                return;
            }

            reader.ReadStartElement();
            if (reader.IsEmptyElement)
            {
                reader.Read();
                reader.ReadEndElement();
                return;
            }

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    reader.Read();
                    continue;
                }

                switch (reader.LocalName)
                {
                    case "maintenanceAndUpdateFrequency":
                        var frequency = reader.ReadElementContentAsString();
                        if (!String.IsNullOrEmpty(frequency))
                        {
                            MaintenanceAndUpdateFrequency = Enum.Parse<MD_MaintenanceFrequencyCodeEnum>(frequency);
                        }
                        break;

                    case "maintenanceDate":
                        MaintenanceDate = reader.ReadElementContentAsDateTime();
                        break;

                    case "userDefinedMaintenanceFrequency":
                        UserDefinedMaintenanceFrequency = new TM_PeriodDuration
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        UserDefinedMaintenanceFrequency.ReadXml(reader);
                        break;

                    case "maintenanceScope":
                        var scopes = MaintenanceScope.ToList();
                        var scope = new MD_Scope
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        scopes.Add(scope);
                        MaintenanceScope = scopes.ToArray();
                        break;

                    case "maintenanceNote":
                        var notes = MaintenanceNote.ToList();
                        var note = reader.ReadElementContentAsString();
                        notes.Add(note);
                        MaintenanceNote = notes.ToArray();
                        break;

                    case "contact":
                        var contacts = Contact.ToList();
                        var contact = new CI_Responsibility
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        contact.ReadXml(reader);
                        contacts.Add(contact);
                        Contact = contacts.ToArray();
                        break;

                    default:
                        reader.Skip();
                        break;

                }
            }

            reader.ReadEndElement();
        }

        /// <summary>
        ///     Writes Xml
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            WriteXml("MD_MaintenanceInformation", writer);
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

            if (MaintenanceAndUpdateFrequency != null)
            {
                writer.WriteStartElement(NamespacePrefix, "maintenanceAndUpdateFrequency", NamespaceUri);
                writer.WriteString(MaintenanceAndUpdateFrequency.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            if (MaintenanceDate != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "maintenanceDate", NamespaceUri);
                writer.WriteString(MaintenanceDate.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();
            }

            if (UserDefinedMaintenanceFrequency != null)
            {
                writer.WriteStartElement(NamespacePrefix, "userDefinedMaintenanceFrequency", NamespaceUri);

                UserDefinedMaintenanceFrequency.NamespacePrefix = "gco";
                UserDefinedMaintenanceFrequency.NamespaceUri = "http://standards.iso.org/iso/19115/-3/gco/1.0";
                UserDefinedMaintenanceFrequency.WriteXml(writer);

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
            if (attributes != null && attributes.Count > 0)
            {
                if (attributes.ContainsKey($"{basePath}/MaintenanceAndUpdateFrequency") && !String.IsNullOrEmpty(attributes[$"{basePath}/MaintenanceAndUpdateFrequency"]))
                {
                    MaintenanceAndUpdateFrequency = Enum.Parse<MD_MaintenanceFrequencyCodeEnum>(attributes[$"{basePath}/MaintenanceAndUpdateFrequency"]);
                }

                if (attributes.ContainsKey($"{basePath}/MaintenanceDate"))
                {
                    var maintenanceDateString = attributes[$"{basePath}/MaintenanceDate"];
                    if (DateTime.TryParse(maintenanceDateString, out var maintenanceDate))
                    {
                        MaintenanceDate = maintenanceDate;
                    }
                }

                if (attributes.ContainsKey($"{basePath}/UserDefinedMaintenanceFrequency"))
                {
                    Dictionary<string, string>
                        userDefinedMaintenanceFrequency = attributes.Where(itm => itm.Key.Contains($"{basePath}/UserDefinedMaintenanceFrequency/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                    UserDefinedMaintenanceFrequency = new TM_PeriodDuration();
                    UserDefinedMaintenanceFrequency.Parse($"{basePath}/UserDefinedMaintenanceFrequency", userDefinedMaintenanceFrequency);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            MaintenanceAndUpdateFrequency = null;
            MaintenanceDate = DateTime.MinValue;
            UserDefinedMaintenanceFrequency = null;
            MaintenanceScope = [];
            MaintenanceNote = [];
            Contact = [];
        }
    }
}
