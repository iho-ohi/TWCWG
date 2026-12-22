using NetTopologySuite.Geometries;
using NetTopologySuite.Operation.Distance;
using ProjNet;
using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;

namespace S100TidalHeightsAndStreamsGenerator.Base
{
    public static class GeometryExtensions
    {
        private static readonly CoordinateSystemServices _coordinateSystemServices
            = new CoordinateSystemServices(
                new Dictionary<int, string>
                {
                    // Coordinate systems:

                    [4326] = GeographicCoordinateSystem.WGS84.WKT,

                    // This coordinate system covers the area of our data.
                    // Different data requires a different coordinate system.
                    [2855] =
                        @"
                        PROJCS[""NAD83(HARN) / Washington North"",
                            GEOGCS[""NAD83(HARN)"",
                                DATUM[""NAD83_High_Accuracy_Regional_Network"",
                                    SPHEROID[""GRS 1980"",6378137,298.257222101,
                                        AUTHORITY[""EPSG"",""7019""]],
                                    AUTHORITY[""EPSG"",""6152""]],
                                PRIMEM[""Greenwich"",0,
                                    AUTHORITY[""EPSG"",""8901""]],
                                UNIT[""degree"",0.01745329251994328,
                                    AUTHORITY[""EPSG"",""9122""]],
                                AUTHORITY[""EPSG"",""4152""]],
                            PROJECTION[""Lambert_Conformal_Conic_2SP""],
                            PARAMETER[""standard_parallel_1"",48.73333333333333],
                            PARAMETER[""standard_parallel_2"",47.5],
                            PARAMETER[""latitude_of_origin"",47],
                            PARAMETER[""central_meridian"",-120.8333333333333],
                            PARAMETER[""false_easting"",500000],
                            PARAMETER[""false_northing"",0],
                            UNIT[""metre"",1,
                                AUTHORITY[""EPSG"",""9001""]],
                            AUTHORITY[""EPSG"",""2855""]]
                    ",
                    [3395] =
                        @"
                            PROJCS[""WGS 84 / World Mercator"",
                            GEOGCS[""WGS 84"",
                                DATUM[""WGS_1984"",
                                    SPHEROID[""WGS 84"",6378137,298.257223563,
                                        AUTHORITY[""EPSG"",""7030""]],
                                    AUTHORITY[""EPSG"",""6326""]],
                                PRIMEM[""Greenwich"",0,
                                    AUTHORITY[""EPSG"",""8901""]],
                                UNIT[""degree"",0.01745329251994328,
                                    AUTHORITY[""EPSG"",""9122""]],
                                AUTHORITY[""EPSG"",""4326""]],
                                PROJECTION[""Mercator_1SP""],
                                PARAMETER[""latitude_of_origin"",0],
                                PARAMETER[""longitude_of_origin"",0],
                                PARAMETER[""central_meridian"",0],
                                PARAMETER[""scale_factor"",1],
                                PARAMETER[""false_easting"",0],
                                PARAMETER[""false_northing"",0],
                                UNIT[""metre"",1,
                                    AUTHORITY[""EPSG"",""9001""]],
                                AUTHORITY[""EPSG"",""3395""]]
                    ",
                    [3857] =
                        @"
                            PROJCS[""WGS 84 / Pseudo-Mercator"",
                            GEOGCS[""WGS 84"",
                                DATUM[""WGS_1984"",
                                    SPHEROID[""WGS 84"",6378137,298.257223563,
                                        AUTHORITY[""EPSG"",""7030""]],
                                    AUTHORITY[""EPSG"",""6326""]],
                                PRIMEM[""Greenwich"",0,
                                    AUTHORITY[""EPSG"",""8901""]],
                                UNIT[""degree"",0.0174532925199433,
                                    AUTHORITY[""EPSG"",""9122""]],
                                AUTHORITY[""EPSG"",""4326""]],
                                PROJECTION[""Mercator_1SP""],
                                PARAMETER[""latitude_of_origin"",0],
                                PARAMETER[""longitude_of_origin"",0],
                                PARAMETER[""central_meridian"",0],
                                PARAMETER[""scale_factor"",1],
                                PARAMETER[""false_easting"",0],
                                PARAMETER[""false_northing"",0],
                                UNIT[""metre"",1,
                                    AUTHORITY[""EPSG"",""9001""]],
                                AXIS[""X"",EAST],
                                AXIS[""Y"",NORTH],
                                EXTENSION[""PROJ4"",""+proj=merc +a=6378137 +b=6378137 +lat_ts=0.0 +lon_0=0.0 +x_0=0.0 +y_0=0 +k=1.0 +units=m +nadgrids=@null +wktext +no_defs""],
                                AUTHORITY[""EPSG"",""3857""]]"

                });



