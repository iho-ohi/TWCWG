using S100TidalHeightsAndStreamsGenerator.Base;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Data
{
    /// <summary>
    /// 
    /// </summary>
    public class CSVFileReader
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="lines"></param>
        /// <param name="template"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public string Read(string[] lines, XmlDocument? template, string variableName)
        {
            if (lines.Length == 0 || template == null)
            {
                return string.Empty;
            }

            XmlNode? variableNode = template.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='{variableName}']");
            if (variableNode != null)
            {
                var variableString = variableNode.InnerText ?? "";
                if (!String.IsNullOrEmpty(variableString))
                {
                    var variableNumber = variableString.ToNumber();
                    if (variableNumber != -1)
                    {
                        return lines[variableNumber];
                    }
                }
            }

            return string.Empty;
        }
    }
}
