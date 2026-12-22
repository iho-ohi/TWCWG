using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public class RdamLinearStreamsAnalyzer
    {
        /// <summary>
        ///     Parses XML data into TidalStreams objects. Method assumes that all time series values are located at the same position
        /// </summary>
        /// <param name="station"></param>
        /// <param name="xmlDoc"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public virtual TidalEntity[] Parse(StationDataContainer station, XmlDocument xmlDoc)
        {
            if (station is null)
            {
                throw new ArgumentNullException(nameof(station));
            }

            if (xmlDoc is null)
            {
                throw new ArgumentNullException(nameof(xmlDoc));
            }

            var tidalStreams = new List<TidalStream>();

            var nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
            nsManager.AddNamespace("nlho", "http://www.hydro.nl/gml");
            nsManager.AddNamespace("gml", "http://www.opengis.net/gml");
            var allTimeStampNodes = xmlDoc.SelectNodes($"//Current/Value[contains(text(), '{station.Foid}')]", nsManager);
            if (allTimeStampNodes != null && allTimeStampNodes.Count > 0)
            {
                foreach (XmlNode timeStampNode in allTimeStampNodes)
                {
                    var valueLine = timeStampNode.InnerText;
                    var splittedValueLine = valueLine.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    if (splittedValueLine.Length == 5)
                    {
                        var timeStamp = DateTime.Parse(splittedValueLine[0].Replace(" ", ""));
                        var latitude = double.Parse(splittedValueLine[1].Replace("N", "").Replace("S", "").Replace(" ", ""), new CultureInfo("en-US"));
                        var longitude = double.Parse(splittedValueLine[2].Replace("E", "").Replace("W", "").Replace(" ", ""), new CultureInfo("en-US"));
                        var speed = float.Parse(splittedValueLine[3].Replace(" ", ""), new CultureInfo("en-US"));
                        var direction = float.Parse(splittedValueLine[4].Replace(" ", ""), new CultureInfo("en-US"));

                        var tidalStream = new TidalStream
                        {
                            TimeStamp = timeStamp,
                            Speed = speed,
                            Direction = direction,
                            HourlyOffsetInSeconds = 0,
                            NeapValue = 0f,
                            SpringValue = 0f
                        };

                        tidalStreams.Add(tidalStream);
                    }
                }

                return tidalStreams.ToArray();
            }

            return Array.Empty<TidalStream>();
        }
    }
}
