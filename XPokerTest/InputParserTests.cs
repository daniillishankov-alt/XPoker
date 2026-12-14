using XPoker.ViewModels;

namespace XPokerTest
{
    public class InputParserTests
    {
        [Theory]
        [InlineData("1 3 5", 8, new[] { 0, 2, 4 })]
        [InlineData("1,2,3", 8, new[] { 0, 1, 2 })]
        [InlineData("2 2 2", 8, new[] { 1 })]
        [InlineData("0 9 -1 abc 4", 8, new[] { 3 })]
        [InlineData("", 8, new int[0])]
        [InlineData("   ", 8, new int[0])]
        [InlineData("1 2", 0, new int[0])]
        public void ParseIndices_ReturnsUniqueValidZeroBasedIndices(string input, int max, int[] expected)
        {
            List<int> result = InputParser.ParseIndices(input, max);

            Assert.Equal(expected, result);
        }
    }
}
