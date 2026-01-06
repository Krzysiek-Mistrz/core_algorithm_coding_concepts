namespace Coreconcepts
{
    /// <summary>
    /// Binary tree class
    /// </summary>
    public class BinaryTree
    {
        public int Value { get; set; }
        public BinaryTree Left { get; set; }
        public BinaryTree Right { get; set; }

        public BinaryTree(int value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }
}