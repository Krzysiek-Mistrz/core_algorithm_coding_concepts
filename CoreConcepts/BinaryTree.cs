namespace CoreConcepts
{
    public class BinaryTree
    {
        public int Value { get; set; }
        public BinaryTree Left { get; set; }
        public BinaryTree Right { get; set; }

        public BinaryTree(int value)
        {
            this.Value = value;
            this.Left = null;
            this.Right = null;
        }
    }
}
