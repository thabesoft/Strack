using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.Extensions;


internal static class CollectionSimplifyExtensions
{
    extension<T>(IReadOnlyList<T> values)
    {
        /// <summary>
        /// 按固定步长对序列进行抽稀，每隔 <paramref name="step"/> 个元素取第一个
        /// </summary>
        /// <param name="step">
        /// 步长，必须大于 0。值为 1 时返回原序列；值越大，抽稀后密度越低。
        /// </param>
        /// <returns>抽稀后的序列，按原顺序返回索引为 0、step、2*step… 的元素。</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/> 小于等于 0。</exception>
        public IEnumerable<T> SimplifyByStep(int step)
        {
            if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step), "skip 必须大于 0");
            if (step == 1) return values;

            return SimplifySkipIterator();

            IEnumerable<T> SimplifySkipIterator()
            {
                for (int i = 0; i < values.Count; i += step)
                    yield return values[i];
            }
        }

        /// <summary>
        /// 按等间隔均匀抽稀，使结果数量不超过 <paramref name="maxCount"/>。
        /// 保留首尾元素，中间均匀取点；仅降密度，不判断几何形状
        /// </summary>
        /// <param name="maxCount">目标最大数量，必须大于 0</param>
        /// <returns>抽稀后的序列，数量不超过 <paramref name="maxCount"/>。</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxCount"/> 小于等于 0</exception>
        public IEnumerable<T> SimplifyByCount(int maxCount)
        {
            if (maxCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxCount), "目标数量必须大于 0");

            var n = values.Count;
            if (n <= maxCount)
                return values;

            if (maxCount == 1)
                return [values[0]];

            var result = new List<T>(maxCount);
            var lastIndex = -1;

            for (int i = 0; i < maxCount; i++)
            {
                // 首尾对齐：i=0 取 0，i=maxCount-1 取 n-1
                var index = (int)Math.Round((double)i * (n - 1) / (maxCount - 1));
                if (index != lastIndex)   // 去重，防止取整重复
                {
                    result.Add(values[index]);
                    lastIndex = index;
                }
            }

            return result;
        }


        /// <summary>
        /// Douglas-Peucker 路径简化。
        /// </summary>
        /// <param name="tolerance">容差：点到线段的垂直距离小于此值则丢弃中间点</param>
        public IReadOnlyList<T> SimplifyByDouglasPeucker(Func<T, GeoCoordinate?> selector, Length tolerance) =>
            DouglasPeucker(values, selector, tolerance);
    }


    extension(IReadOnlyList<GeoCoordinate> coordinates)
    {
        /// <summary>
        /// Douglas-Peucker 路径简化。
        /// </summary>
        /// <param name="tolerance">容差：点到线段的垂直距离小于此值则丢弃中间点</param>
        public IReadOnlyList<GeoCoordinate> SimplifyByDouglasPeucker(Length tolerance) =>
            DouglasPeucker(coordinates, static x => x, tolerance);
    }

    private static IReadOnlyList<TValue> DouglasPeucker<TValue>(
        IReadOnlyList<TValue> coordinates,
        Func<TValue, GeoCoordinate?> selector,
        Length tolerance)
    {
        if (coordinates.Count <= 2) return coordinates;

        var keep = new bool[coordinates.Count];
        keep[0] = keep[^1] = true;
        SimplifySegment(coordinates, selector, 0, coordinates.Count - 1, tolerance.Meters, keep);

        var result = new List<TValue>(coordinates.Count);

        for (int i = 0; i < coordinates.Count; i++)
            if (keep[i]) result.Add(coordinates[i]);
        return result;


        static void SimplifySegment<T>(IReadOnlyList<T> pts, Func<T, GeoCoordinate?> selector, int start, int end, double tol, bool[] keep)
        {
            if (end - start < 2) return;

            double maxDist = 0;
            int maxIndex = -1;

            for (int i = start + 1; i < end; i++)
            {
                var p = selector(pts[i]);
                var a = selector(pts[start]);
                var b = selector(pts[end]);

                if (!p.HasValue || !a.HasValue || !b.HasValue) continue;

                double d = PerpendicularDistanceMeters(p.Value, a.Value, b.Value);
                if (d > maxDist)
                {
                    maxDist = d;
                    maxIndex = i;
                }
            }

            if (maxDist > tol && maxIndex >= 0)
            {
                keep[maxIndex] = true;
                SimplifySegment(pts, selector, start, maxIndex, tol, keep);
                SimplifySegment(pts, selector, maxIndex, end, tol, keep);
            }
        }

        // 点到线段的垂直距离（米），用局部平面近似
        static double PerpendicularDistanceMeters(GeoCoordinate p, GeoCoordinate a, GeoCoordinate b)
        {
            // 以 a 为原点做局部平面投影：纬度方向 1° ≈ 111_320 m，经度方向乘 cos(lat)
            double latRad = a.Latitude * Math.PI / 180.0;
            const double mPerLat = 111_320.0;
            double mPerLon = 111_320.0 * Math.Cos(latRad);

            const double ax = 0, ay = 0;
            double bx = (b.Longitude - a.Longitude) * mPerLon;
            double by = (b.Latitude - a.Latitude) * mPerLat;
            double px = (p.Longitude - a.Longitude) * mPerLon;
            double py = (p.Latitude - a.Latitude) * mPerLat;

            double dx = bx - ax, dy = by - ay;
            double len2 = (dx * dx) + (dy * dy);
            if (len2 < 1e-9) // a、b 重合，用点到点距离
                return Math.Sqrt((px * px) + (py * py));

            // 投影参数 t 限制在 [0,1]，求点到线段（非无限直线）的距离
            double t = (((px - ax) * dx) + ((py - ay) * dy)) / len2;
            t = Math.Clamp(t, 0.0, 1.0);
            double projX = ax + (t * dx), projY = ay + (t * dy);
            double ex = px - projX, ey = py - projY;
            return Math.Sqrt((ex * ex) + (ey * ey));
        }
    }
}
