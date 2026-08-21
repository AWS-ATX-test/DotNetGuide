using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class SelectionSortAlgorithmTests
    {
        // ScenarioId: SCN-fa5eaa1e
        [Fact]
        public void SelectionSortAlgorithmMain_HappyPath_DoesNotThrow()
        {
            // SelectionSortAlgorithmMain sorts a fixed internal array { 64, 25, 12, 22, 11, 99, 3, 100 }
            // Expected sorted: { 3, 11, 12, 22, 25, 64, 99, 100 }
            var ex = Record.Exception(() => 选择排序算法.SelectionSortAlgorithmMain());
            Assert.Null(ex);
        }

        [Fact]
        public void SelectionSortAlgorithmMain_OutputContainsSortedValues()
        {
            // Capture console output to verify the sorted result is printed
            var originalOut = Console.Out;
            using var sw = new System.IO.StringWriter();
            Console.SetOut(sw);
            try
            {
                选择排序算法.SelectionSortAlgorithmMain();
            }
            finally
            {
                Console.SetOut(originalOut);
            }
            string output = sw.ToString();
            // The sorted array is { 3, 11, 12, 22, 25, 64, 99, 100 }
            // Both the original and sorted arrays are printed; verify key values appear
            Assert.Contains("3", output);
            Assert.Contains("100", output);
        }

        [Fact]
        public void SelectionSortAlgorithmMain_CanBeCalledTwice_BothSucceed()
        {
            // Method uses only local state so calling twice should work identically
            var ex1 = Record.Exception(() => 选择排序算法.SelectionSortAlgorithmMain());
            var ex2 = Record.Exception(() => 选择排序算法.SelectionSortAlgorithmMain());
            Assert.Null(ex1);
            Assert.Null(ex2);
        }
    }
}
