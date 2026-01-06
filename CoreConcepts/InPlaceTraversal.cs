namespace CoreConcepts
{
    public static class InPlaceTraversal
    {
        /// <summary>
        /// reverse linked list
        /// </summary>
        /// <param name="head">linked list node to original linked list</param>
        /// <returns>head to reversed list</returns>
        public static ListNode? ReverseList(this ListNode head)
        {
            ListNode current = head;
            LinkedListNode previous = null;

            while (current)
            {
                var current_next = current.Next;
                current.Next = previous;
                previous = current;
                current = current_next;
            }

            return previous;
        }
    }
}