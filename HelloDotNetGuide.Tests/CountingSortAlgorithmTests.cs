using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class CountingSortAlgorithmTests
    {
        // ScenarioId: SCN-468e7de6
        [Fact]
        public void CountingSort_HappyPath_SortsArrayCorrectly()
        {
            int[] array = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, array);
            Assert.Equal(9, array.Length);
        }

        // ScenarioId: SCN-3a2e2c18
        [Fact]
        public void CountingSort_IfArrayLengthLessThanOrEqual1_True_EmptyArrayUnchanged()
        {
            // arrLength=0 <= 1 => TRUE, returns immediately
            int[] array = new int[0];
            计数排序算法.CountingSort(array);
            Assert.Equal(0, array.Length);
            Assert.Empty(array);
        }

        // ScenarioId: SCN-b201bacd
        [Fact]
        public void CountingSort_IfArrayLengthLessThanOrEqual1_False_SortsCorrectly()
        {
            // arrLength=4 > 1 => FALSE, sorting proceeds
            int[] array = { 4, 2, 3, 1 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4 }, array);
            Assert.Equal(4, array.Length);
        }

        // ScenarioId: SCN-7e3fd7eb
        [Fact]
        public void CountingSort_IfArrayLengthLessThanOrEqual1_AtBoundary_SingleElement_ReturnsImmediately()
        {
            // arrayLength exactly == 1 => <= TRUE at boundary
            int[] array = { 42 };
            计数排序算法.CountingSort(array);
            Assert.Equal(1, array.Length);
            Assert.Equal(42, array[0]); // unchanged because early return
        }

        // ScenarioId: SCN-5e5bf352
        [Fact]
        public void CountingSort_IfArrayILessThanMin_True_MinUpdated()
        {
            // array[i] < min: min gets updated during traversal
            int[] array = { 5, 3, 1, 4, 2 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(1, array[0]);
        }

        // ScenarioId: SCN-2ce1906f
        [Fact]
        public void CountingSort_IfArrayILessThanMin_False_MinNotUpdated()
        {
            // All subsequent elements >= first element; min stays at first element
            int[] array = { 1, 2, 3, 4, 5 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(1, array[0]);
        }

        // ScenarioId: SCN-4f08ad85
        [Fact]
        public void CountingSort_IfArrayILessThanMin_AtBoundary_EqualToMin_NotUpdated()
        {
            // array[i] exactly == min => < is FALSE, min not updated (duplicate of current min)
            int[] array = { 3, 3, 5, 1, 2 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 2, 3, 3, 5 }, array);
            Assert.Equal(1, array[0]);
            Assert.Equal(3, array[2]);
        }

        // ScenarioId: SCN-468689eb
        [Fact]
        public void CountingSort_IfArrayIGreaterThanMax_True_MaxUpdated()
        {
            // array[i] > max: max gets updated during traversal
            int[] array = { 5, 3, 9, 1, 2 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 2, 3, 5, 9 }, array);
            Assert.Equal(9, array[4]);
        }

        // ScenarioId: SCN-10259d65
        [Fact]
        public void CountingSort_IfArrayIGreaterThanMax_False_MaxNotUpdated()
        {
            // All subsequent elements <= first element; max stays at first element
            int[] array = { 9, 8, 7, 6, 5 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 5, 6, 7, 8, 9 }, array);
            Assert.Equal(9, array[4]);
        }

        // ScenarioId: SCN-4c42cb0d
        [Fact]
        public void CountingSort_IfArrayIGreaterThanMax_AtBoundary_EqualToMax_NotUpdated()
        {
            // array[i] exactly == max => > is FALSE, max not updated (duplicate of current max)
            int[] array = { 5, 3, 5, 1, 2 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 2, 3, 5, 5 }, array);
            Assert.Equal(5, array[3]);
            Assert.Equal(5, array[4]);
        }

        // ScenarioId: SCN-4038403d
        [Fact]
        public void CountingSortRun_HappyPath_DoesNotThrow()
        {
            var ex = Record.Exception(() => 计数排序算法.CountingSortRun());
            Assert.Null(ex);
            // Verify sorting logic with the same fixed data
            int[] array = { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3, 99, 888 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888 }, array);
        }

        [Fact]
        public void CountingSort_WithDuplicates_SortsCorrectly()
        {
            int[] array = { 3, 1, 2, 3, 1 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 1, 2, 3, 3 }, array);
            Assert.Equal(5, array.Length);
        }
    }
}
