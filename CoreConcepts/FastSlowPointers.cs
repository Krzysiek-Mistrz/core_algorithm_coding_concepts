namespace CoreConcepts
{
    public static class FastSlowPointers
    {
        /// <summary>
        /// finds if the given linked list has a cycle
        /// </summary>
        /// <param name="head"></param>
        /// <returns>true if linked list has a cycle and false if it doesnt have</returns>
        public static bool HasCycle(this ListNode head)
        {
            var slow = fast = head;

            while (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;

                if (slow == fast)
                    return true;
            }

            return false;
        }
    }
}