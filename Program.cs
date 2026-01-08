using CoreConcepts;
using System;

namespace MyProjectNamespace
{
    class Program
    {
        static void Main(string[] args)
        {
            // Example for BFS
            BinaryTree bfsRoot = new BinaryTree(); // Assuming BinaryTree is defined somewhere in CoreConcepts namespace
            Bfs.Bfs(bfsRoot);

            // Example for DFS
            Dfs.Dfs(bfsRoot);

            // Example for Overlapping Intervals
            int[][] intervals = new int[][] { new int[] { 1, 3 }, new int[] { 2, 6 }, new int[] { 8, 10 }, new int[] { 15, 18 } };
            int[] mergedIntervals = OverlappingIntervals.MergeIntervals(intervals);
            Console.WriteLine("Merged Intervals: ");
            foreach (var interval in mergedIntervals)
            {
                Console.Write($"[{interval}] ");
            }

            // Example for Sliding Window
            int[] nums = new int[] { 1, 3, -1, -3, 5, 3, 6, 7 };
            int k = 3;
            int maxSumSubarray = SlidingWindow.max_sum_subarray(nums, k);
            Console.WriteLine("\nMax Sum Subarray of size " + k + ": " + maxSumSubarray);

            // Example for Top K Elements
            int[] numsTopK = new int[] { 1, 1, 1, 2, 2, 3 };
            TopKElements.TopThreeNums(numsTopK);
        }
    }
}
