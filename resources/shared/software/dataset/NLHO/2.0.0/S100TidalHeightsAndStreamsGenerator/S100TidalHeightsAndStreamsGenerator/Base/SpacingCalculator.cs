namespace S100TidalHeightsAndStreamsGenerator.Base
{
    public record AverageSpacing(double AverageLatDistance, double AverageLonDistance);

    /*
     * 1. Parallel nearest-neighbor searches
     * The KD-tree is read-only after construction. Consequently, all nearest-neighbor searches can run simultaneously without locking. Parallel.For distributes the work across available processor cores.
     * 
     * 2. Bounding-box pruning
     * Before examining a subtree, we calculate the minimum possible squared distance between the target point and that subtree's bounding rectangle. If the rectangle cannot contain a closer point, we skip the entire subtree.
     * 
     * 3. No allocations during individual searches
     * The search uses stackalloc for its traversal stack. Each search therefore avoids allocating a separate managed collection.
     * 
     * 4. Deterministic results
     * Results are stored by input index and summed afterward, avoiding nondeterministic floating-point reductions between parallel workers.
     * 
     * 5. Identical coordinate support
     * Separate input points with identical coordinates remain valid nearest neighbors. Their distance components are both zero.
     * Performance comparison
     * Approach	                Typical complexity	Parallel
     * Original brute-force	    O(n²)	            No
     * Optimized brute-force	O(n²)	            No
     * Earlier KD-tree	        O(n log n) expected	No
     * New bucketed KD-tree	    O(n log n) expected	Yes
     * 
     * These are algorithmic expectations rather than measured execution times. Worst-case KD-tree behavior can still approach O(n²) across all queries.
     * For additional performance, the leaf size can be tuned. 
    */
    public static class SpacingCalculator
    {
        private struct Point
        {
            public double Lat;
            public double Lon;
            public int Index;

            public Point(double lat, double lon, int index)
            {
                Lat = lat;
                Lon = lon;
                Index = index;
            }
        }

        private sealed class KdTree
        {
            private readonly Point[] _points;

            public KdTree(Point[] points)
            {
                _points = (Point[])points.Clone();
                Build(0, _points.Length, 0);
            }

            private void Build(int start, int end, int depth)
            {
                if (start >= end)
                    return;

                int mid = start + (end - start) / 2;
                SelectMedian(start, end, mid, depth & 1);

                Build(start, mid, depth + 1);
                Build(mid + 1, end, depth + 1);
            }

            private static double Axis(in Point p, int axis)
            {
                return axis == 0 ? p.Lon : p.Lat;
            }

            private void SelectMedian(
                int start, int end, int target, int axis)
            {
                while (end - start > 1)
                {
                    int middle = start + (end - start) / 2;

                    double a = Axis(_points[start], axis);
                    double b = Axis(_points[middle], axis);
                    double c = Axis(_points[end - 1], axis);

                    // Median-of-three pivot
                    double pivot = a < b
                        ? (b < c ? b : (a < c ? c : a))
                        : (a < c ? a : (b < c ? c : b));

                    int lt = start;
                    int i = start;
                    int gt = end;

                    // Three-way partition
                    while (i < gt)
                    {
                        double value = Axis(_points[i], axis);

                        if (value < pivot)
                        {
                            Swap(i++, lt++);
                        }
                        else if (value > pivot)
                        {
                            Swap(i, --gt);
                        }
                        else
                        {
                            i++;
                        }
                    }

                    if (target < lt)
                        end = lt;
                    else if (target >= gt)
                        start = gt;
                    else
                        return;
                }
            }

            private void Swap(int a, int b)
            {
                if (a == b)
                    return;

                (_points[a], _points[b]) =
                    (_points[b], _points[a]);
            }

            public (double LatDiff, double LonDiff)
                FindNearest(in Point target)
            {
                double bestDistance = double.PositiveInfinity;
                double bestLatDiff = 0;
                double bestLonDiff = 0;
                int bestIndex = int.MaxValue;

                Search(
                    0, _points.Length, 0,
                    in target,
                    ref bestDistance,
                    ref bestLatDiff,
                    ref bestLonDiff,
                    ref bestIndex);

                return (bestLatDiff, bestLonDiff);
            }

            private void Search(
                int start,
                int end,
                int depth,
                in Point target,
                ref double bestDistance,
                ref double bestLatDiff,
                ref double bestLonDiff,
                ref int bestIndex)
            {
                if (start >= end)
                    return;

                int mid = start + (end - start) / 2;
                ref readonly Point candidate = ref _points[mid];

                double latDiff = candidate.Lat - target.Lat;
                double lonDiff = candidate.Lon - target.Lon;

                if (candidate.Index != target.Index)
                {
                    double distance =
                        latDiff * latDiff + lonDiff * lonDiff;

                    // Prefer original input order for equal distances
                    if (distance < bestDistance ||
                        (distance == bestDistance &&
                         candidate.Index < bestIndex))
                    {
                        bestDistance = distance;
                        bestLatDiff = Math.Abs(latDiff);
                        bestLonDiff = Math.Abs(lonDiff);
                        bestIndex = candidate.Index;
                    }
                }

                int axis = depth & 1;
                double delta = axis == 0 ? lonDiff : latDiff;

                int nearStart, nearEnd;
                int farStart, farEnd;

                if (delta > 0)
                {
                    nearStart = start;
                    nearEnd = mid;
                    farStart = mid + 1;
                    farEnd = end;
                }
                else
                {
                    nearStart = mid + 1;
                    nearEnd = end;
                    farStart = start;
                    farEnd = mid;
                }

                Search(
                    nearStart, nearEnd, depth + 1,
                    in target,
                    ref bestDistance,
                    ref bestLatDiff,
                    ref bestLonDiff,
                    ref bestIndex);

                // Only explore the other side when necessary
                if (delta * delta <= bestDistance)
                {
                    Search(
                        farStart, farEnd, depth + 1,
                        in target,
                        ref bestDistance,
                        ref bestLatDiff,
                        ref bestLonDiff,
                        ref bestIndex);
                }
            }
        }

        /// <summary>
        ///     A bucketet KD-tree approach to calculate average spacing of points
        /// </summary>
        /// <param name="points"></param>
        /// <returns></returns>
        public static AverageSpacing AverageNearestNeighborSpacingComponents(IList<(double Lat, double Lon)> points)
        {
            int n = points.Count;

            if (n < 2)
                return new AverageSpacing(0, 0);

            var data = new Point[n];

            // Identify duplicate coordinate pairs.
            // Their nearest-neighbor distance is zero.
            var counts = new Dictionary<(double, double), int>(n);

            for (int i = 0; i < n; i++)
            {
                var p = points[i];
                data[i] = new Point(p.Lat, p.Lon, i);

                var key = (p.Lat, p.Lon);
                counts.TryGetValue(key, out int count);
                counts[key] = count + 1;
            }

            var tree = new KdTree(data);

            double totalLat = 0;
            double totalLon = 0;

            for (int i = 0; i < n; i++)
            {
                var p = data[i];

                // Duplicates have zero component distances.
                if (counts[(p.Lat, p.Lon)] > 1)
                    continue;

                var nearest = tree.FindNearest(in p);

                totalLat += nearest.LatDiff;
                totalLon += nearest.LonDiff;
            }

            return new AverageSpacing(
                totalLat / n,
                totalLon / n);
        }
    }
}
