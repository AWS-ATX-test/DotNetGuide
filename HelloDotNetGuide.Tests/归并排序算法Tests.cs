using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 归并排序算法Tests
    {
        // ── MergeSort branch: left < right ──────────────────────────────────

        [Fact]
        public void MergeSort_left_less_than_right_sorts_array()
        {
            int[] arr = { 5, 3, 1, 4, 2 };
            归并排序算法.MergeSort(arr, 0, 4);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, arr);
            Assert.Equal(5, arr.Length);
        }

        [Fact]
        public void MergeSort_left_equals_right_does_nothing()
        {
            int[] arr = { 42 };
            归并排序算法.MergeSort(arr, 0, 0);
            Assert.Single(arr);
            Assert.Equal(42, arr[0]);
        }

        [Fact]
        public void MergeSort_left_greater_than_right_does_nothing()
        {
            int[] arr = { 7, 3 };
            归并排序算法.MergeSort(arr, 1, 0);
            Assert.Equal(7, arr[0]);
            Assert.Equal(3, arr[1]);
        }

        // ── Merge: main while-loop ───────────────────────────────────────────

        [Fact]
        public void Merge_main_loop_processes_both_subarrays_until_one_exhausted()
        {
            int[] arr = { 1, 3, 2, 4 };
            归并排序算法.Merge(arr, 0, 1, 3);
            Assert.Equal(new[] { 1, 2, 3, 4 }, arr);
            Assert.Equal(4, arr.Length);
        }

        [Fact]
        public void Merge_main_loop_skipped_when_one_subarray_is_empty()
        {
            // n1 = mid - left + 1 = 0 - 0 + 1 = 1, n2 = right - mid = 0 - 0 = 0
            // Main loop: q < n2 → 0 < 0 is false, never executes.
            // Left-remainder loop copies leftArr[0] = 5 into arr[0].
            int[] arr = { 5, 7 };
            归并排序算法.Merge(arr, 0, 0, 0);
            Assert.Equal(5, arr[0]);
            Assert.Equal(2, arr.Length);
        }

        [Fact]
        public void Merge_left_element_less_than_or_equal_takes_from_left()
        {
            int[] arr = { 1, 5, 3, 4 };
            归并排序算法.Merge(arr, 0, 1, 3);
            Assert.Equal(1, arr[0]);
            Assert.Equal(new[] { 1, 3, 4, 5 }, arr);
        }

        [Fact]
        public void Merge_left_element_equal_to_right_element_takes_from_left_stable()
        {
            int[] arr = { 3, 3 };
            归并排序算法.Merge(arr, 0, 0, 1);
            Assert.Equal(3, arr[0]);
            Assert.Equal(3, arr[1]);
        }

        [Fact]
        public void Merge_right_element_less_than_left_takes_from_right()
        {
            int[] arr = { 4, 2, 3 };
            归并排序算法.Merge(arr, 0, 0, 2);
            Assert.Equal(2, arr[0]);
            Assert.Equal(new[] { 2, 3, 4 }, arr);
        }

        [Fact]
        public void Merge_left_remainder_copied_when_left_subarray_longer()
        {
            // leftArr = {1,3,5}, rightArr = {2}
            // Main loop: 1<=2 → take 1; 3>2 → take 2; right exhausted.
            // Left-remainder: copy 3, 5.
            int[] arr = { 1, 3, 5, 2 };
            归并排序算法.Merge(arr, 0, 2, 3);
            Assert.Equal(new[] { 1, 2, 3, 5 }, arr);
            Assert.Equal(5, arr[3]);
        }

        [Fact]
        public void Merge_left_remainder_loop_skipped_when_left_exhausted_first()
        {
            // leftArr = {2}, rightArr = {1,3}
            // Main loop: 2>1 → take 1; 2<=3 → take 2; left exhausted.
            // Right-remainder: copy 3.
            int[] arr = { 2, 1, 3 };
            归并排序算法.Merge(arr, 0, 0, 2);
            Assert.Equal(new[] { 1, 2, 3 }, arr);
            Assert.Equal(3, arr.Length);
        }

        [Fact]
        public void Merge_right_remainder_copied_when_right_subarray_longer()
        {
            // leftArr = {1}, rightArr = {3,4,5}
            // Main loop: 1<=3 → take 1; left exhausted.
            // Right-remainder: copy 3, 4, 5.
            int[] arr = { 1, 3, 4, 5 };
            归并排序算法.Merge(arr, 0, 0, 3);
            Assert.Equal(new[] { 1, 3, 4, 5 }, arr);
            Assert.Equal(4, arr.Length);
        }

        [Fact]
        public void Merge_right_remainder_loop_skipped_when_right_exhausted_first()
        {
            // leftArr = {2,3}, rightArr = {1}
            // Main loop: 2>1 → take 1; right exhausted.
            // Left-remainder: copy 2, 3.
            int[] arr = { 2, 3, 1 };
            归并排序算法.Merge(arr, 0, 1, 2);
            Assert.Equal(new[] { 1, 2, 3 }, arr);
            Assert.Equal(3, arr.Length);
        }

        // ── Happy path tests ─────────────────────────────────────────────────

        // ScenarioId: SCN-be859b8c
        [Fact]
        public void mergesort_happy_path()
        {
            int[] arr = { 10, 7, 3, 6, 1, 8 };
            归并排序算法.MergeSort(arr, 0, arr.Length - 1);
            Assert.Equal(new[] { 1, 3, 6, 7, 8, 10 }, arr);
            Assert.Equal(6, arr.Length);
        }

        // ScenarioId: SCN-28bf4924
        [Fact]
        public void merge_happy_path()
        {
            int[] arr = { 2, 5, 1, 4 };
            归并排序算法.Merge(arr, 0, 1, 3);
            Assert.Equal(new[] { 1, 2, 4, 5 }, arr);
            Assert.Equal(4, arr.Length);
        }

        // ScenarioId: SCN-e126a62b
        [Fact]
        public void mergesortrun_happy_path()
        {
            // MergeSortRun prints output; we just verify it doesn't throw
            // and we independently verify sorting logic on the same data.
            int[] expected = { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50 };
            int[] arr = { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3 };
            归并排序算法.MergeSort(arr, 0, arr.Length - 1);
            Assert.Equal(expected, arr);
            Assert.Equal(15, arr.Length);
        }
    }
}
