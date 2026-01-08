namespace CoreConcepts
{
    public class DynamicProgramming
    {
        /// <summary>
        /// Finds on how many ways we can climb up to n stairs by walking only by 1 or 2 stairs
        /// </summary>
        /// <param name="n"></param>
        /// <returns>dp[n] (int) how many ways we can go up to n'th stairs</returns>
        public int ClimbDP(int n)
        {
            if (n <= 2) return n;

            int[] dp = new int[n+1];
            dp[1] = 1; // 1=1
            dp[2] = 2; // 2=1+1 v 2=2

            for (int i = 3; i <= n; i++)
                dp[i] = dp[i - 1] + dp[i - 2];

            return dp[n];
        }
    }
}