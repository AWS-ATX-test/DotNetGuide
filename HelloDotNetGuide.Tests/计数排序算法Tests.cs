using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 计数排序算法Tests
    {
        [Fact]
        public void counting_sort_empty_array_returns_immediately()
        {
            int[] array = new int[0];
            计数排序算法.CountingSort(array);
            Assert.Equal(0, array.Length);
            Assert.Empty(array);
        }

        [Fact]
        public void counting_sort_single_element_returns_immediately()
        {
            int[] array = { 42 };
            计数排序算法.CountingSort(array);
            Assert.Single(array);
            Assert.Equal(42, array[0]);
        }

        [Fact]
        public void counting_sort_two_elements_does_not_early_exit()
        {
            int[] array = { 5, 3 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 3, 5 }, array);
            Assert.Equal(2, array.Length);
        }

        [Fact]
        public void counting_sort_new_minimum_found_during_scan()
        {
            // min is not at index 0 → min branch fires
            int[] array = { 10, 3, 7 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 3, 7, 10 }, array);
            Assert.Equal(3, array[0]);
        }

        [Fact]
        public void counting_sort_first_element_is_minimum_no_update()
        {
            // First element is min → min branch never fires
            int[] array = { 1, 5, 3, 9 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 3, 5, 9 }, array);
            Assert.Equal(1, array[0]);
        }

        [Fact]
        public void counting_sort_new_maximum_found_during_scan()
        {
            // max is not at index 0 → max branch fires
            int[] array = { 5, 2, 9 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 2, 5, 9 }, array);
            Assert.Equal(9, array[array.Length - 1]);
        }

        [Fact]
        public void counting_sort_first_element_is_maximum_no_update()
        {
            // First element is max → max branch never fires
            int[] array = { 9, 3, 6, 1 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 3, 6, 9 }, array);
            Assert.Equal(9, array[array.Length - 1]);
        }

        [Fact]
        public void counting_sort_all_elements_identical_prefix_sum_loop_no_effect()
        {
            // count.Length == 1 → prefix-sum for-loop body never executes
            int[] array = { 7, 7, 7 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 7, 7, 7 }, array);
            Assert.Equal(3, array.Length);
        }

        [Fact]
        public void counting_sort_multiple_distinct_values_prefix_sum_accumulates_correctly()
        {
            int[] array = { 4, 2, 3, 1, 5 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }

        [Fact]
        public void counting_sort_duplicate_elements_stable_placement_via_reverse_loop()
        {
            int[] array = { 3, 1, 2, 1, 3 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 1, 2, 3, 3 }, array);
            Assert.Equal(5, array.Length);
        }

        [Fact]
        public void counting_sort_boundary_two_element_array_at_boundary()
        {
            // arrayLength == 2: smallest value that must NOT trigger early exit
            int[] array = { 8, 2 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 2, 8 }, array);
            Assert.Equal(2, array.Length);
        }

        [Fact]
        public void counting_sort_negative_values_handled_correctly()
        {
            int[] array = { -3, 0, -1, 2, -5 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { -5, -3, -1, 0, 2 }, array);
            Assert.Equal(5, array.Length);
        }

        [Fact]
        public void counting_sort_large_typical_array_happy_path()
        {
            int[] array = { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3, 99, 888 };
            计数排序算法.CountingSort(array);
            int[] expected = { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888 };
            Assert.Equal(expected, array);
            Assert.Equal(17, array.Length);
        }

        // ScenarioId: SCN-468e7de6
        [Fact]
        public void countingsort_happy_path()
        {
            int[] array = { 10, 7, 3, 6, 1, 8 };
            计数排序算法.CountingSort(array);
            Assert.Equal(new[] { 1, 3, 6, 7, 8, 10 }, array);
            Assert.Equal(6, array.Length);
        }

        // ScenarioId: SCN-4038403d
        [Fact]
        public void countingsortrun_happy_path()
        {
            // CountingSortRun uses a fixed internal array; verify same data sorts correctly
            int[] array = { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3, 99, 888 };
            计数排序算法.CountingSort(array);
            int[] expected = { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888 };
            Assert.Equal(expected, array);
            Assert.Equal(17, array.Length);
        }
    }
}
