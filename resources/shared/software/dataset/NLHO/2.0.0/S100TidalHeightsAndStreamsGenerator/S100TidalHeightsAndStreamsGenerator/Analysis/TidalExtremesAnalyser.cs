using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public class TidalExtremesAnalyser
    {
        public TidalEntity[] TidalExtremes{ get; set; } = Array.Empty<TidalEntity>();
        public bool UseHighWaterTimeStamp { get; set; }

        /// <summary>
        ///     Parses HP33D XML data into TidalExtremes objects
        /// </summary>
        /// <param name="station"></param>
        /// <param name="xmlDoc"></param>
        /// <returns>TidalEntity[]</returns>
        public virtual TidalEntity[] Parse(XmlDocument xmlDoc)
        {
            if (xmlDoc is null)
            {
                throw new ArgumentNullException(nameof(xmlDoc));
            }

            var tidalExtremes = new List<TidalExtreme>();

            var nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
            nsManager.AddNamespace("nlho", "http://www.hydro.nl/gml");
            nsManager.AddNamespace("gml", "http://www.opengis.net/gml");

            var tidalExtremeNodes = xmlDoc.SelectNodes("//days/day/extrema/extreme", nsManager);
            if (tidalExtremeNodes != null && tidalExtremeNodes.Count > 0)
            {
                MoonPhaseEnum lastValidMoonPhase = MoonPhaseEnum.Empty;
                short dayNumber = 0;
                DateTime previousDate = DateTime.MinValue;
                foreach (XmlNode extremeNode in tidalExtremeNodes)
                {
                    var newExtreme = new TidalExtreme();
                    var parseResult = newExtreme.Parse(extremeNode);

                    if (parseResult)
                    {
                        newExtreme = newExtreme.RecalculateMoonPhase(ref dayNumber, ref previousDate, ref lastValidMoonPhase);
                        tidalExtremes.Add(newExtreme);
                    }
                }

                TidalExtremes = RecalculateLeadingMoonphases(tidalExtremes).ToArray();
            }
            else
            {
                TidalExtremes = Array.Empty<TidalEntity>();
            }

            var footNoteNodes = xmlDoc.DocumentElement?.SelectNodes("//footE", nsManager);
            if (footNoteNodes != null && footNoteNodes.Count > 0)
            {
                UseHighWaterTimeStamp = footNoteNodes[0].InnerText.Contains("* = predicted LW");
            }
            else
            {
                UseHighWaterTimeStamp = true;
            }

            TidalExtremes = tidalExtremes.ToArray();
            return TidalExtremes;
        }

        /// <summary>
        ///     The first element rarely has a non-empty moon phase. To make sure all those
        ///     empty moon phases are valid a recalculation is needed. It finds out what the first valid
        ///     moon phase is and then based on the previous moon phase and the number of days that moon phase
        ///     should have happened (usually it is max 7 days before) the valid moon phase is rendered.
        /// </summary>
        /// <param name="tidalExtremes"></param>
        /// <returns>List<TidalExtreme>/returns>
        private static List<TidalExtreme> RecalculateLeadingMoonphases(List<TidalExtreme> tidalExtremes)
        {
            TidalExtreme? firstExtremeWithValidMoonPhase =
                tidalExtremes.Find(te => te.MoonPhase != MoonPhaseEnum.Empty);

            if (firstExtremeWithValidMoonPhase != null)
            {
                MoonPhaseEnum firstMoonPhase = firstExtremeWithValidMoonPhase.MoonPhase;
                DateTime datetimeOfFirstMoonPhase = firstExtremeWithValidMoonPhase.TimeStamp;

                var moonPhase = new MoonPhase(firstMoonPhase);
                MoonPhaseEnum previousMoonPhase = moonPhase.GetPreviousMoonPhase();

                int i = 0;
                do
                {
                    int dayCountBeforeFirstMoonPhase;
                    if ((datetimeOfFirstMoonPhase - tidalExtremes[i].TimeStamp).Days == 0 && (datetimeOfFirstMoonPhase - tidalExtremes[i].TimeStamp).Hours > 0)
                    {
                        dayCountBeforeFirstMoonPhase = 1;
                    }
                    else
                    {
                        dayCountBeforeFirstMoonPhase = (datetimeOfFirstMoonPhase - tidalExtremes[i].TimeStamp).Days;
                        if ((datetimeOfFirstMoonPhase - tidalExtremes[i].TimeStamp).Hours > 11)
                        {
                            dayCountBeforeFirstMoonPhase++; // make sure daycount is always rounded UP if more then halve the days has passed
                        }
                    }

                    if (tidalExtremes[i].MoonPhase == MoonPhaseEnum.Empty)
                    {
                        tidalExtremes[i].DaysAfterMoonPhase = (dayCountBeforeFirstMoonPhase < 7 ? 7 - dayCountBeforeFirstMoonPhase : 8 - dayCountBeforeFirstMoonPhase);
                        tidalExtremes[i].MoonPhase = previousMoonPhase;
                    }
                }
                while (++i < tidalExtremes.Count() && tidalExtremes[i].MoonPhase != firstMoonPhase);
            }

            return tidalExtremes;
        }
    }
}
