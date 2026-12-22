using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Interface;
using System.Data;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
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

            var idNode = node.SelectSingleNode("ID", xmlNamespaceManager);
            if (idNode != null && ID != null)
            {
                idNode.InnerText = ID.ToString() ?? "";
            }

            var geographicBoundingBoxNode = node.SelectSingleNode("GeographicBoundingBox", xmlNamespaceManager);
            if (geographicBoundingBoxNode != null && GeographicBoundingBox != null)
            {
                GeographicBoundingBox.LoadDataIntoTemplateNode(ref geographicBoundingBoxNode, xmlNamespaceManager);
            }

            var boundingPolygonNode = node.SelectSingleNode("BoundingPolygon", xmlNamespaceManager);
            if (boundingPolygonNode != null && BoundingPolygon != null)
            {
                BoundingPolygon.LoadDataIntoTemplateNode(ref boundingPolygonNode, xmlNamespaceManager);
            }

            var temporalExtentNode = node.SelectSingleNode("TemporalExtent", xmlNamespaceManager);
            if (temporalExtentNode != null && TemporalExtent != null)
            {
                TemporalExtent.LoadDataIntoTemplateNode(ref temporalExtentNode, xmlNamespaceManager);
            }

            var optimumDisplayScaleNode = node.SelectSingleNode("OptimumDisplayScale", xmlNamespaceManager);
            if (optimumDisplayScaleNode != null && OptimumDisplayScale != null)
            {
                optimumDisplayScaleNode.InnerText = OptimumDisplayScale.ToString() ?? "";
            }

            var maximumDisplayScaleNode = node.SelectSingleNode("MaximumDisplayScale", xmlNamespaceManager);
            if (maximumDisplayScaleNode != null && MaximumDisplayScale != null)
            {
                maximumDisplayScaleNode.InnerText = MaximumDisplayScale.ToString() ?? "";
            }

            var minimumDisplayScaleNode = node.SelectSingleNode("MinimumDisplayScale", xmlNamespaceManager);
            if (minimumDisplayScaleNode != null && MinimumDisplayScale != null)
            {
                minimumDisplayScaleNode.InnerText = MinimumDisplayScale.ToString() ?? "";
            }

            var approximateGridResolutionNode = node.SelectSingleNode("ApproximateGridResolution", xmlNamespaceManager);
            if (approximateGridResolutionNode != null && ApproximateGridResolution.Length > 0 && approximateGridResolutionNode.ParentNode != null)
            {
                bool first = true;
                foreach (var approximateGridResolutionItem in ApproximateGridResolution)
                {
                    if (!first)
                    {
                        var tempNode = approximateGridResolutionNode.CloneNode(true);
                        tempNode.InnerText = approximateGridResolutionItem.ToString().Replace(",", ".");
                        approximateGridResolutionNode.ParentNode?.InsertAfter(tempNode, approximateGridResolutionNode);
                    }
                    else
                    {
                        approximateGridResolutionNode.InnerText = approximateGridResolutionItem.ToString().Replace(",", ".");
                        first = false;
                    }
                }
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
                    case "boundingPolygon":
                        BoundingPolygon = new EX_BoundingPolygon
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        BoundingPolygon.ReadXml(reader);
                        break;

                    case "temporalExtent":
                        TemporalExtent = new S100_TemporalExtent
                        {
                            NamespacePrefix = NamespacePrefix,
                            NamespaceUri = NamespaceUri
                        };
                        TemporalExtent.ReadXml(reader);
                        break;

                    case "optimumDisplayScale":
                        var optimumDisplayScaleString = reader.ReadElementContentAsString();
                        OptimumDisplayScale = optimumDisplayScaleString.ToNumber();
                        break;

                    case "maximumDisplayScale":
                        var maximumDisplayScaleString = reader.ReadElementContentAsString();
                        MaximumDisplayScale = maximumDisplayScaleString.ToNumber();
                        break;

                    case "minimumDisplayScale":
                        var minimumDisplayScaleString = reader.ReadElementContentAsString();
                        MinimumDisplayScale = minimumDisplayScaleString.ToNumber();
                        break;

                    case "approximateGridResolution":
                        var approximateGridResolutions = ApproximateGridResolution.ToList();
                        var approximateGridResolutionString = reader.ReadElementContentAsString();
                        if (double.TryParse(approximateGridResolutionString.Replace(",", "."), NumberStyles.Float, new CultureInfo("en-US"), out var approximateGridResolution))
                        {
                            approximateGridResolutions.Add(approximateGridResolution);
                            ApproximateGridResolution = [.. approximateGridResolutions];
                        }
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

            //if (GeographicBoundingBox != null)
            //{
            //    GeographicBoundingBox.NamespaceUrl= "http://standards.iso.org/iso/19115/-3/gex/1.0";
            //    GeographicBoundingBox.NamespacePrefix = "gex";
            //    GeographicBoundingBox.WriteXml("boundingBox", writer);
            //}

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

            if (TemporalExtent != null)
            {
                TemporalExtent.NamespacePrefix = "gex";
                TemporalExtent.NamespaceUri = "http://standards.iso.org/iso/19115/-3/gex/1.0";
                TemporalExtent.WriteXml("temporalExtent", writer);
            }

            if (OptimumDisplayScale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "optimumDisplayScale", NamespaceUri);
                writer.WriteString(OptimumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            if (MaximumDisplayScale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "maximumDisplayScale", NamespaceUri);
                writer.WriteString(MaximumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            if (MinimumDisplayScale != null)
            {
                writer.WriteStartElement(NamespacePrefix, "minimumDisplayScale", NamespaceUri);
                writer.WriteString(MinimumDisplayScale.ToString());
                writer.WriteEndElement();
            }

            if (ApproximateGridResolution != null && ApproximateGridResolution.Length > 0)
            {
                foreach(double approximateGridResolution in ApproximateGridResolution)
                {
                    writer.WriteStartElement(NamespacePrefix, "approximateGridResolution", NamespaceUri);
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

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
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
    }
}
