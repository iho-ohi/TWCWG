using S100TidalHeightsAndStreamsGenerator.Types;
using NetTopologySuite.Geometries;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public abstract class WaterLevelGridDataBuilderBase : WaterLevelDataBuilderBase
    {
        #region Properties

        public abstract float NO_DATA { get; set; } 
        public abstract double X_MULT_FACTOR { get; set; } 
        public abstract double Y_MULT_FACTOR { get; set; } 
        public abstract float WaterLevelThreshold { get; set; }
        public abstract int InterpolationRetries { get; set; }
        public abstract InterpolationType InterpolationMethod { get; set; }
        public abstract short InterpolationDistance { get; set; }
        public abstract int VerticalCS { get; set; }

        #endregion

        public abstract Geometry? GetBoundingBox();
        public abstract Geometry? GetBoundingBox(WaterLevelDataContainer[] instances, bool noBuffer = false);
        public abstract Geometry? GetBoundingBox(Dictionary<long, WaterLevelDataItem[,]> instances);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <param name="boundary"></param>
        /// <returns></returns>
        protected WaterLevelDataContainer[] CropToBoundary(WaterLevelDataContainer[] instances, Geometry boundary)
        {
            if (instances.Length > 0)
            {
                var newTimeInstances = new List<WaterLevelDataContainer>();

                foreach (WaterLevelDataContainer timeInstance in instances)
                {
                    var minX = timeInstance.Grid2DData.GetLength(1);
                    var minY = timeInstance.Grid2DData.GetLength(0);
                    var maxX = -1;
                    var maxY = -1;

                    // clip the grid data to the boundary
                    for (int y = 0; y < timeInstance.Grid2DData.GetLength(0); y++)
                    {
                        for (int x = 0; x < timeInstance.Grid2DData.GetLength(1); x++)
                        {
                            if (timeInstance.Grid2DData[y, x] != null)
                            {
                                var point = new NetTopologySuite.Geometries.Point(new Coordinate(timeInstance.Grid2DData[y, x].Longitude, timeInstance.Grid2DData[y, x].Latitude));
                                if (boundary.Contains(point) && timeInstance.Id == instances[0].Id)
                                {
                                    // Initialize min and max values only from the first timeinstance

                                    if (x < minX)
                                    {
                                        minX = x;
                                    }

                                    if (x > maxX)
                                    {
                                        maxX = x;
                                    }

                                    if (y < minY)
                                    {
                                        minY = y;
                                    }

                                    if (y > maxY)
                                    {
                                        maxY = y;
                                    }
                                }
                            }
                        }
                    }

                    // if no crop could be determined (i.e. the product falls outside of the specified crop boundary is one reason) the original series is returned
                    if (minX == timeInstance.Grid2DData.GetLength(1) &&
                        minY == timeInstance.Grid2DData.GetLength(0) &&
                        maxX == -1 &&
                        maxY == -1)
                    {
                        return instances;
                    }

                    // this creates a cropped grid based on the original settings of the input grid, i.e. no actual 
                    // new grid is created with a different cell size and all that. This method just selects the part
                    // of the input grid that falls within the specified boundary.
                    var croppedGrid = new WaterLevelDataItem[maxY - minY, maxX - minX];
                    for (int y = minY; y < maxY; y++)
                    {
                        for (int x = minX; x < maxX; x++)
                        {
                            croppedGrid[y - minY, x - minX] = timeInstance.Grid2DData[y, x];
                        }
                    }

                    newTimeInstances.Add(new WaterLevelDataContainer
                    {
                        Id = timeInstance.Id,
                        Grid2DData = croppedGrid,
                        LinearData = new List<WaterLevelDataItem>()
                    });
                }

                return newTimeInstances.ToArray();
            }

            return instances;
        }

        /// <summary>
        ///     Return the first valid non NO_DATA values on the lat axis (Y)
        /// </summary>
        /// <param name="timeInstance">waterleveldatacontainer its grid2data is used to look in</param>
        /// <param name="y">current y position in the grid</param>
        /// <param name="x">current x position in the grid</param>
        /// <param name="defaultAvg">if no valid value is found, return this default value. If no default is given return -1f (no value found)</param>
        /// <param name="maxDistance">max distance from cell to look for none NO_DATA value. -1 is unlimited</param>
        /// <returns></returns>
        protected (float, float) GetValidLatHeightValues(WaterLevelDataContainer timeInstance, int y, int x, float defaultAvg = -1f, short maxDistance = -1)
        {
            var firstLatValue = -1f;
            var secondLatValue = -1f;
            int dY = 0;
            bool maxDistanceExceeded = false;

            do
            {
                if (maxDistance == -1 || dY < maxDistance)
                {
                    dY++;
                }
                else
                {
                    maxDistanceExceeded = true;
                }

                if (firstLatValue.AboutEquals(-1f) &&
                    (y - dY) >= 0 &&
                    !timeInstance.Grid2DData[y - dY, x].Height.AboutEquals(NO_DATA))
                {
                    firstLatValue = timeInstance.Grid2DData[y - dY, x].Height;
                }

                if (secondLatValue.AboutEquals(-1f) &&
                    (y + dY) < timeInstance.Grid2DData.GetLength(0) &&
                    !timeInstance.Grid2DData[y + dY, x].Height.AboutEquals(NO_DATA))
                {
                    secondLatValue = timeInstance.Grid2DData[y + dY, x].Height;
                }
            }
            while (!maxDistanceExceeded && (firstLatValue.AboutEquals(-1f) || secondLatValue.AboutEquals(-1f)) && ((y - dY) >= 0 || (y + dY) < timeInstance.Grid2DData.GetLength(0)));

            if (!defaultAvg.AboutEquals(-1f))
            {
                if (firstLatValue.AboutEquals(-1f) && !secondLatValue.AboutEquals(-1f))
                {
                    firstLatValue = secondLatValue;
                }
                else if (secondLatValue.AboutEquals(-1f) && !firstLatValue.AboutEquals(-1f))
                {
                    secondLatValue = firstLatValue;
                }
                else if (firstLatValue.AboutEquals(-1f) && secondLatValue.AboutEquals(-1f))
                {
                    firstLatValue = defaultAvg;
                    secondLatValue = defaultAvg;
                }
            }

            return (firstLatValue, secondLatValue);
        }

        /// <summary>
        ///     Return the first valid non NO_DATA values on the lon axis (X)
        /// </summary>
        /// <param name="timeInstance">waterleveldatacontainer its grid2data is used to look in</param>
        /// <param name="y">current y position in the grid</param>
        /// <param name="x">current x position in the grid</param>
        /// <param name="defaultAvg">if no valid value is found, return this default value. If no default is given return -1f (no value found)</param>
        /// <param name="maxDistance">max distance from cell to look for none NO_DATA value. -1 is unlimited</param>
        /// <returns></returns>
        protected (float, float) GetValidLonHeightValues(WaterLevelDataContainer timeInstance, int y, int x, float defaultAvg = -1f, short maxDistance = 1)
        {
            var firstLonValue = -1f;
            var secondLonValue = -1f;
            int dX = 0;
            bool maxDistanceExceeded = false;

            do
            {
                if (maxDistance == -1 || dX < maxDistance)
                {
                    dX++;
                }
                else
                {
                    maxDistanceExceeded = true;
                }

                if (firstLonValue.AboutEquals(-1f) &&
                    (x - dX) >= 0 &&
                    !timeInstance.Grid2DData[y, x - dX].Height.AboutEquals(NO_DATA))
                {
                    firstLonValue = timeInstance.Grid2DData[y, x - dX].Height;
                }

                if (secondLonValue.AboutEquals(-1f) &&
                    (x + dX) < timeInstance.Grid2DData.GetLength(1) &&
                    !timeInstance.Grid2DData[y, x + dX].Height.AboutEquals(NO_DATA))
                {
                    secondLonValue = timeInstance.Grid2DData[y, x + dX].Height;
                }
            }
            while (!maxDistanceExceeded && (firstLonValue.AboutEquals(-1f) || secondLonValue.AboutEquals(-1f)) && ((x - dX) >= 0 || (x + dX) < timeInstance.Grid2DData.GetLength(1)));

            if (!defaultAvg.AboutEquals(-1f))
            {
                if (firstLonValue.AboutEquals(-1f) && !secondLonValue.AboutEquals(-1f))
                {
                    firstLonValue = secondLonValue;
                }
                else if (secondLonValue.AboutEquals(-1f) && !firstLonValue.AboutEquals(-1f))
                {
                    secondLonValue = firstLonValue;
                }
                else if (firstLonValue.AboutEquals(-1f) && secondLonValue.AboutEquals(-1f))
                {
                    firstLonValue = defaultAvg;
                    secondLonValue = defaultAvg;
                }
            }

            return (firstLonValue, secondLonValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string[] Requirements()
        {
            if (_templateXmlDocument == null)
            {
                throw new InvalidOperationException("Template XML document is not initialized.");
            }

            var requiredVariables = new List<string>();
            XmlNode? xDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='xData']");
            if (xDataNode != null)
            {
                var xDataString = xDataNode.InnerText ?? "";
                if (!String.IsNullOrEmpty(xDataString))
                {
                    requiredVariables.Add($"var:{xDataString}");
                }
            }

            XmlNode? yDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='yData']");
            if (yDataNode != null)
            {
                var yDataString = yDataNode.InnerText ?? "";
                if (!String.IsNullOrEmpty(yDataString))
                {
                    requiredVariables.Add($"var:{yDataString}");
                }
            }

            XmlNode? timeDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='timeData']");
            if (timeDataNode != null)
            {
                var timeDataString = timeDataNode.InnerText ?? "";
                if (!String.IsNullOrEmpty(timeDataString))
                {
                    requiredVariables.Add($"var:{timeDataString}");
                }
            }

            XmlNode? sepDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='sepData']");
            if (sepDataNode != null)
            {
                var sepDataString = sepDataNode.InnerText ?? "";
                if (!String.IsNullOrEmpty(sepDataString))
                {
                    requiredVariables.Add($"var:{sepDataString}");
                }
            }

            return requiredVariables.ToArray();
        }
    }
}
