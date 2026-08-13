using Xunit;
using HelloDotNetGuide.常见算法;

namespace HelloDotNetGuide.Tests
{
    public class 基数排序算法Tests
    {
        // ScenarioId: SCN-573f488c
        [Fact]
        public void RadixSort_HappyPath_SortsArrayCorrectly()
        {
            int[] array = { 170, 45, 75, 90, 802, 24, 2, 66 };
            int[] expected = { 2, 24, 45, 66, 75, 90, 170, 802 };

            基数排序算法.RadixSort(array);

            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-ba324a3d
        [Fact]
        public void RadixSort_NullArray_TrueBranch_ReturnsImmediately()
        {
            // array == null is TRUE → returns immediately
            // No exception should be thrown
            var exception = Record.Exception(() => 基数排序算法.RadixSort(null));

            Assert.Null(exception);
        }

        // ScenarioId: SCN-7533f07f
        [Fact]
        public void RadixSort_ValidArrayWithMultipleElements_FalseBranch_Sorts()
        {
            // array == null || array.Length < 2 is FALSE: valid array with many elements
            int[] array = { 5, 3, 8, 1, 9, 2 };
            int[] expected = { 1, 2, 3, 5, 8, 9 };

            基数排序算法.RadixSort(array);

            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-f5b0cc0e
        [Fact]
        public void RadixSort_AllFalse_NonNullArrayLengthAtLeastTwo_SortsNormally()
        {
            // MC/DC: array == null = FALSE; array.Length < 2 = FALSE
            int[] array = { 30, 10, 20 };
            int[] expected = { 10, 20, 30 };

            基数排序算法.RadixSort(array);

            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-4d15d7f4
        [Fact]
        public void RadixSort_NullArray_MCDCTrueViaOp1_ReturnsImmediatelyWithoutSorting()
        {
            // MC/DC: array == null = TRUE; (array.Length < 2 cannot be evaluated due to null)
            // The decision is TRUE via the first operand
            var exception = Record.Exception(() => 基数排序算法.RadixSort(null));

            Assert.Null(exception);
        }

        // ScenarioId: SCN-125ab139
        [Fact]
        public void RadixSort_SingleElementArray_MCDCTrueViaOp2_ReturnsImmediately()
        {
            // MC/DC: array == null = FALSE; array.Length < 2 = TRUE (length = 1)
            int[] array = { 42 };

            基数排序算法.RadixSort(array);

            // Single element array: not sorted/changed, just returned
            Assert.Single(array);
            Assert.Equal(42, array[0]);
        }

        // ScenarioId: SCN-192e62d6
        [Fact]
        public void RadixSort_TwoElementArray_AtBoundary_SortsBothElements()
        {
            // Boundary: array.Length == 2 → (2 < 2) is FALSE → sorting proceeds
            // If < were <=, a 2-element array would skip sorting (wrong behavior)
            int[] array = { 9, 1 };
            int[] expected = { 1, 9 };

            基数排序算法.RadixSort(array);

            Assert.Equal(expected, array);
            Assert.Equal(2, array.Length);
        }

        // ScenarioId: SCN-668d3b8f
        [Fact]
        public void RadixSort_LoopConditionTrue_MultipleDigits_IteratesMultipleTimes()
        {
            // for (int exp = 1; max/exp > 0; exp*=10) is TRUE for multi-digit numbers
            int[] array = { 100, 200, 50, 10 };
            int[] expected = { 10, 50, 100, 200 };

            基数排序算法.RadixSort(array);

            // Loop ran multiple iterations (exp = 1, 10, 100)
            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-989db13e
        [Fact]
        public void RadixSort_LoopConditionFalse_SingleDigit_OnlyOneIteration()
        {
            // The loop terminates (condition becomes FALSE) when max/exp = 0
            // For single digit numbers max=9, after exp=10: 9/10 = 0 → loop exits
            int[] array = { 9, 3, 7, 1 };
            int[] expected = { 1, 3, 7, 9 };

            基数排序算法.RadixSort(array);

            // Only one iteration occurred (exp=1 → max/exp = 9/1 = 9 > 0; then exp=10 → 9/10=0 → exits)
            Assert.Equal(expected, array);
        }

        // ScenarioId: SCN-d3b0516f
        [Fact]
        public void RadixSort_LoopBoundary_MaxDivExpEqualsZero_LoopExits()
        {
            // Boundary: max/exp > 0 at the boundary where max/exp == 0 (loop condition becomes false)
            // For max=5 (single digit), exp=1 → 5/1=5>0 (true), exp=10 → 5/10=0 > 0 is FALSE → stop
            // If > were >=, the loop would execute one more time (5/10=0 >= 0 is TRUE)
            int[] array = { 5, 1, 3 };
            int[] expected = { 1, 3, 5 };

            基数排序算法.RadixSort(array);

            Assert.Equal(expected, array);
            Assert.Equal(3, array.Length);
        }

        // ScenarioId: SCN-c2cde0a1
        [Fact]
        public void RadixSortRun_HappyPath_DoesNotThrow()
        {
            var exception = Record.Exception(() => 基数排序算法.RadixSortRun());

            Assert.Null(exception);
        }

        [Fact]
        public void RadixSort_EmptyArray_ReturnsImmediately()
        {
            // array.Length = 0 < 2 → returns immediately
            int[] array = new int[0];

            基数排序算法.RadixSort(array);

            Assert.Empty(array);
        }

        [Fact]
        public void RadixSort_LargeArray_SortsCorrectly()
        {
            int[] array = { 19, 27, 46, 48, 99, 888, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3 };
            int[] expected = { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888 };

            基数排序算法.RadixSort(array);

            Assert.Equal(expected, array);
        }
    }
}
