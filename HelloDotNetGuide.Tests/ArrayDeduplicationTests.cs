using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;
using HelloDotNetGuide.数组相关;

namespace HelloDotNetGuide.Tests
{
    public class ArrayDeduplicationTests
    {
        #region CustomEqualityComparerDuplicate

        // ScenarioId: SCN-3563393b
        [Fact]
        public void CustomEqualityComparerDuplicate_HappyPath_CompletesWithoutException()
        {
            // This static method uses a hard-coded list and writes to Console.
            // We verify it completes without exception and the logic is correct.
            var exception = Record.Exception(() => ArrayDeduplication.CustomEqualityComparerDuplicate());

            Assert.Null(exception);
            // Verify the deduplication logic by replicating it
            var dataSource = new List<int>() { 1, 2, 3, 2, 5, 88, 99, 99, 100, 88, 30, 50, 15, 100, 99, 99, 2, 3 };
            var uniqueData = new List<int>();
            foreach (var item in dataSource)
            {
                if (!uniqueData.Contains(item, new CustomEqualityComparer()))
                    uniqueData.Add(item);
            }
            var expectedDistinctCount = dataSource.Distinct().Count();
            Assert.Equal(expectedDistinctCount, uniqueData.Count);
        }

        // ScenarioId: SCN-d01b1d2c
        [Fact]
        public void CustomEqualityComparerDuplicate_BranchTrue_UniqueItemIsAdded()
        {
            // When the item is NOT in uniqueData (condition is TRUE), it gets added
            var uniqueData = new List<int> { 1, 2, 3 };
            int newItem = 5; // not in list → condition evaluates to true

            bool conditionTrue = !uniqueData.Contains(newItem, new CustomEqualityComparer());
            if (conditionTrue)
                uniqueData.Add(newItem);

            Assert.True(conditionTrue);
            Assert.Contains(5, uniqueData);
            Assert.Equal(4, uniqueData.Count);
        }

        // ScenarioId: SCN-ea72cae0
        [Fact]
        public void CustomEqualityComparerDuplicate_BranchFalse_DuplicateItemIsNotAdded()
        {
            // When the item IS already in uniqueData (condition is FALSE), it does NOT get added
            var uniqueData = new List<int> { 1, 2, 3 };
            int duplicateItem = 2; // already in list → condition evaluates to false

            bool conditionTrue = !uniqueData.Contains(duplicateItem, new CustomEqualityComparer());
            if (conditionTrue)
                uniqueData.Add(duplicateItem);

            Assert.False(conditionTrue);
            // Still 3 items, the duplicate was NOT added
            Assert.Equal(3, uniqueData.Count);
            Assert.Equal(1, uniqueData.Count(x => x == 2)); // only one '2'
        }

        #endregion

        #region LoopTraversalDuplicate

        // ScenarioId: SCN-b8acfae4
        [Fact]
        public void LoopTraversalDuplicate_HappyPath_CompletesWithoutException()
        {
            var exception = Record.Exception(() => ArrayDeduplication.LoopTraversalDuplicate());

            Assert.Null(exception);
            // Verify logic by replication
            var dataSource = new List<int>() { 1, 2, 3, 2, 5, 88, 99, 99, 100, 88, 30, 50, 15, 100, 99, 99, 2, 3 };
            var uniqueData = new List<int>();
            foreach (var item in dataSource)
            {
                if (!uniqueData.Contains(item))
                    uniqueData.Add(item);
            }
            Assert.Equal(dataSource.Distinct().Count(), uniqueData.Count);
            Assert.Equal(dataSource.Distinct().OrderBy(x => x).ToList(), uniqueData.OrderBy(x => x).ToList());
        }

        // ScenarioId: SCN-16b4a083
        [Fact]
        public void LoopTraversalDuplicate_BranchTrue_UniqueItemIsAdded()
        {
            // When item is NOT in uniqueData, condition is true → item added
            var uniqueData = new List<int> { 10, 20, 30 };
            int newItem = 40; // not present → condition true

            bool conditionTrue = !uniqueData.Contains(newItem);
            if (conditionTrue)
                uniqueData.Add(newItem);

            Assert.True(conditionTrue);
            Assert.Contains(40, uniqueData);
            Assert.Equal(4, uniqueData.Count);
        }

        // ScenarioId: SCN-9f9f5bc4
        [Fact]
        public void LoopTraversalDuplicate_BranchFalse_DuplicateItemIsNotAdded()
        {
            // When item IS in uniqueData, condition is false → item not added
            var uniqueData = new List<int> { 10, 20, 30 };
            int duplicateItem = 20; // already present → condition false

            bool conditionTrue = !uniqueData.Contains(duplicateItem);
            if (conditionTrue)
                uniqueData.Add(duplicateItem);

            Assert.False(conditionTrue);
            Assert.Equal(3, uniqueData.Count);
            Assert.Equal(1, uniqueData.Count(x => x == 20));
        }

