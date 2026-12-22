using NetTopologySuite.Noding;
using S100ExchangeSetGenerator.Interface;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class EX_GeographicBoundingBox : EX_GeographicExtent, IEX_GeographicBoundingBox
    {
        public double WestBoundLongitude { get; set; } = Double.NaN;
        public double EastBoundLongitude { get; set; } = Double.NaN;
        public double NorthBoundLatitude { get; set; } = Double.NaN;
        public double SouthBoundLatitude { get; set; } = Double.NaN;

        /// <summary>
        /// 
        /// </summary>
        public EX_GeographicBoundingBox()
        {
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

            var westBoundLongitudeNode = node.SelectSingleNode("WestBoundLongitude", xmlNamespaceManager);
            if (westBoundLongitudeNode != null && !Double.IsNaN(WestBoundLongitude))
            {
                westBoundLongitudeNode.InnerText = WestBoundLongitude.ToString().Replace(",", ".");
            }

            var eastBoundLongitudeNode = node.SelectSingleNode("EastBoundLongitude", xmlNamespaceManager);
            if (eastBoundLongitudeNode != null && !Double.IsNaN(EastBoundLongitude))
            {
                eastBoundLongitudeNode.InnerText = EastBoundLongitude.ToString().Replace(",", ".");
            }

            var northBoundLatitudeNode = node.SelectSingleNode("NorthBoundLatitude", xmlNamespaceManager);
            if (northBoundLatitudeNode != null && !Double.IsNaN(NorthBoundLatitude))
            {
                northBoundLatitudeNode.InnerText = NorthBoundLatitude.ToString().Replace(",", ".");
            }

            var southBoundLatitudeNode = node.SelectSingleNode("SouthBoundLatitude", xmlNamespaceManager);
            if (southBoundLatitudeNode != null && !Double.IsNaN(SouthBoundLatitude))
            {
                southBoundLatitudeNode.InnerText = SouthBoundLatitude.ToString().Replace(",", ".");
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
                    case "westBoundLongitude":
                        WestBoundLongitude = ReadDecimal(reader);
                        break;

                    case "eastBoundLongitude":
                        EastBoundLongitude = ReadDecimal(reader);
                        break;

                    case "southBoundLatitude":
                        SouthBoundLatitude = ReadDecimal(reader);
                        break;

                    case "northBoundLatitude":
                        NorthBoundLatitude = ReadDecimal(reader);
                        break;

                    default:
                        reader.Skip();
                        break;

                }
            }

            reader.ReadEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        private static double ReadDecimal(XmlReader reader)
        {
            var result = -1.0;
            reader.ReadStartElement();
            if (reader.LocalName == "Decimal")
            {
                var numberType = reader.ReadElementContentAsString().Replace(",", ".");
                result = double.Parse(numberType, NumberStyles.Float, CultureInfo.InvariantCulture);
            }

            reader.ReadEndElement();
            return result;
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUri);
            }

            if (ExtentTypeCode != null)
            {
                writer.WriteStartElement("gex", "extentTypeCode", "http://standards.iso.org/iso/19115/-3/gex/1.0");
                writer.WriteString(ExtentTypeCode == true ? "true" : "false");
                writer.WriteEndElement();
            }

            writer.WriteStartElement(NamespacePrefix, "westBoundLongitude", NamespaceUri);
            writer.WriteStartElement("gco", "Decimal", "http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(Math.Round(WestBoundLongitude, 2).ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "eastBoundLongitude", NamespaceUri);
            writer.WriteStartElement("gco", "Decimal", "http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(Math.Round(EastBoundLongitude, 2).ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "southBoundLatitude", NamespaceUri);
            writer.WriteStartElement("gco", "Decimal", "http://standards.iso.org/iso/19115/-3/gco/1.0");
            writer.WriteString(Math.Round(SouthBoundLatitude, 2).ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();
            writer.WriteEndElement();

            writer.WriteStartElement(NamespacePrefix, "northBoundLatitude", NamespaceUri);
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

            if (!double.IsNaN(WestBoundLongitude) &&
                !double.IsNaN(EastBoundLongitude) &&
                !double.IsNaN(NorthBoundLatitude) &&
                !double.IsNaN(SouthBoundLatitude))
            {
                IsInitialized = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            WestBoundLongitude = Double.NaN;
            EastBoundLongitude = Double.NaN;
            NorthBoundLatitude = Double.NaN;
            SouthBoundLatitude = Double.NaN;
        }
    }
}
