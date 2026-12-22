using System.Globalization;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    [Serializable]
    /// <summary>
    ///     The TidalStream class accepts S57 attributes that contain relevant stream information. It is assumed the following attributes are present:
    ///     NOTTXT: neap value (float)
    ///     CURVEL: spring value (float) 
    ///     ORIENT: direction in degrees
    ///     INFORM: hourly offset (in hours)
    ///     The XML that is parsed is assumed to be in this format. 
    public class TidalStream : TidalEntity
    {
        public double Latitude { get; set; } = -999f;
        public double Longitude { get; set; } = -999f;
        public float Direction { get; set; }
        public float Speed { get; set; }
        public int HourlyOffsetInSeconds { get; set; }
        public float NeapValue { get; set; }
        public float SpringValue { get; set; }

        /// <summary>
        ///     Copies all data from the given tidal streams object to this object
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public TidalStream Copy(TidalStream stream)
        {
            NeapValue = stream.NeapValue;
            SpringValue = stream.SpringValue;
            Direction = stream.Direction;
            Speed = stream.Speed;
            HourlyOffsetInSeconds = stream.HourlyOffsetInSeconds;

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override XmlSchema? GetSchema()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public override bool Parse(XmlNode node)
        {
            if (node is null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            Direction = -1f; // is recalculated

            var neapNode = node.SelectSingleNode(@"NOTTXT");
            NeapValue = -999f;
            if (neapNode != null && neapNode.HasChildNodes)
            {
                string neapString = neapNode.FirstChild?.InnerText.ToString() ?? "";

                if (float.TryParse(neapString, neapString.Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), out float neapValue))
                {
                    NeapValue = neapValue;
                }
            }

            var springNode = node.SelectSingleNode(@"CURVEL");
            SpringValue = -999f;
            if (springNode != null && springNode.HasChildNodes)
            {
                string springString = springNode.FirstChild?.InnerText.ToString() ?? "";

                if (float.TryParse(springString, springString.Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), out float springValue))
                {
                    SpringValue = springValue;
                }
            }

            if (NeapValue.AboutEquals(-999f) && !SpringValue.AboutEquals(-999f))
            {
                NeapValue = SpringValue;
            }
            else if (NeapValue.AboutEquals(-999f) && SpringValue.AboutEquals(-999f))
            {
                NeapValue = 0f;
                SpringValue = 0f;
            }
            else if (!NeapValue.AboutEquals(-999f) && SpringValue.AboutEquals(-999f))
            {
                SpringValue = NeapValue;
            }

            var directionNode = node.SelectSingleNode(@"ORIENT");
            if (directionNode != null && directionNode.HasChildNodes)
            {
                string directionString = directionNode.FirstChild?.InnerText.ToString() ?? "";

                Direction = -999f;
                if (float.TryParse(directionString, directionString.Contains(",") ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), out float directionValue))
                {
                    Direction = directionValue;
                }
            }

            var hourlyOffsetNode = node.SelectSingleNode(@"INFORM");
            if (hourlyOffsetNode != null && hourlyOffsetNode.HasChildNodes)
            {
                string hourlyOffsetString = hourlyOffsetNode.FirstChild?.InnerText.ToString() ?? "";

                HourlyOffsetInSeconds = -999999;
                if (int.TryParse(hourlyOffsetString, out int hourlyOffsetValue))
                {
                    HourlyOffsetInSeconds = hourlyOffsetValue * 3600; // to enable future expansibility in having a higher time resolution than hours!
                }
            }

            return !NeapValue.AboutEquals(-999f) && !SpringValue.AboutEquals(-999f) && !Direction.AboutEquals(-999f) && HourlyOffsetInSeconds != -999999;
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
        ///     Writes object to XmlWriter
        /// </summary>
        /// <param name="writer"></param>
        public override void WriteXml(XmlWriter writer)
        {
            writer.WriteStartElement("TidalStream");

            writer.WriteStartElement("Direction");
            writer.WriteString(Direction.ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();

            writer.WriteStartElement("Speed");
            writer.WriteString(Speed.ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();

            writer.WriteStartElement("HourlyOffsetInSeconds");
            writer.WriteString(HourlyOffsetInSeconds.ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();

            writer.WriteStartElement("NeapValue");
            writer.WriteString(NeapValue.ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();

            writer.WriteStartElement("SpringValue");
            writer.WriteString(SpringValue.ToString(new CultureInfo("en-US")));
            writer.WriteEndElement();

            writer.WriteStartElement("TimeStamp");
            writer.WriteString(TimeStamp.ToString("yyyy-MM-ddTHH:mm:ssZ"));
            writer.WriteEndElement();

            writer.WriteEndElement();
        }
    }
}
