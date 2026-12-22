using PureHDF.VOL.Native;
using S100ExchangeSetGenerator.Exceptions;
using System.Globalization;

namespace S100ExchangeSetGenerator.Base
{
    public class Hdf5Parser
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
                using (NativeFile hdf5File = PureHDF.H5File.OpenRead(fileName))
                {
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        ///     Method retrieves the issuedate from the H5 file and returns it as a datetime class
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static DateTime GetCreationDateTimeFromFile(string fileName)
        {
            using (NativeFile hdf5File = PureHDF.H5File.OpenRead(fileName))
            {
                var dateTimeString = hdf5File.Attribute("issueDate").Read<string>();
                try
                {
                    var issueDate = DateTime.ParseExact(dateTimeString, "yyyyMMdd", CultureInfo.InvariantCulture);
                    return issueDate;
                }
                catch (Exception)
                {
                    if (DateTime.TryParse(dateTimeString, CultureInfo.InvariantCulture, out var parsedDateTimeString))
                    {
                        return parsedDateTimeString;
                    }
                }

                throw new DateTimeParsingException($"Can't parse string '{dateTimeString}'.");
            }
        }

        /// <summary>
        ///     Method retrieves the boundingbox from the specified H5 file.
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static (double minLat, double maxLat, double minLon, double maxLon) GetBoundingBoxFromFile(string fileName)
        {
            using (NativeFile hdf5File = PureHDF.H5File.OpenRead(fileName))
            {
                var westBoundLongitude = hdf5File.Attribute("westBoundLongitude").Read<float>();
                var eastBoundLongitude = hdf5File.Attribute("eastBoundLongitude").Read<float>();
                var northBoundLatitude = hdf5File.Attribute("northBoundLatitude").Read<float>();
                var southBoundLatitude = hdf5File.Attribute("southBoundLatitude").Read<float>();

                return (southBoundLatitude, northBoundLatitude, westBoundLongitude, eastBoundLongitude);
            }
        }
    }
}
