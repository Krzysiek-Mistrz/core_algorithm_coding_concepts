namespace CoreConcepts
{
    public class BackTracking
    {
        /// <summary>
        /// Prints out all Combinations of letters 2 create password
        /// </summary>
        /// <param name="route"></param>
        /// <param name="options"></param>
        public void Backtrack(List<char> route, char[] options)
        {
            if (route.Count == 3)
            {
                Console.WriteLine(string.Join(" ", route));
                return;
            }

            for (int i = 0; i < options.Length; i++)
            {
                route.Add(options[i]);

                Backtrack(route, options);

                route.RemoveAt(route.Count - 1);
            }
        }
    }
}