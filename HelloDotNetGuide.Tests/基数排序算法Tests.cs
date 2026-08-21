using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 基数排序算法Tests
    {
        // ScenarioId: SCN-573f488c
        [Fact]
        public void RadixSort_HappyPath_SortsArrayCorrectly()
        {
            int[] array = { 170, 45, 75, 90, 802, 24, 2, 66 };
            基数排序算法.RadixSort(array);

            Assert.Equal(8, array.Length);
            Assert.Equal(2, array[0]);
            Assert.Equal(24, array[1]);
            Assert.Equal(45, array[2]);
            Assert.Equal(66, array[3]);
            Assert.Equal(75, array[4]);
            Assert.Equal(90, array[5]);
            Assert.Equal(170, array[6]);
            Assert.Equal(802, array[7]);
        }

        // ScenarioId: SCN-668d3b8f
        [Fact]
        public void RadixSort_ForLoopExpCondition_True_SortsMultiDigitNumbers()
        {
            int[] array = { 99, 11, 55, 22 };
            基数排序算法.RadixSort(array);

            Assert.Equal(11, array[0]);
            Assert.Equal(22, array[1]);
            Assert.Equal(55, array[2]);
            Assert.Equal(99, array[3]);
        }

        // ScenarioId: SCN-989db13e
        [Fact]
        public void RadixSort_ForLoopExpCondition_False_MaxZero_NothingHappens()
        {
            int[] array = { 0, 0 };
            基数排序算法.RadixSort(array);

            Assert.Equal(0, array[0]);
            Assert.Equal(0, array[1]);
        }

        // ScenarioId: SCN-d3b0516f
        [Fact]
        public void RadixSort_ForLoopExpBoundary_MaxDivExpEqualsZero_LoopStops()
        {
            int[] array = { 5, 3, 1, 4, 2 };
            基数排序算法.RadixSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
            Assert.Equal(3, array[2]);
            Assert.Equal(4, array[3]);
            Assert.Equal(5, array[4]);
        }

        // ScenarioId: SCN-ba324a3d
        [Fact]
        public void RadixSort_NullArray_True_ReturnsWithoutException()
        {
            int[]? array = null;
            var ex = Record.Exception(() => 基数排序算法.RadixSort(array!));

            Assert.Null(ex);
        }

        // ScenarioId: SCN-7533f07f
        [Fact]
        public void RadixSort_ValidArrayLengthAtLeast2_ConditionFalse_SortsNormally()
        {
            int[] array = { 50, 10, 30, 20 };
            基数排序算法.RadixSort(array);

            Assert.Equal(10, array[0]);
            Assert.Equal(20, array[1]);
            Assert.Equal(30, array[2]);
            Assert.Equal(50, array[3]);
        }

        // ScenarioId: SCN-f5b0cc0e
        [Fact]
        public void RadixSort_ArrayNullFalse_LengthLt2False_AllFalse_SortsNormally()
        {
            int[] array = { 7, 2, 5, 1, 8 };
            基数排序算法.RadixSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
            Assert.Equal(5, array[2]);
            Assert.Equal(7, array[3]);
            Assert.Equal(8, array[4]);
        }

        // ScenarioId: SCN-4d15d7f4
        [Fact]
        public void RadixSort_ArrayNull_TrueViaOp1_EarlyReturn()
        {
            int[]? array = null;
            var ex = Record.Exception(() => 基数排序算法.RadixSort(array!));

            Assert.Null(ex);
        }

        // ScenarioId: SCN-125ab139
        [Fact]
        public void RadixSort_ArrayLengthLt2_TrueViaOp2_EarlyReturn()
        {
            int[] array = { 42 };
            基数排序算法.RadixSort(array);

            Assert.Single(array);
            Assert.Equal(42, array[0]);
        }

        // ScenarioId: SCN-192e62d6
        [Fact]
        public void RadixSort_ArrayLengthExactly2_Boundary_SortsNormally()
        {
            int[] array = { 9, 1 };
            基数排序算法.RadixSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(9, array[1]);
        }

        // ScenarioId: SCN-c2cde0a1
        [Fact]
        public void RadixSortRun_HappyPath_WritesCorrectSortedOutput()
        {
            var sw = new System.IO.StringWriter();
            var saved = System.Console.Out;
            System.Console.SetOut(sw);
            try { 基数排序算法.RadixSortRun(); }
            finally { System.Console.SetOut(saved); }

            var output = sw.ToString();
            // Input: { 19, 27, 46, 48, 99, 888, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3 }
            // Sorted: 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888
            Assert.Contains("排序后数组", output);
            Assert.Contains("2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888", output);
        }
    }
}
