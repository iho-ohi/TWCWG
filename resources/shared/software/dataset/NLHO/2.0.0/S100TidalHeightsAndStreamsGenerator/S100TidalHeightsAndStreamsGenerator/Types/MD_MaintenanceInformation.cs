using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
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
            MaintenanceScope = Array.Empty<MD_Scope>();
            MaintenanceNote = Array.Empty<string>();
            Contact = Array.Empty<CI_Responsibility>();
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            if (MaintenanceAndUpdateFrequency != null)
            {
                writer.WriteStartElement(NamespacePrefix, "maintenanceAndUpdateFrequency", NamespaceUrl);
                writer.WriteString(MaintenanceAndUpdateFrequency.ToString()?.LastPart(".").ToCamelCase());
                writer.WriteEndElement();
            }

            if (MaintenanceDate != DateTime.MinValue)
            {
                writer.WriteStartElement(NamespacePrefix, "maintenanceDate", NamespaceUrl);
                writer.WriteString(MaintenanceDate.ToString("yyyy-MM-dd"));
                writer.WriteEndElement();
            }

            if (UserDefinedMaintenanceFrequency != null)
            {
                writer.WriteStartElement(NamespacePrefix, "userDefinedMaintenanceFrequency", NamespaceUrl);

                UserDefinedMaintenanceFrequency.NamespacePrefix = "gco";
                UserDefinedMaintenanceFrequency.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/gco/1.0";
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
            if (attributes != null && attributes.Count() > 0)
            {
                if (attributes.ContainsKey($"{basePath}/MaintenanceAndUpdateFrequency"))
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
    }
}
