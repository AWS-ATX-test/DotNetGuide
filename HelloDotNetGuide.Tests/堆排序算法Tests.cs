using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 堆排序算法Tests
    {
        // ScenarioId: SCN-34f28e66
        [Fact]
        public void HeapSort_HappyPath_SortsArrayCorrectly()
        {
            int[] array = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };
            堆排序算法.HeapSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
            Assert.Equal(3, array[2]);
            Assert.Equal(4, array[3]);
            Assert.Equal(5, array[4]);
            Assert.Equal(6, array[5]);
            Assert.Equal(7, array[6]);
            Assert.Equal(8, array[7]);
            Assert.Equal(9, array[8]);
        }

        // ScenarioId: SCN-52b3af3c
        [Fact]
        public void HeapSort_ForLoopArrayLength1_True_SortsAllElements()
        {
            int[] array = { 4, 2, 7, 1, 5 };
            堆排序算法.HeapSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
            Assert.Equal(4, array[2]);
            Assert.Equal(5, array[3]);
            Assert.Equal(7, array[4]);
        }

        // ScenarioId: SCN-6a0d16a2
        [Fact]
        public void HeapSort_ForLoopArrayLength1_False_EmptyArray_NoModification()
        {
            int[] array = { };
            堆排序算法.HeapSort(array);

            Assert.Empty(array);
        }

        // ScenarioId: SCN-2c75bda3
        [Fact]
        public void HeapSort_ForLoopIEqualsZero_Boundary_LastIterationExecutes()
        {
            // i == 0: with >=, loop runs at i=0; with >, it would not
            int[] array = { 42 };
            堆排序算法.HeapSort(array);

            Assert.Single(array);
            Assert.Equal(42, array[0]);
        }

        // ScenarioId: SCN-58da5384
        [Fact]
        public void HeapSort_ForLoopArrayLengthDiv2Minus1_True_BuildsMaxHeap()
        {
            int[] array = { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 };
            堆排序算法.HeapSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
            Assert.Equal(10, array[9]);
        }

        // ScenarioId: SCN-43b5191b
        [Fact]
        public void HeapSort_ForLoopArrayLengthDiv2Minus1_False_EmptyArray()
        {
            int[] array = { };
            堆排序算法.HeapSort(array);

            Assert.Empty(array);
        }

        // ScenarioId: SCN-36d6facd
        [Fact]
        public void HeapSort_ForLoopArrayLengthDiv2Minus1_IEqualsZero_Boundary()
        {
            // arrayLength==2 => i starts at 0; 0>=0 is TRUE with >=, FALSE with >
            int[] array = { 2, 1 };
            堆排序算法.HeapSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
        }

        // ScenarioId: SCN-53143ec7
        [Fact]
        public void HeapSortRun_HappyPath_WritesCorrectSortedOutput()
        {
            var sw = new System.IO.StringWriter();
            var saved = System.Console.Out;
            System.Console.SetOut(sw);
            try { 堆排序算法.HeapSortRun(); }
            finally { System.Console.SetOut(saved); }

            var output = sw.ToString();
            // Input: { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3, 99, 888, 0, -1 }
            // Sorted: -1, 0, 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888
            Assert.Contains("排序后数组", output);
            Assert.Contains("-1, 0, 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888", output);
        }

        [Fact]
        public void HeapSort_NegativeNumbers_SortsCorrectly()
        {
            int[] array = { -3, -1, -7, -2, -5 };
            堆排序算法.HeapSort(array);

            Assert.Equal(-7, array[0]);
            Assert.Equal(-5, array[1]);
            Assert.Equal(-3, array[2]);
            Assert.Equal(-2, array[3]);
            Assert.Equal(-1, array[4]);
        }
    }
}
