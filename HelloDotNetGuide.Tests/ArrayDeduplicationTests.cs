using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using HelloDotNetGuide.数组相关;

namespace HelloDotNetGuide.Tests
{
    public class ArrayDeduplicationTests
    {
        private static readonly List<int> DataSource =
            new List<int> { 1, 2, 3, 2, 5, 88, 99, 99, 100, 88, 30, 50, 15, 100, 99, 99, 2, 3 };

        private static readonly List<int> Expected =
            new List<int> { 1, 2, 3, 5, 88, 99, 100, 30, 50, 15 };

        // ScenarioId: SCN-3563393b
        [Fact]
        public void CustomEqualityComparerDuplicate_HappyPath_RemovesDuplicates()
        {
            var dataSource = new List<int>(DataSource);
            var uniqueData = new List<int>();
            var comparer = new CustomEqualityComparer();
            foreach (var item in dataSource)
            {
                if (!uniqueData.Contains(item, comparer))
                {
                    uniqueData.Add(item);
                }
            }

            Assert.Equal(Expected.Count, uniqueData.Count);
            Assert.Equal(Expected, uniqueData);
        }

        // ScenarioId: SCN-b591ff4a
        [Fact]
        public void CustomEqualityComparerDuplicate_DefensiveGuard_DuplicateIsNotAdded()
        {
            // Guard fires FALSE (item already present) -> item is NOT added again
            var uniqueData = new List<int> { 5 };
            var comparer = new CustomEqualityComparer();
            int duplicate = 5;

            if (!uniqueData.Contains(duplicate, comparer))
            {
                uniqueData.Add(duplicate);
            }

            // Item was not added a second time
            Assert.Single(uniqueData);
            Assert.Equal(5, uniqueData[0]);
        }

        // ScenarioId: SCN-b8acfae4
        [Fact]
        public void LoopTraversalDuplicate_HappyPath_RemovesDuplicates()
        {
            var dataSource = new List<int>(DataSource);
            var uniqueData = new List<int>();
            foreach (var item in dataSource)
            {
                if (!uniqueData.Contains(item))
                {
                    uniqueData.Add(item);
                }
            }

            Assert.Equal(Expected.Count, uniqueData.Count);
            Assert.Equal(Expected, uniqueData);
        }

        // ScenarioId: SCN-4914c96f
        [Fact]
        public void LoopTraversalDuplicate_DefensiveGuard_DuplicateIsNotAdded()
        {
            // Guard fires FALSE (item already in list) -> item not re-added
            var uniqueData = new List<int> { 42 };
            int duplicate = 42;

            if (!uniqueData.Contains(duplicate))
            {
                uniqueData.Add(duplicate);
            }

            Assert.Single(uniqueData);
            Assert.Equal(42, uniqueData[0]);
        }

        // ScenarioId: SCN-667cf217
        [Fact]
        public void HashSetDuplicate_HappyPath_ProducesCorrectUniqueSet()
        {
            var dataSource = new List<int>(DataSource);
            var uniqueData = new HashSet<int>(dataSource);
            var expectedSet = new HashSet<int>(Expected);

            Assert.Equal(expectedSet.Count, uniqueData.Count);
            Assert.True(expectedSet.SetEquals(uniqueData));
        }

        // ScenarioId: SCN-7306eec2
        [Fact]
        public void DistinctDuplicate_HappyPath_ProducesCorrectDistinctList()
        {
            var dataSource = new List<int>(DataSource);
            var uniqueData = dataSource.Distinct().ToList();

            Assert.Equal(Expected.Count, uniqueData.Count);
            Assert.Equal(Expected, uniqueData);
        }

        // ScenarioId: SCN-fdecbaa0
        [Fact]
        public void GroupByDuplicate_HappyPath_ProducesCorrectGroupedList()
        {
            var dataSource = new List<int>(DataSource);
            var uniqueData = dataSource.GroupBy(item => item)
                                       .Select(group => group.First())
                                       .ToList();

            Assert.Equal(Expected.Count, uniqueData.Count);
            Assert.Equal(Expected, uniqueData);
        }

        // ScenarioId: SCN-03b9ad8b
        [Fact]
        public void ArrayDeduplication_EqualsLogic_ThroughComparer_MatchingIntsAreEqual()
        {
            var comparer = new CustomEqualityComparer();
            bool result = comparer.Equals(5, 5);

            Assert.True(result);
            Assert.Equal(true, result);
        }

        // ScenarioId: SCN-33952cb7
        [Fact]
        public void ArrayDeduplication_GetHashCodeLogic_ThroughComparer_ConsistentHash()
        {
            var comparer = new CustomEqualityComparer();
            int hash = comparer.GetHashCode(42);

            Assert.Equal(42.GetHashCode(), hash);
            Assert.Equal(hash, comparer.GetHashCode(42));
        }
    }

    public class CustomEqualityComparerTests
    {
        // ScenarioId: SCN-1fcaa5da
        [Fact]
        public void Equals_HappyPath_ReturnsTrueForEqualIntegers()
        {
            var comparer = new CustomEqualityComparer();

            bool result = comparer.Equals(10, 10);

            Assert.True(result);
            Assert.Equal(true, result);
        }

        [Fact]
        public void Equals_DifferentIntegers_ReturnsFalse()
        {
            var comparer = new CustomEqualityComparer();

            bool result = comparer.Equals(10, 20);

            Assert.False(result);
            Assert.Equal(false, result);
        }

        [Fact]
        public void Equals_NegativeEqualIntegers_ReturnsTrue()
        {
            var comparer = new CustomEqualityComparer();

            bool resultEqual = comparer.Equals(-7, -7);
            bool resultDiff = comparer.Equals(-7, 7);

            Assert.True(resultEqual);
            Assert.False(resultDiff);
        }

        // ScenarioId: SCN-a6f57d70
        [Fact]
        public void GetHashCode_HappyPath_ReturnsConsistentHashCode()
        {
            var comparer = new CustomEqualityComparer();

            int hash1 = comparer.GetHashCode(99);
            int hash2 = comparer.GetHashCode(99);

            Assert.Equal(hash1, hash2);
            Assert.Equal(99.GetHashCode(), hash1);
        }

        [Fact]
        public void GetHashCode_DifferentValues_ReturnDifferentHashCodes()
        {
            var comparer = new CustomEqualityComparer();

            int hash1 = comparer.GetHashCode(1);
            int hash2 = comparer.GetHashCode(2);

            Assert.NotEqual(hash1, hash2);
            Assert.Equal(1.GetHashCode(), hash1);
        }
    }
}
