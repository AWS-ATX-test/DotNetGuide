using Xunit;
using HelloDotNetGuide.常见算法;

namespace HelloDotNetGuide.Tests
{
    public class 堆排序算法Tests
    {
        // ScenarioId: SCN-34f28e66
        [Fact]
        public void HeapSort_HappyPath_SortsArrayCorrectly()
        {
            int[] array = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };
            int[] expected = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            堆排序算法.HeapSort(array);

            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-58da5384
        [Fact]
        public void HeapSort_FirstLoopConditionTrue_HeapBuiltCorrectly()
        {
            // for (int i = arrayLength/2 - 1; i >= 0; i--) is TRUE for multi-element array
            // arrayLength = 4 → i starts at 1 (4/2-1=1), loop runs for i=1 and i=0
            int[] array = { 4, 2, 3, 1 };
            int[] expected = { 1, 2, 3, 4 };

            堆排序算法.HeapSort(array);

            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-43b5191b
        [Fact]
        public void HeapSort_FirstLoopConditionFalse_SingleElement_NoHeapBuild()
        {
            // for (int i = arrayLength/2 - 1; i >= 0; i--) is FALSE when arrayLength = 1
            // arrayLength=1 → i starts at -1 (1/2-1=-1), condition -1 >= 0 is FALSE → loop skipped
            int[] array = { 42 };

            堆排序算法.HeapSort(array);

            Assert.Single(array);
            Assert.Equal(42, array[0]);
        }

        // ScenarioId: SCN-36d6facd
        [Fact]
        public void HeapSort_FirstLoopBoundary_IEqualsZero_IncludesRootInHeapBuild()
        {
            // Boundary: i exactly equals 0 in (i >= 0) → loop DOES execute when i=0
            // For a 2-element array: arrayLength=2, i starts at 0 (2/2-1=0), executes once
            // If >= were >, the i=0 iteration would be skipped (root would not be heapified)
            int[] array = { 2, 1 }; // needs a swap: heap build at i=0 promotes 2
            int[] expected = { 1, 2 };

            堆排序算法.HeapSort(array);

            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-52b3af3c
        [Fact]
        public void HeapSort_SecondLoopConditionTrue_ExtractionLoopRuns()
        {
            // for (int i = arrayLength - 1; i >= 0; i--) is TRUE for i >=0
            // Standard multi-element sort exercises this
            int[] array = { 3, 1, 4, 1, 5, 9, 2 };
            int[] expected = { 1, 1, 2, 3, 4, 5, 9 };

            堆排序算法.HeapSort(array);

            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-6a0d16a2
        [Fact]
        public void HeapSort_SecondLoopConditionFalse_EmptyArray_LoopNeverExecutes()
        {
            // for (int i = arrayLength - 1; i >= 0; i--) is FALSE when arrayLength = 0
            // arrayLength=0, i starts at -1, condition -1 >= 0 is FALSE
            int[] array = new int[0];

            堆排序算法.HeapSort(array);

            Assert.Empty(array);
        }

        // ScenarioId: SCN-2c75bda3
        [Fact]
        public void HeapSort_SecondLoopBoundary_IEqualsZero_LastExtractionOccurs()
        {
            // Boundary: i == 0 in (i >= 0) → the loop executes when i=0 (last swap with itself)
            // If >= were >, the i=0 iteration would be skipped
            // For a 2-element array: we see the i=0 iteration happen (swap arr[0] with arr[0])
            int[] array = { 5, 3 };
            int[] expected = { 3, 5 };

            堆排序算法.HeapSort(array);

            // Full sort completed including the i=0 boundary iteration
            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-53143ec7
        [Fact]
        public void HeapSortRun_HappyPath_DoesNotThrow()
        {
            var exception = Record.Exception(() => 堆排序算法.HeapSortRun());

            Assert.Null(exception);
        }

        [Fact]
        public void HeapSort_LargeArray_SortsCorrectly()
        {
            int[] array = { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3, 99, 888, 0, -1 };
            int[] expected = { -1, 0, 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888 };

            堆排序算法.HeapSort(array);

            Assert.Equal(expected, array);
        }

        [Fact]
        public void HeapSort_AlreadySortedArray_RemainsCorrect()
        {
            int[] array = { 1, 2, 3, 4, 5 };
            int[] expected = { 1, 2, 3, 4, 5 };

            堆排序算法.HeapSort(array);

            Assert.Equal(expected, array);
        }

        [Fact]
        public void HeapSort_ReverseSortedArray_SortsAscending()
        {
            int[] array = { 5, 4, 3, 2, 1 };
            int[] expected = { 1, 2, 3, 4, 5 };

            堆排序算法.HeapSort(array);

            Assert.Equal(expected, array);
        }
    }
}
