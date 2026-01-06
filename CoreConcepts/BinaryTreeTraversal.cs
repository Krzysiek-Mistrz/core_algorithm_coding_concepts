using CoreConcepts; // Dodajemy aby móc korzystać z BinaryTree

namespace CoreConcepts
{
    public class BinaryTreeTraversal
    {
        public static void InOrderTraversal(BinaryTree root)
        {
            if (root != null)
            {
                InOrderTraversal(root.Left);
                System.Console.Write(root.Value + " ");
                InOrderTraversal(root.Right);
            }
        }

        public static void PreOrderTraversal(BinaryTree root)
        {
            if (root != null)
            {
                System.Console.Write(root.Value + " ");
                PreOrderTraversal(root.Left);
                PreOrderTraversal(root.Right);
            }
        }

        public static void PostOrderTraversal(BinaryTree root)
        {
            if (root != null)
            {
                PostOrderTraversal(root.Left);
                PostOrderTraversal(root.Right);
                System.Console.Write(root.Value + " ");
            }
        }
    }
}
