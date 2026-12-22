using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class EX_GeographicBoundingBox : EX_GeographicExtent, IEX_GeographicBoundingBox
    {
        public double WestBoundLongitude { get; set; }
        public double EastBoundLongitude { get; set; }
        public double NorthBoundLatitude { get; set; }
        public double SouthBoundLatitude { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public EX_GeographicBoundingBox()
        {
            WestBoundLongitude = 0.0;
            EastBoundLongitude = 0.0;
            NorthBoundLatitude = 0.0;
            SouthBoundLatitude = 0.0;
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
            WriteXml("EX_GeographicBoundingBox", writer);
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
            
            if (ExtentTypeCode != null)
            {
                writer.WriteStartElement("gex", "extentTypeCode", "http://standards.iso.org/iso/19115/-3/gex/1.0");
                writer.WriteString(ExtentTypeCode == true ? "true" : "false");
                writer.WriteEndElement();
            }

            writer.WriteStartElement(NamespacePrefix, "westBoundLongitude", NamespaceUrl);
            writer.WriteStartElement("gco", "Decimal", "http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(Math.Round(WestBoundLongitude, 2).ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "eastBoundLongitude", NamespaceUrl);
            writer.WriteStartElement("gco", "Decimal", "http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(Math.Round(EastBoundLongitude, 2).ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "southBoundLatitude", NamespaceUrl);
            writer.WriteStartElement("gco", "Decimal", "http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(Math.Round(SouthBoundLatitude, 2).ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "northBoundLatitude", NamespaceUrl);
            writer.WriteStartElement("gco", "Decimal", "http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(Math.Round(NorthBoundLatitude, 2).ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();
            writer.WriteEndElement();

            if (createRootElement)
            {
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="attributes"></param>
        /// <exception cref="NotImplementedException"></exception>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public double WestBoundLongitude { get; set; }
            if (attributes.ContainsKey($"{basePath}/WestBoundLongitude"))
            {
                if (double.TryParse(attributes[$"{basePath}/WestBoundLongitude"],
                    attributes[$"{basePath}/WestBoundLongitude"].ToString().Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), 
                    out double westBoundLongitude))
                {
                    WestBoundLongitude = westBoundLongitude;
                }
            }

            //public double EastBoundLongitude { get; set; }
            if (attributes.ContainsKey($"{basePath}/EastBoundLongitude"))
            {
                if (double.TryParse(attributes[$"{basePath}/EastBoundLongitude"], 
                    attributes[$"{basePath}/EastBoundLongitude"].ToString().Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), 
                    out double eastBoundLongitude))
                {
                    EastBoundLongitude = eastBoundLongitude;
                }
            }

            //public double NorthBoundLatitude { get; set; }
            if (attributes.ContainsKey($"{basePath}/NorthBoundLatitude"))
            {
                if (double.TryParse(attributes[$"{basePath}/NorthBoundLatitude"], 
                    attributes[$"{basePath}/NorthBoundLatitude"].ToString().Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), 
                    out double northBoundLatitude))
                {
                    NorthBoundLatitude = northBoundLatitude;
                }
            }

            //public double SouthBoundLatitude { get; set; }
            if (attributes.ContainsKey($"{basePath}/SouthBoundLatitude"))
            {
                if (double.TryParse(attributes[$"{basePath}/SouthBoundLatitude"], 
                    attributes[$"{basePath}/SouthBoundLatitude"].ToString().Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), 
                    out double southBoundLatitude))
                {
                    SouthBoundLatitude = southBoundLatitude;
                }
            }

            IsInitialized = true;
        }
    }
}
