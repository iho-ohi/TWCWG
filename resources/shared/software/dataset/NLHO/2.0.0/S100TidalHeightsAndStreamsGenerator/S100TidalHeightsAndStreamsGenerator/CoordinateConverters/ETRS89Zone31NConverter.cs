using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;
using S100TidalHeightsAndStreamsGenerator.Interface;

namespace S100TidalHeightsAndStreamsGenerator.CoordinateConverters
{
    public class ETRS89Zone31NConverter : ConverterBase, IETRS89Converter
    {// EPSG:25831 — ETRS89 / UTM zone 31N
        private const string Etrs89Utm31N_WKT = @"
        PROJCS[""ETRS89 / UTM zone 31N"",
            GEOGCS[""ETRS89"",
                DATUM[""European_Terrestrial_Reference_System_1989"",
                    SPHEROID[""GRS 1980"",6378137,298.257222101]],
                PRIMEM[""Greenwich"",0],
                UNIT[""degree"",0.0174532925199433]],
            PROJECTION[""Transverse_Mercator""],
            PARAMETER[""latitude_of_origin"",0],
            PARAMETER[""central_meridian"",3],
            PARAMETER[""scale_factor"",0.9996],
            PARAMETER[""false_easting"",500000],
            PARAMETER[""false_northing"",0],
            UNIT[""metre"",1]]";

        // EPSG:4326 — WGS84 geographic (lat/lon)
        private const string Wgs84_WKT = @"
        GEOGCS[""WGS 84"",
            DATUM[""WGS_1984"",
                SPHEROID[""WGS 84"",6378137,298.257223563]],
            PRIMEM[""Greenwich"",0],
            UNIT[""degree"",0.0174532925199433]]";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="easting"></param>
        /// <param name="northing"></param>
        /// <returns></returns>
        public override (double Longitude, double Latitude) ToWgs84(double easting, double northing)
        {
            var csFactory = new CoordinateSystemFactory();
            var ctFactory = new CoordinateTransformationFactory();

            var source = csFactory.CreateFromWkt(Etrs89Utm31N_WKT);
            var target = csFactory.CreateFromWkt(Wgs84_WKT);

            var transform = ctFactory.CreateFromCoordinateSystems(source, target);

            // Input: [easting, northing]  →  Output: [longitude, latitude]
            double[] result = transform.MathTransform.Transform(new[] { easting, northing });

            return (Longitude: result[0], Latitude: result[1]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <returns></returns>
        public override (double Easting, double Northing) FromWgs84(double longitude, double latitude)
        {
            var csFactory = new CoordinateSystemFactory();
            var ctFactory = new CoordinateTransformationFactory();

            var source = csFactory.CreateFromWkt(Wgs84_WKT);
            var target = csFactory.CreateFromWkt(Etrs89Utm31N_WKT);

            var transform = ctFactory.CreateFromCoordinateSystems(source, target);

            double[] result = transform.MathTransform.Transform(new[] { longitude, latitude });

            return (Easting: result[0], Northing: result[1]);
        }
    }
}