using NetTopologySuite.Index.HPRtree;
using System.Text.RegularExpressions;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class DatasetDeliveryInterval
    {
        public int Years { get; set; } = 0;
        public int Months { get; set; } = 0;
        public int? Days { get; set; } = null;
        public int Hours { get; set; } = 0;
        public int Minutes { get; set; } = 0;
        public int Seconds { get; set; } = 0;

        /// <summary>
        /// 
        /// </summary>
        public DatasetDeliveryInterval() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="interval"></param>
        public DatasetDeliveryInterval(string interval)
        {
            if (String.IsNullOrEmpty(interval) == false)
            {
                var intervalRegex = new Regex("P([0-9]*Y)*([0-9]*M)*([0-9]*D)*T{0,1}([0-9]*H)*([0-9]*m)*([0-9]*S)*");
                if (intervalRegex.IsMatch(interval))
                {
                    Match match = intervalRegex.Match(interval);
                    if (match.Success)
                    {
                        if (match.Groups.Count > 1)
                        {
                            if (int.TryParse(match.Groups[1].Value, out var years))
                            {
                                Years = years;
                            }

                            if (match.Groups.Count > 2)
                            {
                                if (int.TryParse(match.Groups[2].Value, out var months))
                                {
                                    Months = months;
                                }

                                if (match.Groups.Count > 3)
                                {
                                    if (int.TryParse(match.Groups[3].Value, out int days))
                                    {
                                        Days = days;    
                                    }

                                    if (match.Groups.Count > 4)
                                    {
                                        if (int.TryParse(match.Groups[4].Value, out int hours))
                                        {
                                            Hours = hours;
                                        }

                                        if (match.Groups.Count > 5)
                                        {
                                            if (int.TryParse(match.Groups[5].Value, out int minutes))
                                            {
                                                Minutes = minutes;
                                            }

                                            if (match.Groups.Count > 6)
                                            {
                                                if (int.TryParse(match.Groups[6].Value, out int seconds))
                                                {
                                                    Seconds = seconds;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            string template = "P[YY][MM][DD]T[HH][mm][SS]";
            if (Years > 0)
            {
                template = template.Replace("[YY]", $"{Years}Y");
            }
            else
            {
                template = template.Replace("[YY]", "");
            }

            if (Months > 0)
            {
                template = template.Replace("[MM]", $"{Months}M");
            }
            else
            {
                template = template.Replace("[MM]", "");
            }

            if (Days != null)
            {
                template = template.Replace("[DD]", $"{Days:00}D");
            }
            else
            {
                template = template.Replace("[DD]", "");
            }

            if (Hours > 0)
            {
                template = template.Replace("[HH]", $"{Hours}H");
            }
            else
            {
                template = template.Replace("[HH]", "");
            }

            if (Minutes > 0)
            {
                template = template.Replace("[mm]", $"{Minutes}M");
            }
            else
            {
                template = template.Replace("[mm]", "");
            }

            if (Seconds > 0)
            {
                template = template.Replace("[SS]", $"{Seconds}S");
            }
            else
            {
                template = template.Replace("[SS]", "");
            }

            if (template.Substring(template.Length - 1) == "T")
            {
                template = template.Replace("T", "");
            }

            return template;
        }
    }
}
