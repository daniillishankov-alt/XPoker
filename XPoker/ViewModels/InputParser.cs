namespace XPoker.ViewModels
{
    public static class InputParser
    {
        // Parses 1-based card numbers separated by spaces/commas into unique 0-based indices; invalid numbers are skipped
        public static List<int> ParseIndices(string input, int maxCount)
        {
            List<int> indices = new();
            if (string.IsNullOrWhiteSpace(input) || maxCount <= 0)
                return indices;

            foreach (string part in input.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!int.TryParse(part, out int number) || number < 1 || number > maxCount)
                    continue;

                int index = number - 1;
                if (!indices.Contains(index))
                    indices.Add(index);
            }

            return indices;
        }
    }
}
