using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class QuickSortAlgorithmTests
    {
        // ScenarioId: SCN-d66ed43c
        [Fact]
        public void Sort_HappyPath_SortsArrayCorrectly()
        {
            int[] array = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };
            快速排序算法.Sort(array, 0, array.Length - 1);
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, array);
            Assert.Equal(9, array.Length);
        }

        // ScenarioId: SCN-6064e31e
        [Fact]
        public void Sort_IfLowLessThanHigh_True_RecursivelySorts()
        {
            // low=0, high=4 => low < high is TRUE
            int[] array = { 4, 2, 5, 1, 3 };
            快速排序算法.Sort(array, 0, 4);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }

        // ScenarioId: SCN-c6840f2f
        [Fact]
        public void Sort_IfLowLessThanHigh_False_ArrayUnchanged()
        {
            // low > high => condition is FALSE, nothing happens
            int[] array = { 4, 2, 5, 1, 3 };
            int[] original = (int[])array.Clone();
            快速排序算法.Sort(array, 3, 1);
            Assert.Equal(original, array);
            Assert.Equal(5, array.Length);
        }

        // ScenarioId: SCN-603f9aad
        [Fact]
        public void Sort_IfLowLessThanHigh_AtBoundary_LowEqualsHigh_ArrayUnchanged()
        {
            // low == high => low < high is FALSE, array must remain unchanged
            int[] array = { 4, 2, 5, 1, 3 };
            int[] original = (int[])array.Clone();
            快速排序算法.Sort(array, 2, 2); // low == high
            Assert.Equal(original[0], array[0]);
            Assert.Equal(original[1], array[1]);
            Assert.Equal(original[2], array[2]);
            Assert.Equal(original[3], array[3]);
            Assert.Equal(original[4], array[4]);
        }

        // ScenarioId: SCN-04725f50
        [Fact]
        public void QuickSortRun_HappyPath_DoesNotThrow()
        {
            var ex = Record.Exception(() => 快速排序算法.QuickSortRun());
            Assert.Null(ex);
            // Verify sort logic independently on the same fixed array
            int[] array = { 2, 3, 5, 38, 19, 15, 26, 27, 36, 44, 47, 46, 50, 48, 4 };
            快速排序算法.Sort(array, 0, array.Length - 1);
            Assert.Equal(new[] { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50 }, array);
        }

        [Fact]
        public void Sort_SingleElement_ArrayUnchanged()
        {
            int[] array = { 42 };
            快速排序算法.Sort(array, 0, 0);
            Assert.Equal(new[] { 42 }, array);
            Assert.Equal(1, array.Length);
        }

        [Fact]
        public void Sort_AlreadySorted_RemainsCorrect()
        {
            int[] array = { 1, 2, 3, 4, 5 };
            快速排序算法.Sort(array, 0, array.Length - 1);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }

        [Fact]
        public void Sort_ReverseSorted_SortsCorrectly()
        {
            int[] array = { 5, 4, 3, 2, 1 };
            快速排序算法.Sort(array, 0, array.Length - 1);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }
    }
}
