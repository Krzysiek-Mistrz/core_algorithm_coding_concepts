namespace CoreConcepts
{
    public class MatrixTraversal
    {
        /// <summary>
        /// changes each cell of island in matrix from 1's 2 0's
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="r"></param>
        /// <param name="c"></param>
        public void SinkIslandDfs(int[][] grid, int r, int c)
        {
            if (r < 0 || c < 0 || r >= grid.Length || c >= grid[0].Length)
                return;

            if (grid[r][c] == 0)
                return;

            grid[r][c] = 0;

            SinkIslandDfs(grid, r, c + 1);
            SinkIslandDfs(grid, r + 1, c);
            SinkIslandDfs(grid, r, c - 1);
            SinkIslandDfs(grid, r - 1, c);
        }

        /// <summary>
        /// Finds number of islands of 1's
        /// </summary>
        /// <param name="grid"></param>
        /// <returns>num_of_islands (int) which is num of islands found</returns>
        public static int CountIslands(int[][] grid)
        {
            if (grid == null || grid.Length == 0) 
                return 0;

            int num_of_islands = 0;

            for (int i = 0; i < grid.Length; i++)
                for (int j = 0; j < grid[0].Length; j++) 
                    if (grid[i][j] == 1) { 
                        num_of_islands++;
                        SinkIslandDfs(grid, i, j);
                    }

            return num_of_islands;
        }
    }
}
