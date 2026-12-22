using EncDotNet.S100.Datasets.S101;

namespace S100ExchangeSetGenerator.Base
{
    public class S101Parser
    {
        /// <summary>
        ///     Returns true if the file can be loaded
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static bool IsLoadableFile(string fileName)
        {
            try
            {
                var document = S101Dataset.Open(fileName);
                return document != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        ///     Retrieve the scaleinfo from the S101 file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static (int minScale, int maxScale) GetDisplayScaleInfo(string fileName)
        {
            if (fileName.ToUpper().EndsWith(".XML"))
            {
                return (-1, -1);
            }

            var metaData = S101Dataset.ReadMetadata(fileName);
            if (metaData.DisplayScale is { } displayScale)
            {
                int? minimumScale = displayScale.Minimum;
                int? maximumScale = displayScale.Maximum;

                if (minimumScale != null && maximumScale != null)
                {
                    return (minimumScale.Value, maximumScale.Value);
                }
            }

            return (-1, -1);
        }

        /// <summary>
        ///     Retrieve the creation date from the S101 file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static DateTime GetCreationDateTimeFromFile(string fileName)
        {
            if (fileName.ToUpper().EndsWith(".XML"))
            {
                return DateTime.MinValue;
            }

            var document = S101Dataset.Open(fileName);
            var datasetReferenceDateString = document.Document.Identification.DatasetReferenceDate;
            if (DateTime.TryParse(datasetReferenceDateString, out var datasetReferenceDate))
            {
                return datasetReferenceDate;
            }

            return DateTime.MinValue;
        }

        /// <summary>
        ///     Retreives the dataset name from the S101 file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetDatasetName(string fileName)
        {
            if (fileName.ToUpper().EndsWith(".XML"))
            {
                return string.Empty;
            }

            var document = S101Dataset.Open(fileName);
            return document.DatasetName;
        }

        /// <summary>
        ///     Retrieve the boundingbox from the 000 file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static (double minLat, double maxLat, double minLon, double maxLon) GetBoundingBoxFromFile(string fileName)
        {
            if (fileName.ToUpper().EndsWith(".XML"))
            {
                return (-1.0, -1.0, -1.0, -1.0);
            }

            var metaData = S101Dataset.ReadMetadata(fileName);
            if (metaData != null && metaData.Extent != null)
            {
                return (metaData.Extent.SouthLatitude, metaData.Extent.NorthLatitude, metaData.Extent.WestLongitude, metaData.Extent.EastLongitude);
            }

            return (-1.0, -1.0, -1.0, -1.0);
        }
    }
}