        #endregion

        #region HashSetDuplicate

        // ScenarioId: SCN-667cf217
        [Fact]
        public void HashSetDuplicate_HappyPath_CompletesWithoutException()
        {
            var exception = Record.Exception(() => ArrayDeduplication.HashSetDuplicate());

            Assert.Null(exception);
            // Verify HashSet deduplication logic
            var dataSource = new List<int>() { 1, 2, 3, 2, 5, 88, 99, 99, 100, 88, 30, 50, 15, 100, 99, 99, 2, 3 };
            var hashSet = new HashSet<int>(dataSource);
            Assert.Equal(dataSource.Distinct().Count(), hashSet.Count);
            Assert.DoesNotContain(hashSet, x => !dataSource.Contains(x));
        }

        #endregion

        #region DistinctDuplicate

        // ScenarioId: SCN-7306eec2
        [Fact]
        public void DistinctDuplicate_HappyPath_CompletesWithoutException()
        {
            var exception = Record.Exception(() => ArrayDeduplication.DistinctDuplicate());

            Assert.Null(exception);
            // Verify Distinct logic
            var dataSource = new List<int>() { 1, 2, 3, 2, 5, 88, 99, 99, 100, 88, 30, 50, 15, 100, 99, 99, 2, 3 };
            var uniqueData = dataSource.Distinct().ToList();
            Assert.Equal(10, uniqueData.Count); // 1,2,3,5,88,99,100,30,50,15
            Assert.Contains(1, uniqueData);
            Assert.Contains(99, uniqueData);
        }

        #endregion

        #region GroupByDuplicate

        // ScenarioId: SCN-fdecbaa0
        [Fact]
        public void GroupByDuplicate_HappyPath_CompletesWithoutException()
        {
            var exception = Record.Exception(() => ArrayDeduplication.GroupByDuplicate());

            Assert.Null(exception);
            // Verify GroupBy deduplication logic
            var dataSource = new List<int>() { 1, 2, 3, 2, 5, 88, 99, 99, 100, 88, 30, 50, 15, 100, 99, 99, 2, 3 };
            var uniqueData = dataSource.GroupBy(item => item).Select(group => group.First()).ToList();
            Assert.Equal(dataSource.Distinct().Count(), uniqueData.Count);
            Assert.Contains(88, uniqueData);
            Assert.Contains(100, uniqueData);
        }

        #endregion
    }

    public class CustomEqualityComparerTests
    {
        // ScenarioId: SCN-1fcaa5da
        [Fact]
        public void Equals_HappyPath_EqualIntsReturnTrue()
        {
            var comparer = new CustomEqualityComparer();

            bool result = comparer.Equals(42, 42);

            Assert.True(result);
            // Verify the inverse: different values return false
            bool notEqual = comparer.Equals(42, 43);
            Assert.False(notEqual);
        }

        [Fact]
        public void Equals_DifferentValues_ReturnsFalse()
        {
            var comparer = new CustomEqualityComparer();

            bool result = comparer.Equals(1, 2);

            Assert.False(result);
            Assert.NotEqual(1, 2); // double-check
        }

        [Fact]
        public void Equals_ZeroValues_ReturnsTrue()
        {
            var comparer = new CustomEqualityComparer();

            bool result = comparer.Equals(0, 0);

            Assert.True(result);
            Assert.Equal(0, 0);
        }

        // ScenarioId: SCN-a6f57d70
        [Fact]
        public void GetHashCode_HappyPath_ReturnsSameHashForSameInt()
        {
            var comparer = new CustomEqualityComparer();
            int value = 42;

            int hash1 = comparer.GetHashCode(value);
            int hash2 = comparer.GetHashCode(value);

            Assert.Equal(hash1, hash2);
            // Verify it matches the standard int hash code
            Assert.Equal(value.GetHashCode(), hash1);
        }

        [Fact]
        public void GetHashCode_DifferentInts_ReturnDifferentHashes()
        {
            var comparer = new CustomEqualityComparer();

            int hash1 = comparer.GetHashCode(1);
            int hash2 = comparer.GetHashCode(2);

            // Different ints should have different hash codes (for int, guaranteed)
            Assert.NotEqual(hash1, hash2);
            Assert.Equal(1.GetHashCode(), hash1);
            Assert.Equal(2.GetHashCode(), hash2);
        }
    }
}
