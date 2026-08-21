using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class BucketSortAlgorithmTests
    {
        // ScenarioId: SCN-d519fcf0
        [Fact]
        public void BucketSort_HappyPath_SortsArrayCorrectly()
        {
            int[] array = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, array);
            Assert.Equal(9, array.Length);
        }

        // ScenarioId: SCN-6231b1bf
        [Fact]
        public void BucketSort_IfArrLengthLessThanOrEqual1_True_EmptyArrayUnchanged()
        {
            // Empty array: arrLength=0 <= 1 => TRUE, returns immediately
            int[] array = new int[0];
            桶排序算法.BucketSort(array);
            Assert.Empty(array);
            Assert.Equal(0, array.Length);
        }

        // ScenarioId: SCN-c41daae4
        [Fact]
        public void BucketSort_IfArrLengthLessThanOrEqual1_False_SortsCorrectly()
        {
            // arrLength=4 > 1 => FALSE, sorting proceeds
            int[] array = { 4, 2, 3, 1 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4 }, array);
            Assert.Equal(4, array.Length);
        }

        // ScenarioId: SCN-50cc3e2a
        [Fact]
        public void BucketSort_IfArrLengthLessThanOrEqual1_AtBoundary_SingleElement_ReturnsImmediately()
        {
            // arrLength exactly == 1 => <= TRUE at boundary; array returned unchanged
            int[] array = { 42 };
            桶排序算法.BucketSort(array);
            Assert.Equal(1, array.Length);
            Assert.Equal(42, array[0]);
        }

        // ScenarioId: SCN-fb1ce41d
        [Fact]
        public void BucketSort_IfArrayIGreaterThanMaxValue_True_MaxValueUpdated()
        {
            // The max value should be correctly found as the largest element
            int[] array = { 1, 5, 2, 8, 3 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 2, 3, 5, 8 }, array);
            Assert.Equal(1, array[0]);
        }

        // ScenarioId: SCN-b8bc904e
        [Fact]
        public void BucketSort_IfArrayIGreaterThanMaxValue_False_MaxValueNotUpdated()
        {
            // When all subsequent elements are <= first element, maxValue never updates from path
            int[] array = { 9, 1, 2, 3, 4 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 9 }, array);
            Assert.Equal(9, array[4]);
        }

        // ScenarioId: SCN-6d2ae362
        [Fact]
        public void BucketSort_IfArrayIGreaterThanMaxValue_AtBoundary_EqualToMax_NotUpdated()
        {
            // array[i] exactly == maxValue => > is FALSE, maxValue not updated
            int[] array = { 5, 3, 5, 1, 2 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 2, 3, 5, 5 }, array);
            Assert.Equal(5, array[3]);
            Assert.Equal(5, array[4]);
        }

        // ScenarioId: SCN-2d61c669
        [Fact]
        public void BucketSort_IfArrayILessThanMinValue_True_MinValueUpdated()
        {
            // minValue correctly found as smallest element
            int[] array = { 5, 1, 8, 3, 9 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 3, 5, 8, 9 }, array);
            Assert.Equal(1, array[0]);
        }

        // ScenarioId: SCN-74772a3c
        [Fact]
        public void BucketSort_IfArrayILessThanMinValue_False_MinValueNotUpdated()
        {
            // All subsequent elements >= first; minValue is first element and not updated
            int[] array = { 1, 2, 3, 4, 5 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(1, array[0]);
        }

        // ScenarioId: SCN-8d8f030a
        [Fact]
        public void BucketSort_IfArrayILessThanMinValue_AtBoundary_EqualToMin_NotUpdated()
        {
            // array[i] exactly == minValue => < is FALSE, minValue not updated
            int[] array = { 3, 5, 3, 1, 2 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 2, 3, 3, 5 }, array);
            Assert.Equal(1, array[0]);
            Assert.Equal(3, array[2]);
        }

        // ScenarioId: SCN-3fe985d3
        [Fact]
        public void BucketSort_IfBucketsICountEqualsZero_True_EmptyBucketSkipped()
        {
            // Sparse data creates empty buckets which are skipped via continue
            int[] array = { 1, 100, 50 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 50, 100 }, array);
            Assert.Equal(3, array.Length);
        }

        // ScenarioId: SCN-9f36eb83
        [Fact]
        public void BucketSort_IfBucketsICountEqualsZero_False_NonEmptyBucketSorted()
        {
            // Dense data fills all buckets, none are skipped
            int[] array = { 3, 1, 2, 4, 5 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array);
            Assert.Equal(5, array.Length);
        }

        // ScenarioId: SCN-b6295b48
        [Fact]
        public void BucketSortRun_HappyPath_DoesNotThrow()
        {
            var ex = Record.Exception(() => 桶排序算法.BucketSortRun());
            Assert.Null(ex);
            // Verify sorting logic with the same fixed data
            int[] array = { 19, 27, 46, 48, 50, 2, 4, 44, 47, 36, 38, 15, 26, 5, 3, 99, 888 };
            桶排序算法.BucketSort(array);
            Assert.Equal(new[] { 2, 3, 4, 5, 15, 19, 26, 27, 36, 38, 44, 46, 47, 48, 50, 99, 888 }, array);
        }
    }
}
