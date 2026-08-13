using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 桶排序算法Tests
    {
        // ScenarioId: SCN-d519fcf0
        [Fact]
        public void bucketsort_happy_path()
        {
            int[] array = { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3, 99, 888 };
            桶排序算法.BucketSort(array);
            int[] expected = { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888 };
            Assert.Equal(expected, array);
            Assert.Equal(17, array.Length);
        }

        // ScenarioId: SCN-fb1ce41d
        [Fact]
        public void bucketsort_if_array_i_maxvalue_true()
        {
            // array[i] > maxValue is true when a later element exceeds the first
            int[] array = { 5, 1, 10, 3 };
            桶排序算法.BucketSort(array);
            // After sort, max was correctly detected as 10
            Assert.Equal(new[] { 1, 3, 5, 10 }, array);
            Assert.Equal(10, array[array.Length - 1]);
        }

        // ScenarioId: SCN-b8bc904e
        [Fact]
        public void bucketsort_if_array_i_maxvalue_false()
        {
            // All elements are smaller than or equal to the first, so maxValue never updates
            int[] array = { 10, 8, 5, 2 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 2, 5, 8, 10 }, array);
            Assert.Equal(10, array[array.Length - 1]);
        }

        // ScenarioId: SCN-6d2ae362
        [Fact]
        public void bucketsort_if_array_i_maxvalue_at_boundary()
        {
            // All elements equal to the first; array[i] > maxValue is always false (boundary: equal)
            int[] array = { 5, 5, 5 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 5, 5, 5 }, array);
            Assert.Equal(3, array.Length);
        }

        // ScenarioId: SCN-2d61c669
        [Fact]
        public void bucketsort_if_array_i_minvalue_true()
        {
            // array[i] < minValue is true when a later element is smaller than the first
            int[] array = { 8, 3, 6, 1 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 3, 6, 8 }, array);
            Assert.Equal(1, array[0]);
        }

        // ScenarioId: SCN-74772a3c
        [Fact]
        public void bucketsort_if_array_i_minvalue_false()
        {
            // First element is the minimum; minValue never updates
            int[] array = { 1, 4, 7, 10 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 4, 7, 10 }, array);
            Assert.Equal(1, array[0]);
        }

        // ScenarioId: SCN-8d8f030a
        [Fact]
        public void bucketsort_if_array_i_minvalue_at_boundary()
        {
            // All equal: array[i] < minValue is always false (boundary: equal)
            int[] array = { 7, 7, 7 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 7, 7, 7 }, array);
            Assert.Equal(3, array.Length);
        }

        // ScenarioId: SCN-6231b1bf
        [Fact]
        public void bucketsort_if_arrlength_1_true()
        {
            // arrLength <= 1 → early return; no sort logic executed
            int[] array = { 42 };
            桶排序算法.BucketSort(array);
            Assert.Single(array);
            Assert.Equal(42, array[0]);
        }

        // ScenarioId: SCN-c41daae4
        [Fact]
        public void bucketsort_if_arrlength_1_false()
        {
            // arrLength > 1 → sorting proceeds
            int[] array = { 3, 1, 2 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 2, 3 }, array);
            Assert.Equal(3, array.Length);
        }

        // ScenarioId: SCN-50cc3e2a
        [Fact]
        public void bucketsort_if_arrlength_1_at_boundary()
        {
            // arrLength == 1 exactly; the <= 1 condition is true, so early return
            int[] array = { 99 };
            桶排序算法.BucketSort(array);
            // Must early-exit (no mutation); if <= were <, a 1-element array would be sorted
            Assert.Single(array);
            Assert.Equal(99, array[0]);
        }

        // ScenarioId: SCN-3fe985d3
        [Fact]
        public void bucketsort_if_buckets_i_count_0_true()
        {
            // Some buckets will be empty → continue is taken
            // With a sparse range, several buckets will be empty
            int[] array = { 1, 100 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 100 }, array);
            Assert.Equal(2, array.Length);
        }

        // ScenarioId: SCN-9f36eb83
        [Fact]
        public void bucketsort_if_buckets_i_count_0_false()
        {
            // Dense values so most buckets are non-empty → Count != 0 branch taken
            int[] array = { 3, 1, 4, 1, 5, 9, 2, 6 };
            桶排序算法.BucketSort(array);
            int[] expected = { 1, 1, 2, 3, 4, 5, 6, 9 };
            Assert.Equal(expected, array);
            Assert.Equal(8, array.Length);
        }

        // ScenarioId: SCN-b6295b48
        [Fact]
        public void bucketsortrun_happy_path()
        {
            // BucketSortRun uses a fixed internal array; verify the same data via BucketSort
            int[] array = { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3, 99, 888 };
            桶排序算法.BucketSort(array);
            int[] expected = { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888 };
            Assert.Equal(expected, array);
            Assert.Equal(17, array.Length);
        }

        [Fact]
        public void BucketSort_empty_array_no_exception()
        {
            int[] array = new int[0];
            桶排序算法.BucketSort(array);
            Assert.Equal(0, array.Length);
            Assert.Empty(array);
        }

        [Fact]
        public void BucketSort_two_elements_swapped()
        {
            int[] array = { 9, 2 };
            桶排序算法.BucketSort(array);
            Assert.Equal(2, array[0]);
            Assert.Equal(9, array[1]);
        }
    }
}
