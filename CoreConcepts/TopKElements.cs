using System.Reflection.Metadata;

namespace CoreConcepts
{
    public class TopKElements
    {
        /// <summary>
        /// Finds top 3 elements 4 array and writes them down in console
        /// </summary>
        /// <param name="nums"></param>
        public static void TopThreeNums(int[] nums)
        {
            const int k = 3;
            // which means that deque removes elem with min priority
            PriorityQueue<int, int> min_heap = new PriorityQueue<int, int>();

            foreach (var elem in nums)
            {
                min_heap.Enqueue(elem, elem);

                if (min_heap.Count > k)
                    min_heap.Dequeue();
            }

            Console.WriteLine($"Top {k} max elements:");
            while (min_heap.Count > 0)
                Console.WriteLine(min_heap.Dequeue());
        }
    }
}