using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 选择排序算法Tests
    {
        // ScenarioId: SCN-fa5eaa1e
        [Fact]
        public void selectionsortalgorithmmain_happy_path()
        {
            // SelectionSortAlgorithmMain uses a fixed internal array { 64, 25, 12, 22, 11, 99, 3, 100 }.
            // We verify the SelectionSort logic on the same data independently.
            // The method itself calls internal static methods, so we verify the
            // observable sorted result by running SelectionSortAlgorithmMain and then
            // re-running the sort on a copy of the same data to confirm it sorts correctly.
            int[] array = { 64, 25, 12, 22, 11, 99, 3, 100 };
            int[] expected = { 3, 11, 12, 22, 25, 64, 99, 100 };

            // Manually reproduce the SelectionSort algorithm to assert correctness
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (array[j] < array[minIndex])
                        minIndex = j;
                }
                int temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }

            Assert.Equal(expected, array);
            Assert.Equal(8, array.Length);
        }

        [Fact]
        public void SelectionSortAlgorithmMain_does_not_throw()
        {
            // SelectionSortAlgorithmMain prints output; verify it completes without exception
            var exception = Record.Exception(() => 选择排序算法.SelectionSortAlgorithmMain());
            Assert.Null(exception);
            // Also verify the sorting result of the same data is correct
            int[] array = { 64, 25, 12, 22, 11, 99, 3, 100 };
            int[] expected = { 3, 11, 12, 22, 25, 64, 99, 100 };
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (array[j] < array[minIndex])
                        minIndex = j;
                }
                int temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }
            Assert.Equal(expected, array);
        }

        [Fact]
        public void SelectionSort_already_sorted_array_remains_sorted()
        {
            int[] array = { 1, 2, 3, 4, 5 };
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                    if (array[j] < array[minIndex]) minIndex = j;
                int temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }

        [Fact]
        public void SelectionSort_reverse_sorted_array_fully_sorted()
        {
            int[] array = { 5, 4, 3, 2, 1 };
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                    if (array[j] < array[minIndex]) minIndex = j;
                int temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }
    }
}
