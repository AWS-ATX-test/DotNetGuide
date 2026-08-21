using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 冒泡排序算法Tests
    {
        private string CaptureConsoleOutput(System.Action action)
        {
            var sw = new System.IO.StringWriter();
            var originalOut = System.Console.Out;
            System.Console.SetOut(sw);
            try
            {
                action();
            }
            finally
            {
                System.Console.SetOut(originalOut);
            }
            return sw.ToString().TrimEnd('\r', '\n');
        }

        // ScenarioId: SCN-18d8786d
        

        // ScenarioId: SCN-ffa60c14
        [Fact]
        public void RecursiveBubbleSort_ArrJGreaterArrJ1_True_SwapsElements()
        {
            // arr[j] > arr[j+1] is TRUE when adjacent elements are out of order
            int[] arr = { 5, 3, 1, 4, 2 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            // After sorting, each element should be in ascending order
            Assert.Equal(1, arr[0]);
            Assert.Equal(2, arr[1]);
            Assert.Equal(3, arr[2]);
            Assert.Equal(4, arr[3]);
            Assert.Equal(5, arr[4]);
        }

        // ScenarioId: SCN-9f893c01
        [Fact]
        public void RecursiveBubbleSort_ArrJNotGreaterArrJ1_False_NoSwap()
        {
            // arr[j] > arr[j+1] is FALSE when array is already sorted
            int[] arr = { 1, 2, 3, 4, 5 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            // Already sorted, no swaps needed, array unchanged
            Assert.Equal(1, arr[0]);
            Assert.Equal(2, arr[1]);
            Assert.Equal(3, arr[2]);
            Assert.Equal(4, arr[3]);
            Assert.Equal(5, arr[4]);
        }

        // ScenarioId: SCN-387f3919
        [Fact]
        public void RecursiveBubbleSort_ArrJEqualsArrJ1_Boundary_EqualElementsNotSwapped()
        {
            // arr[j] == arr[j+1] is the exact boundary for >.
            // With >, equal elements are NOT swapped (condition is FALSE).
            int[] arr = { 3, 3, 3, 1, 2 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            Assert.Equal(1, arr[0]);
            Assert.Equal(2, arr[1]);
            Assert.Equal(3, arr[2]);
            Assert.Equal(3, arr[3]);
            Assert.Equal(3, arr[4]);
        }

        // ScenarioId: SCN-741c4644
        [Fact]
        public void RecursiveBubbleSort_HappyPath_SortsReverseArrayCorrectly()
        {
            int[] arr = { 9, 7, 5, 3, 1 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            Assert.Equal(1, arr[0]);
            Assert.Equal(3, arr[1]);
            Assert.Equal(5, arr[2]);
            Assert.Equal(7, arr[3]);
            Assert.Equal(9, arr[4]);
        }

        // ScenarioId: SCN-a2bb53bb
        [Fact]
        public void RecursiveBubbleSort_ArrIGreaterArrI1_True_SwapsAndContinues()
        {
            // arr[i] > arr[i+1] is TRUE: elements are swapped in the recursive version
            int[] arr = { 10, 1, 2, 3 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            Assert.Equal(1, arr[0]);
            Assert.Equal(2, arr[1]);
            Assert.Equal(3, arr[2]);
            Assert.Equal(10, arr[3]);
        }

        // ScenarioId: SCN-a7c3b503
        [Fact]
        public void RecursiveBubbleSort_ArrINotGreaterArrI1_False_NoSwapNeeded()
        {
            // arr[i] > arr[i+1] is FALSE: elements are already in order
            int[] arr = { 1, 2, 3, 4 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            Assert.Equal(1, arr[0]);
            Assert.Equal(2, arr[1]);
            Assert.Equal(3, arr[2]);
            Assert.Equal(4, arr[3]);
        }

        // ScenarioId: SCN-654e4673
        [Fact]
        public void RecursiveBubbleSort_ArrIEqualsArrI1_Boundary_StableForEqualElements()
        {
            // arr[i] == arr[i+1]: with > operator, no swap occurs for equal elements.
            int[] arr = { 5, 5, 5, 2 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            Assert.Equal(2, arr[0]);
            Assert.Equal(5, arr[1]);
            Assert.Equal(5, arr[2]);
            Assert.Equal(5, arr[3]);
        }

        // ScenarioId: SCN-731aeea3
        [Fact]
        public void RecursiveBubbleSort_ArrLength1_True_ReturnsImmediately()
        {
            // arrLength == 1 is TRUE: base case, return immediately without any sorting
            int[] arr = { 42 };
            冒泡排序算法.RecursiveBubbleSort(arr, 1);

            // Single element remains unchanged, confirming early return
            Assert.Single(arr);
            Assert.Equal(42, arr[0]);
        }

        // ScenarioId: SCN-c9d1b367
        [Fact]
        public void RecursiveBubbleSort_ArrLengthNot1_False_RecursesAndSorts()
        {
            // arrLength != 1 (false branch) means the loop runs and recursion happens
            int[] arr = { 3, 1, 2 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            // Sorted after recursion
            Assert.Equal(1, arr[0]);
            Assert.Equal(2, arr[1]);
            Assert.Equal(3, arr[2]);
        }

        // ScenarioId: SCN-ac29604e
        
    }
}
