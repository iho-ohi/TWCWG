using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Data;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class S100_DataCoverage : XmlAssist, IS100_DataCoverage
    {
        /// <summary>
        ///     Uniquely identifies the coverage
        /// </summary>
        public int? ID { get; set; }

        /// <summary>
        ///     For S100 v4.0.0 compliancy
        /// </summary>
        public EX_GeographicBoundingBox? GeographicBoundingBox { get; set; }

        /// <summary>
        ///     A spatial extent where data is provided; and the display scale information for the provided data (S100 v5.0.0)
        /// </summary>
        public EX_BoundingPolygon? BoundingPolygon { get; set; }

        /// <summary>
        ///     Specification of the temporal extent of the coverage
        /// </summary>
        public S100_TemporalExtent? TemporalExtent { get; set; }

        /// <summary>
        ///     The scale with which the data is optimally displayed
        /// </summary>
        public int? OptimumDisplayScale { get; set; }

        /// <summary>
        ///     The maximum scale with which the data is displayed
        /// </summary>
        public int? MaximumDisplayScale { get; set; }

        /// <summary>
        ///     The minimum scale with which the data is displayed
        /// </summary>
        public int? MinimumDisplayScale { get; set; }

        /// <summary>
        ///     The resolution of gridded or georeferenced data (in metres)
        /// </summary>
        public double[] ApproximateGridResolution { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public S100_DataCoverage()
        {
            ID = null;
            GeographicBoundingBox = null;
            BoundingPolygon = null;
            TemporalExtent = null;
            OptimumDisplayScale = null; 
            MaximumDisplayScale = null; 
            MinimumDisplayScale = null;
            ApproximateGridResolution = Array.Empty<double>();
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
                writer.WriteStartElement(NamespacePrefix, elementName, NamespaceUrl);
            }

            if (ID != null)
            {
                writer.WriteStartElement(NamespacePrefix, "ID", NamespaceUrl);
                writer.WriteString(ID.ToString());
                writer.WriteEndElement();
            }

            //if (GeographicBoundingBox != null)
            //{
            //    GeographicBoundingBox.NamespaceUrl= "http://standards.iso.org/iso/19115/-3/gex/1.0";
            //    GeographicBoundingBox.NamespacePrefix = "gex";
            //    GeographicBoundingBox.WriteXml("boundingBox", writer);
            //}

            writer.WriteStartElement(NamespacePrefix, "boundingPolygon", NamespaceUrl);
            if (BoundingPolygon != null)
            {
                BoundingPolygon.NamespacePrefix = "gex";
                BoundingPolygon.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/gex/1.0";
                BoundingPolygon.WriteXml("polygon", writer);
            }
            else
            {
                writer.WriteStartElement("gex", "polygon", "http://standards.iso.org/iso/19115/-3/gex/1.0");
                writer.WriteAttributeString("gco", "nilReason", @"http://standards.iso.org/iso/19115/-3/gco/1.0", "inapplicable");
                writer.WriteEndElement();
            }
            writer.WriteEndElement();

            if (TemporalExtent != null)
            {
                TemporalExtent.NamespacePrefix = "gex";
                TemporalExtent.NamespaceUrl = "http://standards.iso.org/iso/19115/-3/gex/1.0";
                TemporalExtent.WriteXml("temporalExtent", writer);
            }

            if (OptimumDisplayScale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "optimumDisplayScale", NamespaceUrl);
                writer.WriteString(OptimumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            if (MaximumDisplayScale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "maximumDisplayScale", NamespaceUrl);
                writer.WriteString(MaximumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            if (MinimumDisplayScale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "minimumDisplayScale", NamespaceUrl);
                writer.WriteString(MinimumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            if (ApproximateGridResolution != null && ApproximateGridResolution.Length > 0)
            {
                foreach(double approximateGridResolution in ApproximateGridResolution)
                {
                    writer.WriteStartElement(NamespacePrefix, "approximateGridResolution", NamespaceUrl);
                    writer.WriteString(approximateGridResolution.ToString(new CultureInfo("en-US")));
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
            if (GeographicBoundingBox == null || !GeographicBoundingBox.IsInitialized)
            {
                Dictionary<string, string>
                    geographicBoundingBoxAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/GeographicBoundingBox/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (geographicBoundingBoxAttributes.Count > 0)
                {
                    GeographicBoundingBox = new EX_GeographicBoundingBox();
                    GeographicBoundingBox.Parse($"{basePath}/GeographicBoundingBox", geographicBoundingBoxAttributes);
                }
            }

            //public EX_BoundingPolygon? BoundingPolygon { get; set; } 
            if (BoundingPolygon == null || !BoundingPolygon.IsInitialized)
            {
                Dictionary<string, string>
                    boundingPolygonAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/BoundingPolygon/")).ToDictionary(kv => kv.Key, kv => kv.Value);

                if (boundingPolygonAttributes.Count > 0)
                {
                    BoundingPolygon = new EX_BoundingPolygon();
                    BoundingPolygon.Parse($"{basePath}/BoundingPolygon", boundingPolygonAttributes);
                }
            }

            //public S100_TemporalExtent? TemporalExtent { get; set; }
            if (TemporalExtent == null || !TemporalExtent.IsInitialized)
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

            if (approximateGridResolutionAttributes != null && approximateGridResolutionAttributes.Count > 0)
            {
                short i = 0;
                string approximateGridResolutionValue = string.Empty;
                do
                {
                    if (approximateGridResolutionAttributes.ContainsKey($"{basePath}/ApproximateGridResolution[{i}]"))
                    {
                        approximateGridResolutionValue =
                            approximateGridResolutionAttributes.Where(itm => itm.Key.Contains($"{basePath}/ApproximateGridResolution[{i}]"))?.First().Value ?? "";

                        if (!String.IsNullOrEmpty(approximateGridResolutionValue) &&
                            Double.TryParse(approximateGridResolutionValue,
                                approximateGridResolutionValue.Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"),
                                out double approximateGridResolution))
                        {
                            if (ApproximateGridResolution.Length > i)
                            {
                                ApproximateGridResolution[i] = approximateGridResolution;
                            }
                            else
                            {
                                var localApproximateGridResolution = ApproximateGridResolution.ToList();
                                localApproximateGridResolution.Add(approximateGridResolution);
                                ApproximateGridResolution = localApproximateGridResolution.ToArray();
                            }
                        }

                        i++;
                    }
                }
                while (approximateGridResolutionAttributes.ContainsKey($"{basePath}/ApproximateGridResolution[{i}]"));
            }
            else
            {
                approximateGridResolutionAttributes = attributes.Where(itm => itm.Key.Contains($"{basePath}/ApproximateGridResolution/")).ToDictionary(kv => kv.Key, kv => kv.Value);
                if (approximateGridResolutionAttributes.Count > 0)
                {
                    var approximateGridResolutionValue =
                            approximateGridResolutionAttributes.Where(itm => itm.Key.Contains($"{basePath}/ApproximateGridResolution"))?.First().Value ?? "";

                    if (!String.IsNullOrEmpty(approximateGridResolutionValue) &&
                        Double.TryParse(approximateGridResolutionValue,
                            approximateGridResolutionValue.Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"),
                            out double approximateGridResolution))
                    {
                        var localApproximateGridResolution = ApproximateGridResolution.ToList();
                        localApproximateGridResolution.Add(approximateGridResolution);
                        ApproximateGridResolution = localApproximateGridResolution.ToArray();
                    }
                }
            }

            IsInitialized = true;
        }
    }
}
