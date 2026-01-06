namespace CoreConcepts
{
    public class ModifiedBinarySearch
    {   
        /// <summary>
        /// Finds the index of searched item using binary search
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="target"></param>
        /// <returns>(int) index of searched items</returns>
        public static int? BinarySearch(int[] arr, int target)
        {
            int left = 0;
            int right = arr.Length - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (arr[mid] == target)
                    return mid;
                else if (arr[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return null;
        }
    }
}