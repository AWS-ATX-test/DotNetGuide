using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class InsertionSortAlgorithmTests
    {
        // ScenarioId: SCN-3de9dd67
        [Fact]
        public void InsertionSort_HappyPath_SortsArrayCorrectly()
        {
            int[] array = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, array);
            Assert.Equal(9, array.Length);
        }

        // ScenarioId: SCN-aab54dfe
        [Fact]
        public void InsertionSort_WhileCondition_True_ShiftsElements()
        {
            // j >= 0 TRUE and array[j] > temp TRUE: element at j=0 is 5 > temp=2
            int[] array = { 5, 2 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 2, 5 }, array);
            Assert.Equal(2, array[0]); // 2 was shifted left
        }

        // ScenarioId: SCN-479d29bd
        [Fact]
        public void InsertionSort_WhileCondition_False_NoShift()
        {
            // array[j] <= temp: no shifting needed, element stays in place
            int[] array = { 1, 5 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 5 }, array);
            Assert.Equal(1, array[0]);
            Assert.Equal(5, array[1]);
        }

        // ScenarioId: SCN-d3670f48
        [Fact]
        public void InsertionSort_WhileCondition_MCDC_AllTrue_ShiftsCorrectly()
        {
            // j >= 0 TRUE and array[j] > temp TRUE
            int[] array = { 9, 7, 5, 3, 1 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 3, 5, 7, 9 }, array);
            Assert.Equal(1, array[0]);
        }

        // ScenarioId: SCN-cb6cc162
        [Fact]
        public void InsertionSort_WhileCondition_MCDC_FalseViaOp1_JBecomesNegative()
        {
            // j >= 0 becomes FALSE when inserting the smallest element at front
            int[] array = { 5, 4, 3, 2, 1 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(1, array[0]); // inserted at index 0 when j reached -1
        }

        // ScenarioId: SCN-610b5bcc
        [Fact]
        public void InsertionSort_WhileCondition_MCDC_FalseViaOp2_ElementNotGreater()
        {
            // j >= 0 TRUE but array[j] <= temp, so condition FALSE immediately
            int[] array = { 1, 2, 5, 3 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 2, 3, 5 }, array);
            Assert.Equal(1, array[0]);
        }

        // ScenarioId: SCN-36b102ee
        [Fact]
        public void InsertionSort_WhileCondition_AtBoundary_JEqualsZero_StillShiftsIfGreater()
        {
            // j exactly equals 0 and array[0] > temp: j >= 0 is TRUE at boundary
            // If >= were >, j==0 would stop the loop early and leave element unsorted
            int[] array = { 3, 1 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 3 }, array);
            Assert.Equal(1, array[0]); // fails if j >= 0 is replaced with j > 0
        }

        // ScenarioId: SCN-dea576d3
        [Fact]
        public void InsertionSortRun_HappyPath_DoesNotThrow()
        {
            var ex = Record.Exception(() => 插入排序算法.InsertionSortRun());
            Assert.Null(ex);
            // Verify the sorting logic independently
            int[] array = { 26, 15, 5, 3, 38, 36, 44, 27, 47, 2, 46, 4, 50, 19, 48 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50 }, array);
        }

        [Fact]
        public void InsertionSort_SingleElement_ArrayUnchanged()
        {
            int[] array = { 42 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 42 }, array);
            Assert.Equal(1, array.Length);
        }

        [Fact]
        public void InsertionSort_AllEqual_ArrayUnchanged()
        {
            int[] array = { 5, 5, 5, 5 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 5, 5, 5, 5 }, array);
            Assert.Equal(4, array.Length);
        }
    }
}
