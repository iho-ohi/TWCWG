using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    [Serializable]
    public class StationDataContainer : IXmlSerializable
    {
        public string Foid { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public string Position { get; set; }    
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public bool UseHighWater { get; set; }
        public string NearestTidalStation { get; set; }

        public TidalHeight[] TidalHeights { get; set; }
        public TidalExtreme[] TidalExtremes { get; set; }
        public TidalStream[] TidalStreams { get; set; }
        public Dictionary<int, List<TidalStream>> TimeSeries { get; set; }

        /// <summary>
        ///     Basic init
        /// </summary>
        public StationDataContainer()
        {
            Longitude = 0.0;
            Latitude = 0.0;
            Position = string.Empty;
            Name = string.Empty;
            Foid = string.Empty;
            FileName = string.Empty;
            TidalHeights = Array.Empty<TidalHeight>();
            TidalExtremes = Array.Empty<TidalExtreme>();
            TidalStreams = Array.Empty<TidalStream>();
            TimeSeries = new Dictionary<int, List<TidalStream>>();
            NearestTidalStation = string.Empty;
        }

        /// <summary>
        ///     Analyses both the extreme- and streams data and generate timeseries from it
        /// </summary>
        /// <returns>true if successful</returns>
        public virtual bool Analyze()
        {
            // not all stations are based off of the high water timestamp. Some (Den Helder) are based off of the low water timestamp. Detect and change this automatically!!!
            IEnumerable<TidalExtreme> zeroHourValue;
            if (UseHighWater)
            {
                zeroHourValue = TidalExtremes.Where(t => t.TideType == Enumerations.TidalExtremeNameEnum.High);
            }
            else
            {
                zeroHourValue = TidalExtremes.Where(t => t.TideType == Enumerations.TidalExtremeNameEnum.Low);
            }

            // make collection of moonphases to facilitate in a fast determination of a moon phase at a specific date
            var datedMoonPhases = new Dictionary<string, MoonPhaseEnum>();
            foreach(TidalExtreme noTide in zeroHourValue)
            {
                if (noTide.DaysAfterMoonPhase == 0 &&
                    !datedMoonPhases.ContainsKey(noTide.TimeStamp.ToString("yyyy-MM-dd")))
                {
                    datedMoonPhases.Add(noTide.TimeStamp.ToString("yyyy-MM-dd"), noTide.MoonPhase);
                }
            }

            const int MAX_DAYS = 7; // on average there's 7 days between NM and FQ or FM and LQ
            int datasetId = 0;

            // now loop over all zero-hour tides
            foreach(TidalExtreme zeroHourTide in zeroHourValue)
            {
                var timeSeries = new List<TidalStream>();

                // and use the -6 to +6 hourly offsets to calculate the time and height. 
                foreach(TidalStream tidalStream in TidalStreams)
                {
                    var newTidalStream = new TidalStream();
                    _= newTidalStream.Copy(tidalStream);

                    // calculate timestamp
                    DateTime highTideTimeStamp = zeroHourTide.TimeStamp;
                    DateTime calculatedStreamTimeStamp = highTideTimeStamp.AddSeconds(tidalStream.HourlyOffsetInSeconds);
                    newTidalStream.TimeStamp = calculatedStreamTimeStamp;

                    // calculate speed by using the moon phases. 
                    if (datedMoonPhases.ContainsKey(newTidalStream.TimeStamp.ToString("yyyy-MM-dd")))
                    {                        
                        if (datedMoonPhases[newTidalStream.TimeStamp.ToString("yyyy-MM-dd")] == Enumerations.MoonPhaseEnum.NM ||
                            datedMoonPhases[newTidalStream.TimeStamp.ToString("yyyy-MM-dd")] == Enumerations.MoonPhaseEnum.FM)
                        {
                            newTidalStream.Speed = newTidalStream.SpringValue; // now if it's New Moon or Full Moon, use the spring value
                        }
                        else if (datedMoonPhases[newTidalStream.TimeStamp.ToString("yyyy-MM-dd")] == Enumerations.MoonPhaseEnum.FQ ||
                            datedMoonPhases[newTidalStream.TimeStamp.ToString("yyyy-MM-dd")] == Enumerations.MoonPhaseEnum.LQ)
                        {
                            newTidalStream.Speed = newTidalStream.NeapValue; // if it's first- or last quarter, use the neap value
                        }
                    }
                    else
                    {
                        // if it's somewhere in between, a partial value between neap and spring is calculated 
                        // based on the nr of days it's been since the last NM/FM

                        double totalDifference = newTidalStream.SpringValue - newTidalStream.NeapValue;
                        int days = zeroHourTide.DaysAfterMoonPhase > MAX_DAYS ? MAX_DAYS : zeroHourTide.DaysAfterMoonPhase;

                        if (zeroHourTide.DaysAfterMoonPhase == 0 && newTidalStream.TimeStamp.Day != zeroHourTide.TimeStamp.Day)
                        {
                            days++;
                        }

                        double partialDifference = totalDifference * ((double)days / (double)MAX_DAYS);

                        if (zeroHourTide.MoonPhase == Enumerations.MoonPhaseEnum.NM || zeroHourTide.MoonPhase == Enumerations.MoonPhaseEnum.FM)
                        {
                            // we're moving away from NM/FM, so we're moving away from spring value
                            newTidalStream.Speed = (float) Math.Round((double) newTidalStream.SpringValue - partialDifference, 2);
                        }
                        else if (zeroHourTide.MoonPhase == Enumerations.MoonPhaseEnum.FQ || zeroHourTide.MoonPhase == Enumerations.MoonPhaseEnum.LQ)
                        {
                            // we're moving away from FQ/LQ, so we're moving towards spring value
                            newTidalStream.Speed = (float) Math.Round((double) newTidalStream.NeapValue + partialDifference, 2);
                        }
                    }

                    // add to the timeseries
                    timeSeries.Add(newTidalStream);
                }

                TimeSeries.Add(datasetId++, timeSeries);
            }

            return true;
        }

        public XmlSchema? GetSchema()
        {
            throw new NotImplementedException();
        }

        public void ReadXml(XmlReader reader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Writes object to XmlWriter
        /// </summary>
        /// <param name="writer"></param>
        public void WriteXml(XmlWriter writer)
        {
            writer.WriteStartElement("Station");

            writer.WriteStartElement("Foid");
            writer.WriteString(Foid.ToString());
            writer.WriteEndElement();

            writer.WriteStartElement("Name");
            writer.WriteString(Name.ToString());
            writer.WriteEndElement();

            writer.WriteStartElement("Position");
            writer.WriteString(Position.ToString());
            writer.WriteEndElement();

            //if (TidalExtremes.Length > 0)
            //{
            //    writer.WriteStartElement("TidalExtremes");
            //    foreach (TidalExtreme tidalExtreme in TidalExtremes)
            //    {
            //        tidalExtreme.WriteXml(writer);
            //    }
            //    writer.WriteEndElement();
            //}

            //if (TidalStreams.Length > 0)
            //{
            //    writer.WriteStartElement("TidalStreams");
            //    foreach (TidalStream tidalStream in TidalStreams)
            //    {
            //        tidalStream.WriteXml(writer);
            //    }
            //    writer.WriteEndElement();
            //}

            if (TimeSeries.Count > 0)
            {
                foreach (KeyValuePair<int, List<TidalStream>> timeSeries in TimeSeries)
                {
                    writer.WriteStartElement("TimeSeries");
                    writer.WriteAttributeString("Id", timeSeries.Key.ToString());

                    writer.WriteStartElement("TidalStreams");
                    foreach (TidalStream tidalStream in timeSeries.Value)
                    {
                        tidalStream.WriteXml(writer);
                    }
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                }
            }

            writer.WriteEndElement();
        }
    }
}
