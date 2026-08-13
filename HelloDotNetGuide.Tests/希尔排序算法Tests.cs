using Xunit;
using HelloDotNetGuide.常见算法;

namespace HelloDotNetGuide.Tests
{
    public class 希尔排序算法Tests
    {
        [Fact]
        public void ShellSort_EmptyArray_OuterLoopNeverExecutes()
        {
            // gap = 0/2 = 0, while (gap > 0) is FALSE immediately
            int[] array = new int[0];

            希尔排序算法.ShellSort(array);

            Assert.Empty(array);
        }

        [Fact]
        public void ShellSort_SingleElement_OuterLoopNeverEntered()
        {
            // gap = 1/2 = 0 (integer division), while (0 > 0) is FALSE
            int[] array = { 42 };

            希尔排序算法.ShellSort(array);

            Assert.Single(array);
            Assert.Equal(42, array[0]);
        }

        [Fact]
        public void ShellSort_MultiElementArray_OuterLoopExecutesUntilGapReachesZero()
        {
            // gap starts at 5/2=2, runs: gap=2 then gap=1 then gap=0 exits
            int[] array = { 5, 4, 3, 2, 1 };
            int[] expected = { 1, 2, 3, 4, 5 };

            希尔排序算法.ShellSort(array);

            Assert.Equal(expected, array);
        }

        [Fact]
        public void ShellSort_TwoElementArray_GapBoundaryOuterLoopExecutesOnce()
        {
            // gap = 2/2 = 1; loop runs once then gap becomes 0 and exits
            int[] array = { 9, 1 };
            int[] expected = { 1, 9 };

            希尔排序算法.ShellSort(array);

            Assert.Equal(expected, array);
        }

        [Fact]
        public void ShellSort_InnerLoopConditionTrue_ElementNeedsShifting()
        {
            // array[j - gap] > temp is TRUE: small value at end triggers shifts
            int[] array = { 10, 20, 30, 1 };
            int[] expected = { 1, 10, 20, 30 };

            希尔排序算法.ShellSort(array);

            Assert.Equal(expected, array);
        }

        [Fact]
        public void ShellSort_InnerLoopConditionFalse_AlreadySortedNoShifting()
        {
            // array[j - gap] > temp is FALSE for all: already sorted, inner loop never shifts
            int[] array = { 1, 2, 3, 4, 5 };
            int[] expected = { 1, 2, 3, 4, 5 };

            希尔排序算法.ShellSort(array);

            Assert.Equal(expected, array);
        }

        [Fact]
        public void ShellSort_InnerLoopShortCircuit_JLessThanGap_NoIndexOutOfRange()
        {
            // j becomes 0 which is < gap=1, so the left operand (j >= gap) is FALSE
            // This prevents accessing array[-1] — tests short-circuit correctness
            int[] array = { 100, 1 };
            int[] expected = { 1, 100 };

            var exception = Record.Exception(() => 希尔排序算法.ShellSort(array));

            Assert.Null(exception);
            Assert.Equal(expected, array);
        }

        [Fact]
        public void ShellSort_InnerLoopShortCircuit_ElementNotGreaterThanTemp_EqualElementsNotShifted()
        {
            // array[j - gap] == temp → condition (array[j-gap] > temp) is FALSE (not strictly greater)
            // Equal elements are not unnecessarily shifted
            int[] array = { 3, 3, 1 };
            int[] expected = { 1, 3, 3 };

            希尔排序算法.ShellSort(array);

            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-838ec6bf
        [Fact]
        public void ShellSort_LargeUnsortedArrayWithDuplicates_SortsCorrectly()
        {
            int[] array = { 19, 20, 22, 32, 34, 50, 99, 49, 1, 11, 11, 55, 35, 93, 96, 71, 70, 38, 78, 48 };
            int[] expected = { 1, 11, 11, 19, 20, 22, 32, 34, 35, 38, 48, 49, 50, 55, 70, 71, 78, 93, 96, 99 };

            希尔排序算法.ShellSort(array);

            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-1a50dd9f
        [Fact]
        public void ShellSortRun_HappyPath_DoesNotThrow()
        {
            var exception = Record.Exception(() => 希尔排序算法.ShellSortRun());

            Assert.Null(exception);
        }

        [Fact]
        public void ShellSort_ReverseSortedArray_SortsAscending()
        {
            int[] array = { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 };
            int[] expected = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            希尔排序算法.ShellSort(array);

            Assert.Equal(expected, array);
        }

        [Fact]
        public void ShellSort_ArrayWithDuplicates_SortsCorrectly()
        {
            int[] array = { 5, 1, 5, 3, 5, 2 };
            int[] expected = { 1, 2, 3, 5, 5, 5 };

            希尔排序算法.ShellSort(array);

            Assert.Equal(expected, array);
        }
    }
}
