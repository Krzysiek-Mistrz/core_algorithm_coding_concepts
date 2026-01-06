namespace CoreConcepts
{
    public class TwoPointers
    {
        /*
            @brief Czy w posortowanej liście są dwie liczby dające sumę 'target'?
            @return (bool) tak/nie
            @params nums - tablica liczb posortowanych, target - suma
        */
        public static bool two_sum(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;

            while (left < right)
            {
                if ((left + right) == target)
                    return true;
                else if ((left + right) < target) {
                    left++;
                }
                else {
                    right--;
                }
            }

            return false;
        }
    }
}
