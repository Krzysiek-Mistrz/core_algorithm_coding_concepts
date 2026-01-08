using CoreConcepts;

namespace CoreConcepts
{
    public class Bfs
    {
        /// <summary>
        /// Prints out entire graph via BFS algorithm
        /// </summary>
        /// <param name="root">BinaryTree object</param>
        public static void Bfs(BinaryTree root)
        {
            if (root == null)
                return;

            Queue<BinaryTree> queue = new Queue<BinaryTree>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();

                Console.WriteLine(node.Value);

                if (node.Left != null)
                    queue.Enqueue(node.Left);
                if (node.Right != null)
                    queue.Enqueue(node.Right);
            }
        }
    }
}