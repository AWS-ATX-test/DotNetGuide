using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 希尔排序算法Tests
    {
        // ScenarioId: SCN-838ec6bf
        [Fact]
        public void ShellSort_HappyPath_SortsArrayCorrectly()
        {
            int[] array = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };
            希尔排序算法.ShellSort(array);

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

        // ScenarioId: SCN-804e8d02
        [Fact]
        public void ShellSort_WhileGapGreaterThanZero_True_LoopExecutes()
        {
            // gap > 0 is TRUE when array.Length > 1, gap = arrLength/2 >= 1
            int[] array = { 4, 2, 6, 1 };
            希尔排序算法.ShellSort(array);

            // Loop executed, array is now sorted
            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
            Assert.Equal(4, array[2]);
            Assert.Equal(6, array[3]);
        }

        // ScenarioId: SCN-50863c7a
        [Fact]
        public void ShellSort_WhileGapGreaterThanZero_False_EmptyArray_NoSort()
        {
            // With empty array: gap = 0/2 = 0, loop never runs
            int[] array = { };
            希尔排序算法.ShellSort(array);

            Assert.Empty(array);
        }

        // ScenarioId: SCN-7d2bbd4b
        [Fact]
        public void ShellSort_WhileGapEqualsZero_Boundary_LoopDoesNotRun()
        {
            // gap == 0 is the exact boundary for >. With >, gap=0 does NOT enter the loop.
            // Single-element array: arrLength=1, gap=1/2=0, 0>0 is FALSE (loop skipped).
            // If > were >=, gap=0 would make 0>=0=TRUE causing an infinite loop.
            // The fact that this test completes proves > is the correct operator.
            int[] array = { 99 };
            希尔排序算法.ShellSort(array);

            // Gap was 0, loop did not run, single element unchanged
            Assert.Single(array);
            Assert.Equal(99, array[0]);
        }

        // ScenarioId: SCN-09b7ae7d
        [Fact]
        public void ShellSort_WhileJGapAndArrJGapTemp_BothTrue_Shifts()
        {
            // j >= gap AND array[j-gap] > temp are both TRUE: element gets shifted
            int[] array = { 9, 1, 5 }; // 9 > 1 will trigger shift
            希尔排序算法.ShellSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(5, array[1]);
            Assert.Equal(9, array[2]);
        }

        // ScenarioId: SCN-5562ba39
        [Fact]
        public void ShellSort_WhileJGapAndArrJGapTemp_False_AlreadySorted_NoShift()
        {
            // Condition is FALSE: already sorted, no shifting needed
            int[] array = { 1, 2, 3, 4, 5 };
            希尔排序算法.ShellSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
            Assert.Equal(3, array[2]);
            Assert.Equal(4, array[3]);
            Assert.Equal(5, array[4]);
        }

        // ScenarioId: SCN-72b8bbf5
        [Fact]
        public void ShellSort_WhileJGapAndArrJGapTemp_AllTrue_MultipleShifts()
        {
            // MC/DC all-true: j >= gap=TRUE AND array[j-gap] > temp=TRUE
            // Both conditions true for shifting to occur — reverse sorted array triggers many shifts
            int[] array = { 10, 8, 6, 4, 2 };
            希尔排序算法.ShellSort(array);

            Assert.Equal(2, array[0]);
            Assert.Equal(4, array[1]);
            Assert.Equal(6, array[2]);
            Assert.Equal(8, array[3]);
            Assert.Equal(10, array[4]);
        }

        // ScenarioId: SCN-9514e93b
        [Fact]
        public void ShellSort_WhileJGapAndArrJGapTemp_FalseViaOp1_JLtGap()
        {
            // MC/DC: j >= gap = FALSE (op1 deciding). Happens at the start of sub-sequence
            // when j < gap, the inner while cannot execute even once.
            // 2-element array: gap=1, i=1 (=gap), j=1, inner while: j=1>=gap=1=TRUE, check arr[0]>arr[1]
            // If arr[0] <= arr[1], inner while does NOT run (op2 is FALSE in that case).
            // For op1=FALSE to be deciding, we need j < gap before the inner while: 
            // single iteration where j starts at gap but then j-=gap makes j=0<gap=1 on next check.
            int[] array = { 3, 1, 4 }; // After first pass, 3 moves right, 1 bubbles left
            希尔排序算法.ShellSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(3, array[1]);
            Assert.Equal(4, array[2]);
        }

        // ScenarioId: SCN-1d086b1b
        [Fact]
        public void ShellSort_WhileJGapAndArrJGapTemp_FalseViaOp2_ElementNotGreater()
        {
            // MC/DC: j >= gap=TRUE, array[j-gap] > temp=FALSE (element to left is <= current temp)
            // This means j is far enough, but the element to the left is already in correct relative position
            int[] array = { 1, 3, 2, 4 }; // 3>2 triggers one shift, then 1<2 stops
            希尔排序算法.ShellSort(array);

            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
            Assert.Equal(3, array[2]);
            Assert.Equal(4, array[3]);
        }

        // ScenarioId: SCN-8c028673
        [Fact]
        public void ShellSort_WhileJGapAndArrJGapTemp_JEqualsGap_Boundary()
        {
            // j == gap is the boundary for >=. With >=, j=gap still enters the loop.
            // If >= were >, j=gap would NOT enter, leaving array[0] unshifted.
            // 2-element array [5, 3]: gap=1, j starts at 1 = gap=1, condition 1>=1 is TRUE.
            int[] array = { 5, 3 };
            希尔排序算法.ShellSort(array);

            // >= means j=1=gap enters the loop, shifts 5 to position 1, places 3 at position 0
            Assert.Equal(3, array[0]);
            Assert.Equal(5, array[1]);
        }

        // ScenarioId: SCN-69b76278
        [Fact]
        public void ShellSort_ForLoopIGapIArrLength_True_InnerLoopExecutes()
        {
            // for (int i = gap; i < arrLength; i++) is TRUE when gap < arrLength
            int[] array = { 3, 1, 4, 1, 5, 9, 2 };
            希尔排序算法.ShellSort(array);

            // Inner loop ran, elements sorted
            Assert.Equal(1, array[0]);
            Assert.Equal(1, array[1]);
            Assert.Equal(2, array[2]);
            Assert.Equal(3, array[3]);
            Assert.Equal(4, array[4]);
            Assert.Equal(5, array[5]);
            Assert.Equal(9, array[6]);
        }

        // ScenarioId: SCN-ade07f9b
        [Fact]
        public void ShellSort_ForLoopIGapIArrLength_False_GapEqualsLength_SkipsInner()
        {
            // for (int i = gap; i < arrLength; i--) false branch: i == arrLength stops the loop.
            // Single-element: gap=0, while-loop skipped entirely. For the false branch of the for,
            // we test an array that would never have i < arrLength (e.g., length <= gap at start).
            // Actually gap = arrLength/2, so for length=2: gap=1, i starts at 1, 1<2=TRUE initially.
            // After one iteration i=2, 2<2=FALSE: false branch taken. Sorted result proves it.
            int[] array = { 7 }; // gap = 0 from start, while never enters
            希尔排序算法.ShellSort(array);

            Assert.Single(array);
            Assert.Equal(7, array[0]);
        }

        // ScenarioId: SCN-155e90fb
        [Fact]
        public void ShellSort_ForLoopIEqualsArrLength_Boundary_NoIndexOutOfRange()
        {
            // i == arrLength is the exact point where i < arrLength becomes FALSE.
            // This proves < rather than <=: with <=, the loop would try i=arrLength,
            // accessing array[arrLength], causing IndexOutOfRangeException.
            // No exception thrown proves < is the correct operator.
            int[] array = { 6, 4, 2, 5, 1, 3 };
            var ex = Record.Exception(() => 希尔排序算法.ShellSort(array));

            Assert.Null(ex);
            // And verify the sort actually happened correctly
            Assert.Equal(1, array[0]);
            Assert.Equal(6, array[5]);
        }

        // ScenarioId: SCN-1a50dd9f
        
    }
}
