using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public class TidalHeightsAnalyser
    {
        /// <summary>
        ///     Parses XML data into TidalStreams objects
        /// </summary>
        /// <param name="station"></param>
        /// <param name="xmlDoc"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public virtual TidalEntity[] Parse(StationDataContainer? station, XmlDocument xmlDoc)
        {
            if (station is null)
            {
                throw new ArgumentNullException(nameof(station));
            }

            if (xmlDoc is null)
            {
                throw new ArgumentNullException(nameof(xmlDoc));
            }

            var tidalHeights = new List<TidalHeight>();
            var heightNodes = xmlDoc.DocumentElement?.SelectNodes("//heights/height");
            if (heightNodes != null && heightNodes.Count > 0)
            {
                foreach(XmlNode heightNode in heightNodes) 
                { 
                    if (heightNode != null && heightNode.ParentNode?.ParentNode != null)
                    {
                        var newTidalHeight = new TidalHeight();

                        string dayComponent = String.Empty;
                        var dayComponentNode = heightNode?.ParentNode?.ParentNode?.SelectSingleNode("nummer");
                        if (dayComponentNode != null)
                        {
                            dayComponent = dayComponentNode.InnerText;    
                        }

                        string timeComponent = String.Empty;
                        bool dst = false;
                        var timeComponentNode = heightNode?.SelectSingleNode("time");
                        if (timeComponentNode != null)
                        {
                            if (timeComponentNode.Attributes != null && timeComponentNode.Attributes.Count > 0) 
                            {
                                dst = (timeComponentNode.Attributes["dst"]?.InnerText ?? "").ToUpper().Equals("YES");
                            }

                            timeComponent = timeComponentNode.InnerText;
                        }

                        if (!String.IsNullOrEmpty(dayComponent) && 
                            !String.IsNullOrEmpty(timeComponent) && 
                            DateTime.TryParse(dayComponent + "," + timeComponent, out DateTime parsedTimeStamp))
                        {
                            try
                            {
                                newTidalHeight.TimeStamp = TimeZoneInfo.ConvertTimeToUtc(parsedTimeStamp, TimeZoneInfo.Local); // when switching from winter to summer time this generates an exception

                                var valueNode = heightNode?.SelectSingleNode("value");
                                if (valueNode != null && int.TryParse(valueNode.InnerText, out int parsedValue))
                                {
                                    newTidalHeight.Height = (float)parsedValue / 100f;
                                }

                                if ((tidalHeights.Last().TimeStamp - newTidalHeight.TimeStamp).Hours == 2) // this would occur when going from summer to winter time
                                {
                                    var extraTidalHeight = new TidalHeight
                                    {
                                        TimeStamp = newTidalHeight.TimeStamp.AddHours(-1),
                                        Height = newTidalHeight.Height
                                    };
                                    tidalHeights.Add(extraTidalHeight); // insert an extra timestamp with the same height as the new timestamp
                                }

                                tidalHeights.Add(newTidalHeight);
                            }
                            catch (Exception)
                            {
                                // input data contains invalid date (happens for example at the winter/summer time switch at exactly 02:00). If so, skip tidalHeights.Add())
                            }
                        }
                    }
                }

                if (station != null)
                {
                    station.TidalHeights = tidalHeights.ToArray();
                }
            }

            return tidalHeights.ToArray();
        }
    }
}
