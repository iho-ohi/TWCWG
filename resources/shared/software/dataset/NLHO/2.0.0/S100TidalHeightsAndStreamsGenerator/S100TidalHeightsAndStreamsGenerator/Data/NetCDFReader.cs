using Microsoft.Research.Science.Data.Imperative;
using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Data
{
    /// <summary>
    ///     NetCDFReader
    /// </summary>
    public class NetCDFReader
    {
        /// <summary>
        ///     Generic NetCDF reader
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataSet"></param>
        /// <param name="template"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public T? Read<T>(Microsoft.Research.Science.Data.DataSet? dataSet, XmlDocument? template, string variableName)
        {
            if (dataSet == null || template == null)
            {
                return default;
            }

            XmlNode? variableNode = template.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='{variableName}']");
            if (variableNode != null)
            {
                var variableString = variableNode.InnerText ?? "";
                if (!String.IsNullOrEmpty(variableString))
                {
                    var data = dataSet.GetData<T>(variableString);
                    return data;
                }
            }

            return default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataSet"></param>
        /// <param name="template"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public T? MissingValue<T>(Microsoft.Research.Science.Data.DataSet? dataSet, XmlDocument? template, string variableName)
        {
            if (dataSet == null || template == null)
            {
                return default;
            }

            XmlNode? variableNode = template.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='{variableName}']");
            if (variableNode != null)
            {
                var variableString = variableNode.InnerText ?? "";
                if (!String.IsNullOrEmpty(variableString))
                {
                    try
                    {
                        var missingValue = dataSet.Variables[variableString].Metadata["_FillValue"];
                        return missingValue != null ? (T)missingValue : default;
                    }
                    catch (Exception)
                    {
                        // ignore error
                    }
                }
            }

            return default;
        }

        /// <summary>
        ///    Get the rank of the variable
        /// </summary>
        /// <param name="dataSet"></param>
        /// <param name="template"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public int Rank(Microsoft.Research.Science.Data.DataSet? dataSet, XmlDocument? template, string variableName)
        {
            if (dataSet == null || template == null)
            {
                return 0;
            }
            XmlNode? variableNode = template.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='{variableName}']");
            if (variableNode != null)
            {
                var variableString = variableNode.InnerText ?? "";
                if (!String.IsNullOrEmpty(variableString))
                {
                    var data = dataSet.Variables[variableString];
                    return data.Rank;
                }
            }
            return 0;
        }
    }
}
