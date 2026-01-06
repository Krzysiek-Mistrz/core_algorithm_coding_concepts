using System.Numerics;

namespace CoreConcepts
{
    public class OverlappingIntervals
    {
        /// <summary>
        /// Merges the colliding intervals and returns the result as a new array of intervals
        /// </summary>
        /// <param name="intervals"></param>
        /// <returns>Non colliding array of intervals</returns>
        public static int[] MergeIntervals(int[][] intervals)
        {
            Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));
            List<int[]> merged = new List<int[]>();
            merged.Add(intervals[0]);
            
            foreach (var current in intervals.Skip(1))
            {
                var last = merged.Last();

                if (current[0] <= last[1])
                    last[1] = Math.Max(last[1], current[1]);
                else
                    merged.Add(current);
            }

            return merged.Select(interval => interval).ToArray();
        }
    }
}