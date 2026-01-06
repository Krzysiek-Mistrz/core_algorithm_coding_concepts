namespace CoreConcepts
{
    public class MonotonicStack
    {
        /// <summary>
        /// For each num in array it finds greater number
        /// </summary>
        /// <param name="nums"></param>
        /// <returns>array where for each index is given greater num than for corresponding index in the array</returns>
        public static int[] NextGreater(int[] nums)
        {
            int n = nums.Length;
            int[] result = new int[n];
            Array.Fill(result, -1);
            Stack<int> stack = new Stack<int>();

            for (int i = 0; i < nums.Length; i++)
            {
                while (stack.Count > 0 && nums[stack.Peek()] < nums[i])
                {
                    int index = stack.Pop();
                    result[index] = nums[i];
                }
                stack.Push();
            }

            return result;
        }
    }
}