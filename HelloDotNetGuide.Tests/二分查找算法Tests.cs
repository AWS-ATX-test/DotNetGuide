using Xunit;
using HelloDotNetGuide.常见算法;

namespace HelloDotNetGuide.Tests
{
    public class 二分查找算法Tests
    {
        // ScenarioId: SCN-c00fb9aa
        [Fact]
        public void BinarySearch_HappyPath_FindsElementInSortedArray()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13 };
            int target = 7;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(3, result);
            Assert.NotEqual(-1, result);
        }

        [Fact]
        public void BinarySearch_TargetFoundAtMid_ReturnsCorrectIndex()
        {
            // arr = [1, 3, 5, 7, 9], target = 5 at index 2 (mid = 0+(4-0)/2 = 2)
            int[] arr = { 1, 3, 5, 7, 9 };
            int target = 5;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(2, result);
        }

        [Fact]
        public void BinarySearch_TargetNotPresent_ReturnsNegativeOne()
        {
            // false branch of arr[mid] == target throughout
            int[] arr = { 1, 3, 5, 7, 9 };
            int target = 4;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(-1, result);
            Assert.True(result < 0, "Should return a negative value when not found");
        }

        [Fact]
        public void BinarySearch_TargetInRightHalf_NarrowsLeftPointer()
        {
            // arr[mid] < target is TRUE: target 9 > mid element 5
            int[] arr = { 1, 3, 5, 7, 9 };
            int target = 9;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(4, result);
            Assert.NotEqual(-1, result);
        }

        [Fact]
        public void BinarySearch_TargetInLeftHalf_NarrowsRightPointer()
        {
            // arr[mid] < target is FALSE: target 1 < mid element 5 → right pointer narrows
            int[] arr = { 1, 3, 5, 7, 9 };
            int target = 1;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(0, result);
            Assert.NotEqual(-1, result);
        }

        [Fact]
        public void BinarySearch_SingleElementArray_LoopExecutesOnce_ReturnsIndex()
        {
            // while (left <= right) is TRUE: left=0, right=0
            int[] arr = { 42 };
            int target = 42;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(0, result);
            Assert.NotEqual(-1, result);
        }

        [Fact]
        public void BinarySearch_EmptyArray_LoopNeverExecutes_ReturnsNegativeOne()
        {
            // while (left <= right) is FALSE immediately: left=0, right=-1
            int[] arr = new int[0];
            int target = 5;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(-1, result);
            Assert.True(result < 0, "Empty array must return -1");
        }

        [Fact]
        public void BinarySearch_TargetAtLastElement_LoopNarrowsToLastIndex()
        {
            // Boundary: left == right == 4 on final iteration
            int[] arr = { 2, 4, 6, 8, 10 };
            int target = 10;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(4, result);
            Assert.NotEqual(-1, result);
        }

        [Fact]
        public void BinarySearch_TargetAtFirstElement_RightPointerNarrowsOnly()
        {
            // arr[mid] < target is never the final path: right pointer always narrows
            int[] arr = { 1, 3, 5, 7, 9 };
            int target = 1;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(0, result);
            Assert.True(result >= 0, "Should find element at index 0");
        }

        // ScenarioId: SCN-ba49ba8f
        [Fact]
        public void BinarySearchRun_HappyPath_DoesNotThrow()
        {
            // BinarySearchRun uses arr containing 31 at index 10
            // It should find result == 10 and print to console (no exception)
            var exception = Record.Exception(() => 二分查找算法.BinarySearchRun());

            Assert.Null(exception);
        }

        // ScenarioId: SCN-7eb306e1
        [Fact]
        public void BinarySearch_WhenResultIsNegativeOne_GuardConditionFires()
        {
            // Trigger the if (result == -1) guard in BinarySearchRun by testing BinarySearch directly
            // with a target not in the array
            int[] arr = { 1, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59 };
            int missingTarget = 100; // not in array

            int result = 二分查找算法.BinarySearch(arr, missingTarget);

            // Guard condition fires: result == -1
            Assert.Equal(-1, result);
            // Prove the "found" path did not happen: result is not a valid index
            Assert.True(result < 0 || result >= arr.Length || arr[result] != missingTarget,
                "Should not return a valid index for missing target");
        }

        [Fact]
        public void BinarySearch_TargetFoundAtIndex10_ReturnsCorrect()
        {
            // Verify 31 is found at index 10 in BinarySearchRun's array
            int[] arr = { 1, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59 };
            int target = 31;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(10, result);
            Assert.Equal(31, arr[result]);
        }
    }
}
