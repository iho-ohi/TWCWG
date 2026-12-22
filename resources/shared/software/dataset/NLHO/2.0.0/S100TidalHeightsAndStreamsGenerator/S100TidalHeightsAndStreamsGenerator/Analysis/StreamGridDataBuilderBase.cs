using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public abstract class StreamGridDataBuilderBase : StreamDataBuilderBase
    {
        public abstract float NO_DATA { get; set; }
        public abstract double X_MULT_FACTOR { get; set; }
        public abstract double Y_MULT_FACTOR { get; set; }

        public abstract int InterpolationRetries { get; set; }
        public abstract InterpolationType InterpolationMethod { get; set; }
        public abstract short InterpolationDistance { get; set; }

        /// <summary>
        ///     Return the first valid non NO_DATA values on the lat axis (Y)
        /// </summary>
        /// <param name="grid">waterleveldatacontainer its grid2data is used to look in</param>
        /// <param name="y">current y position in the grid</param>
        /// <param name="x">current x position in the grid</param>
        /// <param name="defaultAvg">if no valid value is found, return this default value. If no default is given return -1f (no value found)</param>
        /// <param name="maxDistance">max distance from cell to look for none NO_DATA value. -1 is unlimited</param>
        /// <returns></returns>
        protected (float, float) GetValidLatValues(StreamDataItem[,] grid, int y, int x, float defaultAvg = -1f, short maxDistance = -1)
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
                    !grid[y - dY, x].Speed.AboutEquals(NO_DATA))
                {
                    firstLatValue = grid[y - dY, x].Speed;
                }

                if (secondLatValue.AboutEquals(-1f) &&
                    (y + dY) < grid.GetLength(0) &&
                    !grid[y + dY, x].Speed.AboutEquals(NO_DATA))
                {
                    secondLatValue = grid[y + dY, x].Speed;
                }
            }
            while (!maxDistanceExceeded && (firstLatValue.AboutEquals(-1f) || secondLatValue.AboutEquals(-1f)) && ((y - dY) >= 0 || (y + dY) < grid.GetLength(0)));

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
        /// <param name="grid">waterleveldatacontainer its grid2data is used to look in</param>
        /// <param name="y">current y position in the grid</param>
        /// <param name="x">current x position in the grid</param>
        /// <param name="defaultAvg">if no valid value is found, return this default value. If no default is given return -1f (no value found)</param>
        /// <param name="maxDistance">max distance from cell to look for none NO_DATA value. -1 is unlimited</param>
        /// <returns></returns>
        protected (float, float) GetValidLonValues(StreamDataItem[,] grid, int y, int x, float defaultAvg = -1f, short maxDistance = 1)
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
                    !grid[y, x - dX].Speed.AboutEquals(NO_DATA))
                {
                    firstLonValue = grid[y, x - dX].Speed;
                }

                if (secondLonValue.AboutEquals(-1f) &&
                    (x + dX) < grid.GetLength(1) &&
                    !grid[y, x + dX].Speed.AboutEquals(NO_DATA))
                {
                    secondLonValue = grid[y, x + dX].Speed;
                }
            }
            while (!maxDistanceExceeded && (firstLonValue.AboutEquals(-1f) || secondLonValue.AboutEquals(-1f)) && ((x - dX) >= 0 || (x + dX) < grid.GetLength(1)));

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
    }
}
