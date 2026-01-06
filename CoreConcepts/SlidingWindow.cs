namespace CoreConcepts
{
    public class SlidingWindow
    {
        /// <summary>
        /// Finds the max sum subarray within given int array
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="k"></param>
        /// <returns>Max sum of subarray withing the array</returns>
        public static int max_sum_subarray(int[] nums, int k)
        {
            int windowed_sum = 0;
            int max_sum = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                windowed_sum += nums[i];

                if (i >= k - 1)
                {
                    max_sum = Math.Max(max_sum, windowed_sum);
                    windowed_sum -= nums[i - k + 1];
                }
            }

            return max_sum;
        }
    }
}