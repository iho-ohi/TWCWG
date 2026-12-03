using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Conversion
{
    public class MSLConverter : VerticalReferenceSystemConverterBase
    {
        public float NO_DATA { get; set; } = -9999f;
        public Geometry? Boundary { get; set; } = null; 

        private NetTopologySuite.Geometries.GeometryCollection? CorrectionGeometryCollection { get; set; } = null;
        private Dictionary<string, float> CorrectionFactorLookup = new Dictionary<string, float>();

        public delegate void ProgressFunction();
        public event ProgressFunction? Progress;

        /// <summary>
        ///     Convert Water Level Data from MSL to LAT for the Netherlands Continental Area
        /// </summary>
        /// <returns></returns>
        public override bool ConvertToLAT()
        {
            if (ReadConversionMatrix() && CorrectionGrid.Length > 0)
            {
                var localGeometryCollection = new NetTopologySuite.Geometries.GeometryCollection(CorrectionGrid.Select(q => q.Geometry).ToArray());
                if (Data.Length > 0)
                {
                    var allPointGeometries = new List<NetTopologySuite.Geometries.Point>();
                    foreach (WaterLevelDataItem dataInstance in Data[0].Grid2DData)
                    {
                        allPointGeometries.Add(new NetTopologySuite.Geometries.Point(dataInstance.Longitude, dataInstance.Latitude));
                    }
                    var allPointCollection = new NetTopologySuite.Geometries.GeometryCollection(allPointGeometries.ToArray());

                    CorrectionGeometryCollection = localGeometryCollection.Intersection(allPointCollection.Envelope) as NetTopologySuite.Geometries.GeometryCollection;
                }
                else
                {
                    CorrectionGeometryCollection = localGeometryCollection;
                }

                foreach (Types.WaterLevelDataContainer dataInstance in Data)
                {
                    Progress?.Invoke();

                    if (dataInstance.LinearData != null && dataInstance.LinearData.Count > 0 && !ConvertLinearDataToLat()!)
                    {
                        return false;
                    }

                    if (dataInstance.Grid2DData != null && dataInstance.Grid2DData.Length > 0 && !ConvertGridDataToLat(dataInstance))
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xTransformedDim"></param>
        /// <param name="yTransformedDim"></param>
        /// <param name="lowerX"></param>
        /// <param name="lowerY"></param>
        /// <param name="upperX"></param>
        /// <param name="upperY"></param>
        /// <param name="stepX"></param>
        /// <param name="stepY"></param>
        /// <param name="radius"></param>
        /// <returns></returns>
        public override float[,] GetConversionMatrix(int xTransformedDim, int yTransformedDim, double lowerX, double lowerY, double upperX, double upperY, double stepX, double stepY, int radius = 5)
        {
            var conversionMatrix = new float[yTransformedDim, xTransformedDim];
            for (int y = 0; y < yTransformedDim; y++) // lat
            {
                for (int x = 0; x < xTransformedDim; x++) // lon
                {
                    conversionMatrix[y, x] = NO_DATA;
                }
            }

            if (ReadConversionMatrix() && CorrectionGrid.Length > 0)
            {
                foreach (VerticalReferenceCorrectionGridItem item in CorrectionGrid)
                {
                    Progress?.Invoke();

                    if (item.Longitude >= lowerX &&
                        item.Longitude <= upperX &&
                        item.Latitude >= lowerY &&
                        item.Latitude <= upperY) 
                    {
                        var xPos = (int)((item.Longitude - lowerX) / stepX);
                        var yPos = (int)((item.Latitude - lowerY) / stepY);
                        xPos = xPos >= xTransformedDim ? xTransformedDim - 1 : xPos;
                        yPos = yPos >= yTransformedDim ? yTransformedDim - 1 : yPos;

                        if (item.Correction > conversionMatrix[yPos, xPos])
                        {
                            // Fill in correction value to a circle with a radius of 5 cell items at the specified x, y position in the correction grid. This should avoid NO_DATA cells.                            
                            // The calculation with the radius can lead to the circle being over the limits of the array. The for loops check for boundary crossings
                            for (int y = (yPos - radius < 0 ? 0 : yPos - radius); y < (yPos + radius > conversionMatrix.GetLength(0) ? conversionMatrix.GetLength(0) : yPos + radius); y++)
                            {
                                for (int x = (xPos - radius < 0 ? 0 : xPos - radius); x < (xPos + radius > conversionMatrix.GetLength(1) ? conversionMatrix.GetLength(1) : xPos + radius); x++)
                                {
                                    int dX = x - xPos;
                                    int dY = y - yPos;

                                    if (dX * dX + dY * dY <= (radius * radius))
                                    {
                                        conversionMatrix[y, x] = item.Correction;
                                    }
                                }
                            }                            
                        }
                    }
                }
            }

            return conversionMatrix;
        }

        #region Private Methods

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private bool ReadConversionMatrix()
        {
            if (File.Exists(@"Support\LAT2006cm.xyz"))
            {
                string[] xyzContent = File.ReadAllLines(@"Support\LAT2006cm.xyz");

                float minLat = float.MaxValue;
                float maxLat = float.MinValue;
                float minLon = float.MaxValue;
                float maxLon = float.MinValue;

                var localGrid = new List<VerticalReferenceCorrectionGridItem>();
                foreach (string xyzLine in xyzContent)
                {
                    string[] splittedLine = xyzLine.Split(' ');
                    if (splittedLine.Length == 3)
                    {
                        var lat = float.Parse(splittedLine[0].Replace(".", ","));
                        var lon = float.Parse(splittedLine[1].Replace(".", ","));

                        if (lat < minLat)
                        {
                            minLat = lat;
                        }
                        if (lat > maxLat)
                        {
                            maxLat = lat;
                        }
                        if (lon < minLon)
                        {
                            minLon = lon;
                        }
                        if (lon > maxLon)
                        {
                            maxLon = lon;
                        }

                        var correctionFactor = float.Parse(splittedLine[2].Replace(".", ","));

                        var gridItem = new VerticalReferenceCorrectionGridItem() { Latitude = lat, Longitude = lon, Correction = correctionFactor };
                        localGrid.Add(gridItem);
                    }
                }

                Boundary = new NetTopologySuite.Geometries.Polygon(
                    new NetTopologySuite.Geometries.LinearRing(new NetTopologySuite.Geometries.Coordinate[]
                    {
                        new NetTopologySuite.Geometries.Coordinate(minLon, minLat),
                        new NetTopologySuite.Geometries.Coordinate(minLon, maxLat),
                        new NetTopologySuite.Geometries.Coordinate(maxLon, maxLat),
                        new NetTopologySuite.Geometries.Coordinate(maxLon, minLat),
                        new NetTopologySuite.Geometries.Coordinate(minLon, minLat)
                    }));

                localGrid = CreateGeometries(localGrid);
                CorrectionGrid = localGrid.ToArray();
                return true;
            }

            return false;
        }

        /// <summary>
        ///     Creates geometry grid from the supplied grid points. It also creates a lookup table for the correction factors
        /// </summary>
        /// <param name="localGrid"></param>
        /// <returns></returns>
        private List<VerticalReferenceCorrectionGridItem> CreateGeometries(List<VerticalReferenceCorrectionGridItem> localGrid)
        {
            if (localGrid.Count > 1)
            {                
                foreach (VerticalReferenceCorrectionGridItem gridItem in localGrid)
                {
                    CorrectionFactorLookup.Add($"{gridItem.Latitude}_{gridItem.Longitude}", gridItem.Correction);

                    var newGridGeometry = new NetTopologySuite.Geometries.Point(new NetTopologySuite.Geometries.Coordinate(gridItem.Longitude, gridItem.Latitude));
                    gridItem.Geometry = newGridGeometry;
                }

                return localGrid;
            }

            return new List<VerticalReferenceCorrectionGridItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool ConvertLinearDataToLat()
        {


            return false;
        }

        /// <summary>
        ///     Method reduces MSL to LAT by checking on the geometries. If the grid point is within the 
        ///     reduction grid geometry collection (for lack of better word) it applies the correction factor
        ///     assigned to that reduction grid cell. 
        /// </summary>
        /// <returns></returns>
        private bool ConvertGridDataToLat(Types.WaterLevelDataContainer dataInstance)
        {
            if (CorrectionGeometryCollection != null)
            {
                foreach (WaterLevelDataItem dataItem in dataInstance.Grid2DData)
                {
                    if (dataItem.Height != -9999f)
                    {
                        var dataItemPoint = new NetTopologySuite.Geometries.Point(dataItem.Longitude, dataItem.Latitude);
                        NetTopologySuite.Geometries.Geometry bufferedDataItemPoint = dataItemPoint.Buffer(0.01);

                        NetTopologySuite.Geometries.Geometry? pointFound = null;
                        foreach(NetTopologySuite.Geometries.Geometry? geom in CorrectionGeometryCollection)
                        {
                            if (geom != null)
                            {
                                // this could be improved. Now the method loops over all reduction grid cells to find the 
                                // relevant reduction value. It would be smarter to do just an intersection between the two
                                // geometries and see which area would be intersected. However NetTopologySuite refuces to do this.
                                if (geom.Within(bufferedDataItemPoint))
                                {
                                    pointFound = geom;
                                    break;
                                }
                            }
                        }

                        if (pointFound is NetTopologySuite.Geometries.Point point)
                        {
                            var id = $"{Math.Round(point.Y, 5)}_{Math.Round(point.X, 5)}";
                            float correctionFactor = CorrectionFactorLookup[id];
                            dataItem.Height -= correctionFactor;
                        }
                    }
                }

                return true;
            }

            return false;
        }

        #endregion
    }
}
