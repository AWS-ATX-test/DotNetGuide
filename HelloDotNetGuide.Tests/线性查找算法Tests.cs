using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 线性查找算法Tests
    {
        // ScenarioId: SCN-2fe8ddb2
        [Fact]
        public void linearsearchrun_happy_path()
        {
            // LinearSearchRun uses a fixed array with target=100 at index 6.
            // We verify the search logic independently.
            int[] arr = { 2, 3, 4, 10, 40, 50, 100, 77, 88, 99 };
            int result = 线性查找算法.LinearSearch(arr, 100);
            Assert.Equal(6, result);
            Assert.NotEqual(-1, result);
        }

        // ScenarioId: SCN-303fb763
        [Fact]
        public void linearsearchrun_defensive_guards()
        {
            // Exercises the if (result == -1) guard: target not in array → result == -1
            int[] arr = { 2, 3, 4, 10, 40, 50, 100, 77, 88, 99 };
            int result = 线性查找算法.LinearSearch(arr, 999);
            Assert.Equal(-1, result);
            // The else-branch (element found) was NOT taken
            Assert.True(result < 0);
        }

        // ScenarioId: SCN-0a4ca62d
        [Fact]
        public void linearsearch_happy_path()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = 线性查找算法.LinearSearch(arr, 30);
            Assert.Equal(2, result);
            Assert.True(result >= 0);
        }

        // ScenarioId: SCN-b88e42e7
        [Fact]
        public void linearsearch_if_arr_i_target_true()
        {
            // arr[i] == target is true → returns the index
            int[] arr = { 5, 10, 15, 20 };
            int result = 线性查找算法.LinearSearch(arr, 10);
            Assert.Equal(1, result);
            Assert.NotEqual(-1, result);
        }

        // ScenarioId: SCN-ae54714c
        [Fact]
        public void linearsearch_if_arr_i_target_false()
        {
            // arr[i] == target is never true → returns -1
            int[] arr = { 5, 10, 15, 20 };
            int result = 线性查找算法.LinearSearch(arr, 99);
            Assert.Equal(-1, result);
            Assert.True(result < 0);
        }

        // ScenarioId: SCN-c513c0d6
        [Fact]
        public void linearsearch_for_int_i_0_i_arr_length_i_zero_iterations()
        {
            // Empty array: loop body never executes → returns -1
            int[] arr = new int[0];
            int result = 线性查找算法.LinearSearch(arr, 42);
            Assert.Equal(-1, result);
            Assert.True(result < 0);
        }

        [Fact]
        public void LinearSearch_target_at_first_index_returns_0()
        {
            int[] arr = { 7, 3, 9, 1 };
            int result = 线性查找算法.LinearSearch(arr, 7);
            Assert.Equal(0, result);
            Assert.NotEqual(-1, result);
        }

        [Fact]
        public void LinearSearch_target_at_last_index_returns_correct_index()
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            int result = 线性查找算法.LinearSearch(arr, 5);
            Assert.Equal(4, result);
            Assert.NotEqual(-1, result);
        }
    }
}
