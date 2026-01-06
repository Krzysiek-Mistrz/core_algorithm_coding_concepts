namespace CoreConcepts
{
    public class PrefixSum
    {
        /// <summary>
        /// Finds the balance point in an array where the sum of elements to the left is equal to the sum of elements to the right.
        /// </summary>
        /// <param name="nums">The input array of integers.</param>
        /// <returns>The index of the balance point or null if no such point exists.</returns>
        public static int? balance_point(int[] nums)
        {
            if (nums == null || nums.Length == 0) 
                return null;

            int[] prefix_sum = new int[nums.Length];
            prefix_sum[0] = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                prefix_sum[i] = prefix_sum[i-1] + nums[i];
            }

            int total_sum = prefix_sum[prefix_sum.Length - 1];
            int left_sum;

            for (int i = 0; i < prefix_sum.Length; i++)
            {                
                int leftSum = (i == 0) ? 0 : prefix_sum[i - 1];
                int rightSum = total_sum - prefix_sum[i];

                if (leftSum == rightSum) return i;
            }

            return null;
        }
    }
}