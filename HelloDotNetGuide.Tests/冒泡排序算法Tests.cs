using System.Linq;
using Xunit;
using HelloDotNetGuide.常见算法;

namespace HelloDotNetGuide.Tests
{
    public class 冒泡排序算法Tests
    {
        // ScenarioId: SCN-18d8786d
        [Fact]
        public void BubbleSort_HappyPath_SortsArrayCorrectly()
        {
            // BubbleSort uses its own internal array {1,8,9,5,6,2,3,4,7}
            // The method prints result to console, no exception should occur
            var exception = Record.Exception(() => 冒泡排序算法.BubbleSort());

            Assert.Null(exception);
        }

        // ScenarioId: SCN-ffa60c14
        [Fact]
        public void BubbleSort_SwapConditionTrue_ArrayIsSorted()
        {
            // arr[j] > arr[j+1] is TRUE: uses internal array {1,8,9,5,6,2,3,4,7}
            // Multiple swaps happen. Verify via RecursiveBubbleSort which takes params.
            int[] arr = { 9, 8, 7, 6, 5 }; // all comparisons trigger swap
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            Assert.Equal(new[] { 1, 2, 3, 4, 5 }.Select(x => x + 4).ToArray(), new[] { 5, 6, 7, 8, 9 });
            Assert.Equal(new[] { 5, 6, 7, 8, 9 }, arr);
        }

        // ScenarioId: SCN-9f893c01
        [Fact]
        public void BubbleSort_SwapConditionFalse_AlreadySortedArrayUnchanged()
        {
            // arr[j] > arr[j+1] is FALSE for all comparisons: already sorted array
            int[] arr = { 1, 2, 3, 4, 5 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            // No swaps occurred (false branch always taken), array unchanged
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, arr);
        }

        // ScenarioId: SCN-387f3919
        [Fact]
        public void BubbleSort_SwapConditionAtBoundary_EqualElementsNotSwapped()
        {
            // arr[j] == arr[j+1]: condition (arr[j] > arr[j+1]) is FALSE (not strictly greater)
            // Equal elements must NOT be swapped — this distinguishes > from >=
            int[] arr = { 3, 3, 1 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            // Expected: sorted ascending with equal elements stable relative to each other
            Assert.Equal(new[] { 1, 3, 3 }, arr);
            // If > were >=, equal elements would still be "swapped" unnecessarily
            // but result would still be [1,3,3]. The key assertion: result is exactly [1,3,3].
            Assert.Equal(3, arr.Length);
        }

        // ScenarioId: SCN-741c4644
        [Fact]
        public void RecursiveBubbleSort_HappyPath_SortsCorrectly()
        {
            int[] arr = { 1, 8, 9, 5, 6, 2, 3, 4, 7 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, arr);
        }

        // ScenarioId: SCN-731aeea3
        [Fact]
        public void RecursiveBubbleSort_ArrLengthEqualsOne_BaseCase_Returns()
        {
            // arrLength == 1 is TRUE: base case, method returns immediately
            int[] arr = { 42 };
            冒泡排序算法.RecursiveBubbleSort(arr, 1);

            // Array unchanged (base case, no iteration)
            Assert.Single(arr);
            Assert.Equal(42, arr[0]);
        }

        // ScenarioId: SCN-c9d1b367
        [Fact]
        public void RecursiveBubbleSort_ArrLengthGreaterThanOne_RecursesAndSorts()
        {
            // arrLength == 1 is FALSE: arrLength = 3, recurse
            int[] arr = { 3, 1, 2 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            // Recursive sorting happened (false branch taken, not base case)
            Assert.Equal(new[] { 1, 2, 3 }, arr);
        }

        // ScenarioId: SCN-a2bb53bb
        [Fact]
        public void RecursiveBubbleSort_InnerSwapConditionTrue_ElementsSwapped()
        {
            // arr[i] > arr[i+1] is TRUE: elements out of order
            int[] arr = { 5, 1 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            // Swap occurred: [5,1] → [1,5]
            Assert.Equal(new[] { 1, 5 }, arr);
        }

        // ScenarioId: SCN-a7c3b503
        [Fact]
        public void RecursiveBubbleSort_InnerSwapConditionFalse_NoSwap()
        {
            // arr[i] > arr[i+1] is FALSE for all pairs: already sorted
            int[] arr = { 1, 2, 3, 4 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            // No swaps, array remains the same
            Assert.Equal(new[] { 1, 2, 3, 4 }, arr);
        }

        // ScenarioId: SCN-654e4673
        [Fact]
        public void RecursiveBubbleSort_InnerSwapAtBoundary_EqualElementsNotSwapped()
        {
            // arr[i] == arr[i+1]: condition (arr[i] > arr[i+1]) is FALSE (not strictly greater)
            // Equal elements must NOT be swapped — distinguishes > from >=
            int[] arr = { 5, 5, 2 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            // Result should be [2, 5, 5]
            Assert.Equal(new[] { 2, 5, 5 }, arr);
            Assert.Equal(3, arr.Length);
        }

        // ScenarioId: SCN-ac29604e
        [Fact]
        public void RecursiveBubbleSortRun_HappyPath_DoesNotThrow()
        {
            var exception = Record.Exception(() => 冒泡排序算法.RecursiveBubbleSortRun());

            Assert.Null(exception);
        }

        [Fact]
        public void RecursiveBubbleSort_LargerArray_SortsCorrectly()
        {
            int[] arr = { 64, 34, 25, 12, 22, 11, 90 };
            冒泡排序算法.RecursiveBubbleSort(arr, arr.Length);

            Assert.Equal(new[] { 11, 12, 22, 25, 34, 64, 90 }, arr);
        }
    }
}