        /// <summary>
        /// 
        /// </summary>
        /// <param name="geometry"></param>
        /// <param name="srid"></param>
        /// <returns></returns>
        public static Geometry ProjectTo(this Geometry geometry, int srid)
        {
            var transformation = _coordinateSystemServices.CreateTransformation(geometry.SRID, srid);

            var result = geometry.Copy();
            result.Apply(new MathTransformFilter(transformation.MathTransform));

            return result;
        }

        /// <summary>
        ///     Returns an array of points closest to the point in a specified point collection
        /// </summary>
        /// <param name="pointCollection"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static Coordinate? FindNearestPoint(GeometryCollection pointCollection, Coordinate target)
        {
            var targetPoint = new Point(target);

            double minDistance = double.MaxValue;
            Coordinate? nearest = null;

            for (int i = 0; i < pointCollection.NumGeometries; i++)
            {
                var geom = pointCollection.GetGeometryN(i);
                if (geom.Coordinate.X != targetPoint.X && geom.Coordinate.Y != targetPoint.Y)
                {
                    var result = DistanceOp.NearestPoints(geom, targetPoint);
                    double distance = result[0].Distance(result[1]);

                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearest = result[0].Equals2D(target) ? result[1] : result[0];
                    }
                }
            }

            return nearest;
        }

        public record AverageSpacing(double AverageLatDistance, double AverageLonDistance);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="points"></param>
        /// <returns></returns>
        public static AverageSpacing AverageNearestNeighborSpacingComponents(IList<(double Lat, double Lon)> points)
        {
            var coords = points
                .Select(p => new Coordinate(p.Lon, p.Lat))
                .ToList();

            double totalLatDistance = 0.0;
            double totalLonDistance = 0.0;

            foreach (var coord in coords)
            {
                double minDist = double.MaxValue;
                Coordinate nearestCoord = null;

                // Find nearest neighbor (using Euclidean for selection, same as before)
                foreach (var other in coords)
                {
                    if (other == coord) continue;
                    double dist = coord.Distance(other);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        nearestCoord = other;
                    }
                }

                if (nearestCoord != null)
                {
                    // Decompose the vector to the nearest neighbor into components
                    totalLatDistance += Math.Abs(nearestCoord.Y - coord.Y);
                    totalLonDistance += Math.Abs(nearestCoord.X - coord.X);
                }
            }

            int n = coords.Count;
            return new AverageSpacing(
                AverageLatDistance: totalLatDistance / n,
                AverageLonDistance: totalLonDistance / n
            );
        }

        /// <summary>
        /// 
        /// </summary>
        private class MathTransformFilter : ICoordinateSequenceFilter
        {
            private readonly MathTransform _transform;

            public MathTransformFilter(MathTransform transform)
                => _transform = transform;

            public bool Done => false;
            public bool GeometryChanged => true;

            public void Filter(CoordinateSequence seq, int i)
            {
                var x = seq.GetX(i);
                var y = seq.GetY(i);
                var z = seq.GetZ(i);
                _transform.Transform(ref x, ref y, ref z);
                seq.SetX(i, x);
                seq.SetY(i, y);
                seq.SetZ(i, z);
            }
        }
    }
}
