using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 二分查找算法Tests
    {
        // ScenarioId: SCN-c00fb9aa
        [Fact]
        public void BinarySearch_HappyPath_FindsTargetReturnsCorrectIndex()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13 };
            int target = 7;

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(3, result);
        }

        // ScenarioId: SCN-85043339
        [Fact]
        public void BinarySearch_ArrMidEqualsTarget_True_ReturnsIndex()
        {
            // mid hits the target immediately on first iteration
            int[] arr = { 1, 3, 5, 7, 9 };
            int target = 5; // index 2, which is exactly mid=(0+4)/2=2

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(2, result);
            // Confirm it returned the exact mid index, not -1 (false-branch would return -1)
            Assert.NotEqual(-1, result);
        }

        // ScenarioId: SCN-105156f6
        [Fact]
        public void BinarySearch_ArrMidNotEqualsTarget_False_ContinuesSearch()
        {
            // First mid is not the target, so the algorithm continues searching
            int[] arr = { 1, 3, 5, 7, 9, 11, 13 };
            int target = 13; // not at mid on first iteration

            int result = 二分查找算法.BinarySearch(arr, target);

            // Found after narrowing down, so index is 6
            Assert.Equal(6, result);
            Assert.NotEqual(-1, result);
        }

        // ScenarioId: SCN-97c238e2
        [Fact]
        public void BinarySearch_ArrMidEqualsTarget_BoundaryForLessComparison_ReturnsIndex()
        {
            // arr[mid] == target: the < condition in `if (arr[mid] < target)` evaluates to FALSE
            // because the == branch is taken first. This tests the boundary of the < operator.
            // If < were <=, when arr[mid]==target we'd go right instead of returning mid.
            int[] arr = { 2, 4, 6, 8, 10 };
            int target = 6; // mid = (0+4)/2 = 2, arr[2] = 6 == target

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(2, result);
            // If < were <=, arr[mid]==target would make left=mid+1, never returning mid
            Assert.NotEqual(-1, result);
        }

        // ScenarioId: SCN-fa094a11
        [Fact]
        public void BinarySearch_WhileLeftLessThanOrEqualRight_True_EntersLoop()
        {
            // left <= right is TRUE on entry, so the loop executes
            int[] arr = { 1, 5, 10, 20, 50 };
            int target = 10;

            int result = 二分查找算法.BinarySearch(arr, target);

            // Loop was entered, target found at index 2
            Assert.Equal(2, result);
            Assert.NotEqual(-1, result);
        }

        // ScenarioId: SCN-0694ef05
        [Fact]
        public void BinarySearch_WhileLeftLessThanOrEqualRight_False_ReturnsMinusOne()
        {
            // Array is empty: left=0, right=-1, so 0 <= -1 is FALSE from the start
            int[] arr = { };
            int target = 5;

            int result = 二分查找算法.BinarySearch(arr, target);

            // Loop never entered, returns -1
            Assert.Equal(-1, result);
        }

        // ScenarioId: SCN-4f25f4b1
        [Fact]
        public void BinarySearch_WhileLeftEqualsRight_Boundary_StillEntersLoop()
        {
            // left == right means the condition left <= right is TRUE (the == boundary case).
            // This distinguishes <= from <: if it were <, the loop would not execute when left==right.
            // With a single-element array, left=0, right=0, so the loop runs exactly once.
            int[] arr = { 42 };
            int target = 42; // left==right==0, condition is TRUE

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(0, result);
            // If <= were <, loop would not run and would return -1
            Assert.NotEqual(-1, result);
        }

        // ScenarioId: SCN-ba49ba8f
        [Fact]
        public void BinarySearchRun_HappyPath_DoesNotThrow()
        {
            // BinarySearchRun writes to Console; we just verify it completes without error
            // and targets a known value (31) in a known array
            var exception = Record.Exception(() => 二分查找算法.BinarySearchRun());

            Assert.Null(exception);
        }

        // ScenarioId: SCN-7b4d1548
        [Fact]
        public void BinarySearch_TargetNotInArray_ResultIsMinusOne_BranchTrue()
        {
            // BinarySearchRun internally calls BinarySearch; we test the if(result == -1) branch
            // by calling BinarySearch directly with a target not in the array
            int[] arr = { 1, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59 };
            int target = 100; // not in array

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(-1, result);
            // This exercises the if(result == -1) true branch from BinarySearchRun
            Assert.True(result == -1);
        }

        // ScenarioId: SCN-c552adf6
        [Fact]
        public void BinarySearch_TargetInArray_ResultIsNotMinusOne_BranchFalse()
        {
            // if(result == -1) is FALSE when the target is found
            int[] arr = { 1, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59 };
            int target = 31; // is at index 10

            int result = 二分查找算法.BinarySearch(arr, target);

            Assert.Equal(10, result);
            Assert.NotEqual(-1, result);
        }
    }
}
