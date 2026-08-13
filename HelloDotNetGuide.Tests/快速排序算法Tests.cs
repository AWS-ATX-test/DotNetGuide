using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 快速排序算法Tests
    {
        // ScenarioId: SCN-d66ed43c
        [Fact]
        public void sort_happy_path()
        {
            int[] array = { 2, 3, 5, 38, 19, 15, 26, 27, 36, 44, 47, 46, 50, 48, 4 };
            快速排序算法.Sort(array, 0, array.Length - 1);
            Assert.Equal(new[] { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50 }, array);
            Assert.Equal(15, array.Length);
        }

        // ScenarioId: SCN-6064e31e
        [Fact]
        public void sort_if_low_high_true()
        {
            // low < high → sorting is performed
            int[] array = { 5, 1, 3 };
            快速排序算法.Sort(array, 0, 2);
            Assert.Equal(new[] { 1, 3, 5 }, array);
            Assert.Equal(3, array.Length);
        }

        // ScenarioId: SCN-c6840f2f
        [Fact]
        public void sort_if_low_high_false()
        {
            // low >= high → nothing happens; array unchanged
            int[] array = { 5, 1, 3 };
            快速排序算法.Sort(array, 2, 0);
            // The array is not modified because low > high
            Assert.Equal(5, array[0]);
            Assert.Equal(1, array[1]);
            Assert.Equal(3, array[2]);
        }

        // ScenarioId: SCN-603f9aad
        [Fact]
        public void sort_if_low_high_at_boundary()
        {
            // low == high: exactly at boundary; the condition low < high is false.
            // The single-element segment must remain unchanged.
            int[] array = { 9, 1, 7 };
            int beforeValue = array[1];
            快速排序算法.Sort(array, 1, 1);
            // The call to Sort with low==high is a no-op; element at index 1 stays.
            Assert.Equal(beforeValue, array[1]);
            // The surrounding elements are also untouched.
            Assert.Equal(9, array[0]);
            Assert.Equal(7, array[2]);
        }

        // ScenarioId: SCN-04725f50
        [Fact]
        public void quicksortrun_happy_path()
        {
            // QuickSortRun sorts its internal array; we verify the same data sorts correctly.
            int[] array = { 2, 3, 5, 38, 19, 15, 26, 27, 36, 44, 47, 46, 50, 48, 4 };
            快速排序算法.Sort(array, 0, array.Length - 1);
            int[] expected = { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50 };
            Assert.Equal(expected, array);
            Assert.Equal(15, array.Length);
        }

        [Fact]
        public void Sort_already_sorted_array_remains_sorted()
        {
            int[] array = { 1, 2, 3, 4, 5 };
            快速排序算法.Sort(array, 0, array.Length - 1);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }

        [Fact]
        public void Sort_single_element_array_unchanged()
        {
            int[] array = { 42 };
            快速排序算法.Sort(array, 0, 0);
            Assert.Single(array);
            Assert.Equal(42, array[0]);
        }
    }
}
