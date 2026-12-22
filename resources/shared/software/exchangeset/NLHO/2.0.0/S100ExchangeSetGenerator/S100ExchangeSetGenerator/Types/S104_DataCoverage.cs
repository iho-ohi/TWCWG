using S100ExchangeSetGenerator.Interface;
using System.Data;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class S104_DataCoverage : S100_DataCoverage, IS100_DataCoverage
    {
        /// <summary>
        /// 
        /// </summary>
        public S104_DataCoverage()
        {
            ID = null;
            GeographicBoundingBox = null;
            BoundingPolygon = null;
            TemporalExtent = null;
            OptimumDisplayScale = null;
            MaximumDisplayScale = null;
            MinimumDisplayScale = null;
            ApproximateGridResolution = [];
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

            if (!base.LoadDataIntoTemplateNode(ref node, xmlNamespaceManager))
            {
                return false;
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
            WriteXml("S100_DataCoverage", writer);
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

            if (ID != null)
            {
                writer.WriteStartElement(NamespacePrefix, "ID", NamespaceUri);
                writer.WriteString(ID.ToString());
                writer.WriteEndElement();
            }

            writer.WriteStartElement(NamespacePrefix, "boundingPolygon", NamespaceUri);
            if (BoundingPolygon != null)
            {
                BoundingPolygon.NamespacePrefix = "gex";
                BoundingPolygon.NamespaceUri = "http://standards.iso.org/iso/19115/-3/gex/1.0";
                BoundingPolygon.WriteXml("polygon", writer);
            }
            else
            {
                writer.WriteStartElement("gex", "polygon", "http://standards.iso.org/iso/19115/-3/gex/1.0");
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "inapplicable");
                writer.WriteEndElement();
            }
            writer.WriteEndElement();

            if (ApproximateGridResolution != null && ApproximateGridResolution.Length > 0)
            {
                foreach (double approximateGridResolution in ApproximateGridResolution)
                {
                    writer.WriteStartElement(NamespacePrefix, "approximateGridResolution", NamespaceUri);
                    writer.WriteString(approximateGridResolution.ToString(new CultureInfo("en-US")));
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(NamespacePrefix, "approximateGridResolution", NamespaceUri);
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "inapplicable");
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
        /// <param name="basePath">base path</param>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            //public int? ID { get; set; }
            if (attributes.ContainsKey($"{basePath}/ID"))
            {
                if (int.TryParse(attributes[$"{basePath}/ID"], out int id))
                {
                    ID = id;
                }
            }

            //public EX_GeographicBoundingBox? GeographicBoundingBox { get; set; }
            if (GeographicBoundingBox == null || GeographicBoundingBox.IsInitialized == false)
            {
                Dictionary<string, string>
                    geographicBoundingBoxAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/GeographicBoundingBox/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (geographicBoundingBoxAttributes.Count() > 0)
                {
                    GeographicBoundingBox = new EX_GeographicBoundingBox();
                    GeographicBoundingBox.Parse($"{basePath}/GeographicBoundingBox", geographicBoundingBoxAttributes);
                }
            }

            //public EX_BoundingPolygon? BoundingPolygon { get; set; } 
            if (BoundingPolygon == null || BoundingPolygon.IsInitialized == false)
            {
                Dictionary<string, string>
                    boundingPolygonAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/BoundingPolygon/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (boundingPolygonAttributes.Count() > 0)
                {
                    BoundingPolygon = new EX_BoundingPolygon();
                    BoundingPolygon.Parse($"{basePath}/BoundingPolygon", boundingPolygonAttributes);
                }
            }

            //public S100_TemporalExtent? TemporalExtent { get; set; }
            if (TemporalExtent == null || TemporalExtent.IsInitialized == false)
            {
                Dictionary<string, string>
                    temporalExtentAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/TemporalExtent/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (temporalExtentAttributes.Count() > 0)
                {
                    TemporalExtent = new S100_TemporalExtent();
                    TemporalExtent.Parse($"{basePath}/TemporalExtent", temporalExtentAttributes);
                }
            }

            //public int? OptimumDisplayScale { get; set; }
            if (attributes.ContainsKey($"{basePath}/OptimumDisplayScale"))
            {
                if (int.TryParse(attributes[$"{basePath}/OptimumDisplayScale"], out int optimumDisplayScale))
                {
                    OptimumDisplayScale = optimumDisplayScale;
                }
            }

            //public int? MaximumDisplayScale { get; set; }
            if (attributes.ContainsKey($"{basePath}/MaximumDisplayScale"))
            {
                if (int.TryParse(attributes[$"{basePath}/MaximumDisplayScale"], out int maximumDisplayScale))
                {
                    MaximumDisplayScale = maximumDisplayScale;
                }
            }

            //public int? MinimumDisplayScale { get; set; }
            if (attributes.ContainsKey($"{basePath}/MinimumDisplayScale"))
            {
                if (int.TryParse(attributes[$"{basePath}/MinimumDisplayScale"], out int minimumDisplayScale))
                {
                    MinimumDisplayScale = minimumDisplayScale;
                }
            }

            //public double[] ApproximateGridResolution { get; set; }
            Dictionary<string, string>
                approximateGridResolutionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ApproximateGridResolution[")).ToDictionary(kv => kv.Key, kv => kv.Value);

            if (approximateGridResolutionAttributes != null && approximateGridResolutionAttributes.Count() > 0)
            {
                short i = 0;
                string approximateGridResolutionValue = string.Empty;
                var localApproximateGridResolution = ApproximateGridResolution.ToList();
                do
                {
                    if (approximateGridResolutionAttributes.ContainsKey($"{basePath}/ApproximateGridResolution[{i}]"))
                    {
                        approximateGridResolutionValue =
                            approximateGridResolutionAttributes.Where(itm => itm.Key.Contains($"{basePath}/ApproximateGridResolution[{i}]"))?.First().Value ?? "";

                        if (String.IsNullOrEmpty(approximateGridResolutionValue) == false &&
                            Double.TryParse(approximateGridResolutionValue,
                                approximateGridResolutionValue.Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"),
                                out double approximateGridResolution))
                        {
                            localApproximateGridResolution.Add(approximateGridResolution);
                        }

                        i++;
                    }
                }
                while (approximateGridResolutionAttributes.ContainsKey($"{basePath}/ApproximateGridResolution[{i}]"));
                ApproximateGridResolution = localApproximateGridResolution.ToArray();
            }

            IsInitialized = true;
        }
    }
}
