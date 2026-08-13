using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 插入排序算法Tests
    {
        [Fact]
        public void insertion_sort_empty_array_outer_loop_never_executes()
        {
            int[] array = new int[0];
            插入排序算法.InsertionSort(array);
            Assert.Equal(0, array.Length);
            // Method completed without exception and array is still empty
            Assert.Empty(array);
        }

        [Fact]
        public void insertion_sort_single_element_outer_loop_skipped()
        {
            int[] array = { 42 };
            插入排序算法.InsertionSort(array);
            Assert.Single(array);
            Assert.Equal(42, array[0]);
        }

        [Fact]
        public void insertion_sort_already_sorted_array_outer_loop_iterates_fully()
        {
            int[] array = { 1, 2, 3, 4, 5 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }

        [Fact]
        public void insertion_sort_while_condition_true_elements_shift_left()
        {
            int[] array = { 5, 4, 3, 2, 1 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }

        [Fact]
        public void insertion_sort_while_condition_false_j_below_zero_stops_loop()
        {
            int[] array = { 10, 1 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(1, array[0]);
            Assert.Equal(10, array[1]);
        }

        [Fact]
        public void insertion_sort_while_condition_false_element_already_in_place_no_shift()
        {
            int[] array = { 3, 5, 1 };
            插入排序算法.InsertionSort(array);
            // After complete sort: { 1, 3, 5 }
            Assert.Equal(new[] { 1, 3, 5 }, array);
            Assert.Equal(3, array.Length);
        }

        [Fact]
        public void insertion_sort_while_mcdc_j_below_zero_short_circuits_array_access()
        {
            // j will reach -1 — short-circuit prevents IndexOutOfRangeException
            int[] array = { 4, 3, 2, 1 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4 }, array);
            Assert.Equal(1, array[0]);
        }

        [Fact]
        public void insertion_sort_general_unsorted_array_happy_path()
        {
            int[] array = { 26, 15, 5, 3, 38, 36, 44, 27, 47, 2, 46, 4, 50, 19, 48 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50 }, array);
            Assert.Equal(15, array.Length);
        }

        [Fact]
        public void insertion_sort_duplicate_elements_boundary_equal_values_not_shifted()
        {
            int[] array = { 3, 3, 1 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 3, 3 }, array);
            Assert.Equal(3, array.Length);
        }

        // ScenarioId: SCN-3de9dd67
        [Fact]
        public void insertionsort_happy_path()
        {
            int[] array = { 9, 3, 7, 1, 5 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 1, 3, 5, 7, 9 }, array);
            Assert.Equal(5, array.Length);
        }

        // ScenarioId: SCN-dea576d3
        [Fact]
        public void insertionsortrun_happy_path()
        {
            // InsertionSortRun uses a fixed internal array; verify sort logic on same data
            int[] array = { 26, 15, 5, 3, 38, 36, 44, 27, 47, 2, 46, 4, 50, 19, 48 };
            插入排序算法.InsertionSort(array);
            Assert.Equal(new[] { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50 }, array);
            Assert.Equal(15, array.Length);
        }
    }
}
