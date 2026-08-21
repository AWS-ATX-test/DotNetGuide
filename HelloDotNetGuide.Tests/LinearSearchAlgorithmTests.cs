using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class LinearSearchAlgorithmTests
    {
        // ScenarioId: SCN-2fe8ddb2
        [Fact]
        public void LinearSearchRun_HappyPath_DoesNotThrow()
        {
            // LinearSearchRun uses a fixed internal array with target=100 (present at index 6)
            var ex = Record.Exception(() => 线性查找算法.LinearSearchRun());
            Assert.Null(ex);
            // Verify the underlying search logic
            int[] arr = { 2, 3, 4, 10, 40, 50, 100, 77, 88, 99 };
            int result = 线性查找算法.LinearSearch(arr, 100);
            Assert.Equal(6, result);
            Assert.True(result >= 0);
        }

        // ScenarioId: SCN-303fb763
        [Fact]
        public void LinearSearchRun_DefensiveGuard_ResultEqualsNegativeOne_WhenTargetNotFound()
        {
            // Guard: if (result == -1) fires when target is not in the array
            int[] arr = { 2, 3, 4, 10, 40, 50, 100, 77, 88, 99 };
            int result = 线性查找算法.LinearSearch(arr, 999);
            Assert.Equal(-1, result);
            Assert.True(result < 0); // guard fires: "元素未找到" path taken
        }

        // ScenarioId: SCN-0a4ca62d
        [Fact]
        public void LinearSearch_HappyPath_ReturnsCorrectIndex()
        {
            int[] arr = { 2, 3, 4, 10, 40, 50, 100, 77, 88, 99 };
            int result = 线性查找算法.LinearSearch(arr, 40);
            Assert.Equal(4, result);
            Assert.True(result >= 0);
        }

        // ScenarioId: SCN-b88e42e7
        [Fact]
        public void LinearSearch_IfArrIEqualsTarget_True_ReturnsIndex()
        {
            // arr[i] == target is TRUE: returns the correct index
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = 线性查找算法.LinearSearch(arr, 30);
            Assert.Equal(2, result);
            Assert.Equal(30, arr[result]); // Confirm element at returned index is indeed the target
        }

        // ScenarioId: SCN-ae54714c
        [Fact]
        public void LinearSearch_IfArrIEqualsTarget_False_ReturnsNegativeOne()
        {
            // arr[i] == target is FALSE for every element: returns -1
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = 线性查找算法.LinearSearch(arr, 99);
            Assert.Equal(-1, result);
            Assert.True(result < 0); // No element matched
        }

        [Fact]
        public void LinearSearch_TargetAtFirstIndex_ReturnsZero()
        {
            int[] arr = { 42, 1, 2, 3 };
            int result = 线性查找算法.LinearSearch(arr, 42);
            Assert.Equal(0, result);
            Assert.Equal(42, arr[result]);
        }

        [Fact]
        public void LinearSearch_TargetAtLastIndex_ReturnsLastIndex()
        {
            int[] arr = { 1, 2, 3, 99 };
            int result = 线性查找算法.LinearSearch(arr, 99);
            Assert.Equal(3, result);
            Assert.Equal(99, arr[result]);
        }

        [Fact]
        public void LinearSearch_EmptyArray_ReturnsNegativeOne()
        {
            int[] arr = new int[0];
            int result = 线性查找算法.LinearSearch(arr, 5);
            Assert.Equal(-1, result);
            Assert.True(result < 0);
        }
    }
}
