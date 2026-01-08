using CoreConcepts;

namespace CoreConcepts
{
    public class Dfs
    {
        /// <summary>
        /// Prints out entire graph via DFS algorithm
        /// </summary>
        /// <param name="root">BinaryTree object</param>
        public static void Dfs(BinaryTree root)
        {
            if (root == null)
                return;

            Console.WriteLine(root.Value);
            Dfs(root.Left);
            Dfs(root.Right);
        }
    }
}