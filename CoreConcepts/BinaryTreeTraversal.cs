namespace CoreConcepts
{
    public class BinaryTreeTraversal
    {
        /// <summary>
        /// Traverses through entire binary tree with printing the values in it.
        /// </summary>
        /// <param name="root"></param>
        public static void InOrderTraversal(BinaryTree root)
        {
            if (!Convert.ToBoolean(root.Value))
                return;
            
            InOrderTraversal(root.Left);
            Console.Write(root.Value);
            InOrderTraversal(root.Right);
        }
    }
}