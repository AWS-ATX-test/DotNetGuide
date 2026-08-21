using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class MergeSortAlgorithmTests
    {
        // ScenarioId: SCN-be859b8c
        [Fact]
        public void MergeSort_HappyPath_SortsArrayCorrectly()
        {
            int[] arr = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };
            归并排序算法.MergeSort(arr, 0, arr.Length - 1);
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, arr);
            Assert.Equal(9, arr.Length);
        }

        // ScenarioId: SCN-c62e0751
        [Fact]
        public void MergeSort_IfLeftLessThanRight_True_RecursivelySorts()
        {
            // left=0, right=3, so left < right is TRUE
            int[] arr = { 4, 2, 3, 1 };
            归并排序算法.MergeSort(arr, 0, 3);
            Assert.Equal(new[] { 1, 2, 3, 4 }, arr);
            Assert.Equal(4, arr.Length);
        }

        // ScenarioId: SCN-5177b1b3
        [Fact]
        public void MergeSort_IfLeftLessThanRight_False_ArrayUnchanged()
        {
            // left=2, right=1 => left < right is FALSE; nothing should change
            int[] arr = { 4, 2, 3, 1 };
            int[] original = (int[])arr.Clone();
            归并排序算法.MergeSort(arr, 2, 1);
            Assert.Equal(original, arr);
            Assert.Equal(4, arr.Length);
        }

        // ScenarioId: SCN-a049cd26
        [Fact]
        public void MergeSort_IfLeftLessThanRight_AtBoundary_LeftEqualsRight_ArrayUnchanged()
        {
            // left == right => left < right is FALSE, so no sorting occurs
            int[] arr = { 4, 2, 3, 1 };
            int[] original = (int[])arr.Clone();
            归并排序算法.MergeSort(arr, 2, 2); // left == right
            Assert.Equal(original[0], arr[0]);
            Assert.Equal(original[1], arr[1]);
            Assert.Equal(original[2], arr[2]);
            Assert.Equal(original[3], arr[3]);
        }

        // ScenarioId: SCN-28bf4924
        [Fact]
        public void Merge_HappyPath_MergesTwoSortedHalves()
        {
            // arr = [1, 3, 5, 2, 4, 6], left=0, mid=2, right=5
            int[] arr = { 1, 3, 5, 2, 4, 6 };
            归并排序算法.Merge(arr, 0, 2, 5);
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, arr);
            Assert.Equal(6, arr.Length);
        }

        // ScenarioId: SCN-5214b18a
        [Fact]
        public void Merge_IfLeftArrLessThanOrEqualRightArr_True_TakesLeftElement()
        {
            // leftArr[p]=1, rightArr[q]=3 => 1 <= 3 TRUE: left element picked first
            int[] arr = { 1, 5, 3, 7 };
            归并排序算法.Merge(arr, 0, 1, 3);
            // Merged sorted: 1, 3, 5, 7
            Assert.Equal(new[] { 1, 3, 5, 7 }, arr);
            Assert.Equal(1, arr[0]); // left element was placed first
        }

        // ScenarioId: SCN-a4003965
        [Fact]
        public void Merge_IfLeftArrLessThanOrEqualRightArr_False_TakesRightElement()
        {
            // leftArr[p]=5, rightArr[q]=2 => 5 <= 2 FALSE: right element picked first
            int[] arr = { 5, 9, 2, 8 };
            归并排序算法.Merge(arr, 0, 1, 3);
            // Merged sorted: 2, 5, 8, 9
            Assert.Equal(new[] { 2, 5, 8, 9 }, arr);
            Assert.Equal(2, arr[0]); // right element was placed first
        }

        // ScenarioId: SCN-4673c3ce
        [Fact]
        public void Merge_IfLeftArrLessThanOrEqualRightArr_AtBoundary_EqualElements_StableLeftFirst()
        {
            // leftArr[p] == rightArr[q] => <= is TRUE, left element is taken first (stable sort)
            int[] arr = { 3, 5, 3, 7 };
            归并排序算法.Merge(arr, 0, 1, 3);
            // Both halves: left=[3,5], right=[3,7]
            // First comparison: 3 <= 3 => TRUE, left 3 is placed first
            Assert.Equal(new[] { 3, 3, 5, 7 }, arr);
            Assert.Equal(3, arr[0]); // left element placed first (not right)
        }

        // ScenarioId: SCN-5c30bd06
        [Fact]
        public void Merge_WhilePLessThanN1AndQLessThanN2_True_MergesElements()
        {
            // Both subarrays have multiple elements so while loop executes
            int[] arr = { 1, 4, 2, 3 };
            归并排序算法.Merge(arr, 0, 1, 3);
            Assert.Equal(new[] { 1, 2, 3, 4 }, arr);
            Assert.Equal(4, arr.Length);
        }

        // ScenarioId: SCN-ff28eceb
        [Fact]
        public void Merge_WhilePLessThanN1AndQLessThanN2_False_RemainingElementsCopied()
        {
            // One subarray has 1 element, other has 1: while runs once then exits
            int[] arr = { 2, 1 };
            归并排序算法.Merge(arr, 0, 0, 1);
            Assert.Equal(new[] { 1, 2 }, arr);
            Assert.Equal(2, arr.Length);
        }

        // ScenarioId: SCN-69d6d5aa
        [Fact]
        public void Merge_WhilePLessThanN1AndQLessThanN2_MCDC_AllTrue_LoopExecutes()
        {
            // p < n1 = TRUE (p=0 < n1=2), q < n2 = TRUE (q=0 < n2=2)
            int[] arr = { 1, 3, 2, 4 };
            归并排序算法.Merge(arr, 0, 1, 3);
            Assert.Equal(new[] { 1, 2, 3, 4 }, arr);
            Assert.Equal(4, arr.Length);
        }

        // ScenarioId: SCN-ae11cf54
        [Fact]
        public void Merge_WhilePLessThanN1AndQLessThanN2_MCDC_FalseViaOp1_PExhausted()
        {
            // After all left elements consumed, p < n1 = FALSE; remaining right elements copied
            int[] arr = { 1, 2, 3, 4, 5 };
            // left=[1,2] mid=1, right=[3,4,5]
            归并排序算法.Merge(arr, 0, 1, 4);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, arr);
            Assert.Equal(5, arr.Length);
        }

        // ScenarioId: SCN-18e06fea
        [Fact]
        public void Merge_WhilePLessThanN1AndQLessThanN2_MCDC_FalseViaOp2_QExhausted()
        {
            // After all right elements consumed, q < n2 = FALSE; remaining left elements copied
            int[] arr = { 3, 4, 5, 1, 2 };
            // left=[3,4,5] mid=2, right=[1,2]
            归并排序算法.Merge(arr, 0, 2, 4);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, arr);
            Assert.Equal(5, arr.Length);
        }

        // ScenarioId: SCN-103946a5
        [Fact]
        public void Merge_WhilePLessThanN1AndQLessThanN2_AtBoundary_PEqualsN1_LoopExits()
        {
            // When p == n1 the while(p < n1 && q < n2) exits; remaining right elements must be copied
            int[] arr = { 1, 2, 3, 4 };
            // left=[1], right=[2,3,4]; after 1 iteration p becomes 1=n1, loop exits
            归并排序算法.Merge(arr, 0, 0, 3);
            Assert.Equal(new[] { 1, 2, 3, 4 }, arr);
            Assert.Equal(4, arr.Length);
        }

        // ScenarioId: SCN-6c59e6b2
        [Fact]
        public void Merge_WhilePLessThanN1_True_CopiesRemainingLeftElements()
        {
            // left=[3,4,5] right=[1,2]: right exhausted early, while(p<n1) copies remaining left
            int[] arr = { 3, 4, 5, 1, 2 };
            归并排序算法.Merge(arr, 0, 2, 4);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, arr);
            Assert.Equal(3, arr[2]); // 3 was copied from remaining left
        }

        // ScenarioId: SCN-6b8a01e7
        [Fact]
        public void Merge_WhilePLessThanN1_False_NoLeftRemainder()
        {
            // left=[1,2] right=[3,4]: left exhausted in main loop, while(p<n1) never executes
            int[] arr = { 1, 2, 3, 4 };
            归并排序算法.Merge(arr, 0, 1, 3);
            Assert.Equal(new[] { 1, 2, 3, 4 }, arr);
            Assert.Equal(4, arr.Length);
        }

        // ScenarioId: SCN-6e291e7b
        [Fact]
        public void Merge_WhilePLessThanN1_AtBoundaryP_EqualsN1_NoLeftCopied()
        {
            // left=[1,2], right=[3,4]; left is consumed in main while loop so p==n1
            int[] arr = { 1, 2, 3, 4 };
            归并排序算法.Merge(arr, 0, 1, 3);
            Assert.Equal(1, arr[0]);
            Assert.Equal(2, arr[1]);
            Assert.Equal(3, arr[2]);
            Assert.Equal(4, arr[3]);
        }

        // ScenarioId: SCN-e7edf739
        [Fact]
        public void Merge_WhileQLessThanN2_True_CopiesRemainingRightElements()
        {
            // left=[1] right=[2,3,4]: after merging left is exhausted, while(q<n2) copies remaining right
            int[] arr = { 1, 2, 3, 4 };
            归并排序算法.Merge(arr, 0, 0, 3);
            Assert.Equal(new[] { 1, 2, 3, 4 }, arr);
            Assert.Equal(2, arr[1]); // right element copied via while(q<n2)
        }

        // ScenarioId: SCN-e87fdd51
        [Fact]
        public void Merge_WhileQLessThanN2_False_NoRightRemainder()
        {
            // left=[1,2,3] right=[4]: right is exhausted in main loop, while(q<n2) never executes
            int[] arr = { 1, 2, 3, 4 };
            归并排序算法.Merge(arr, 0, 2, 3);
            Assert.Equal(new[] { 1, 2, 3, 4 }, arr);
            Assert.Equal(4, arr.Length);
        }

        // ScenarioId: SCN-e2e08bb1
        [Fact]
        public void Merge_WhileQLessThanN2_AtBoundaryQ_EqualsN2_NoRightCopied()
        {
            // right=[4] consumed in main loop so q==n2==1; while(q < n2) never executes
            int[] arr = { 1, 2, 3, 4 };
            归并排序算法.Merge(arr, 0, 2, 3);
            Assert.Equal(1, arr[0]);
            Assert.Equal(2, arr[1]);
            Assert.Equal(3, arr[2]);
            Assert.Equal(4, arr[3]);
        }

        // ScenarioId: SCN-e126a62b
        [Fact]
        public void MergeSortRun_HappyPath_DoesNotThrow()
        {
            var ex = Record.Exception(() => 归并排序算法.MergeSortRun());
            Assert.Null(ex);
            // Verify the sort logic independently on the same fixed input
            int[] testArr = { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3 };
            归并排序算法.MergeSort(testArr, 0, testArr.Length - 1);
            Assert.Equal(new[] { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50 }, testArr);
        }
    }
}
