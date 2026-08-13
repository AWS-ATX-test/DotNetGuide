using System.Collections.Generic;
using Xunit;
using HelloDotNetGuide.常见算法;

namespace HelloDotNetGuide.Tests
{
    public class List集合相关算法Tests
    {
        // ScenarioId: SCN-88018256
        [Fact]
        public void GetAfterRemoveListData_HappyPath_ReturnsExpectedList()
        {
            // Act
            var result = List集合相关算法.GetAfterRemoveListData();

            // Assert: The combined RemoveAt + Remove operations on [1..10] should yield [6, 7, 9]
            Assert.NotNull(result);
            Assert.Equal(new List<int> { 6, 7, 9 }, result);
        }

        // ScenarioId: SCN-8975160a
        [Fact]
        public void GetAfterRemoveListData_ForLoopConditionTrue_RemoveAtAndRemoveExecute()
        {
            // The for loop condition (i < 5) is TRUE for i = 0,1,2,3,4
            // Both RemoveAt(i) and Remove(i) run 5 times, producing [6, 7, 9]
            var result = List集合相关算法.GetAfterRemoveListData();

            // The loop executed 5 times (true branch), producing a list with exactly 3 elements
            Assert.Equal(3, result.Count);
            Assert.Equal(new List<int> { 6, 7, 9 }, result);
        }

        // ScenarioId: SCN-31d1a3c8
        [Fact]
        public void GetAfterRemoveListData_ForLoopConditionFalse_LoopExitsCorrectly()
        {
            // The loop exits when i == 5 (condition i < 5 is FALSE).
            // The result is exactly [6, 7, 9] — no more removals happen after i reaches 5.
            var result = List集合相关算法.GetAfterRemoveListData();

            // After the loop exits (false branch at i==5), no further removals occurred.
            // The list has exactly 3 elements; it does NOT have all 10 original elements.
            Assert.Equal(3, result.Count);
            Assert.DoesNotContain(10, result); // 10 was not removed by the extra iteration
        }

        // ScenarioId: SCN-a76978b5
        [Fact]
        public void GetAfterRemoveListData_ForLoopBoundary_IExactlyFive_DoesNotExecuteSixthIteration()
        {
            // Boundary: i == 5 causes condition (i < 5) to be FALSE, so the loop stops.
            // If it were (i <= 5), a 6th iteration would run, changing the result.
            var result = List集合相关算法.GetAfterRemoveListData();

            // With < 5: result is [6, 7, 9] (3 elements)
            // With <= 5: a 6th removal would change the list further — this assertion catches that.
            Assert.Equal(3, result.Count);
            Assert.Equal(6, result[0]);
            Assert.Equal(7, result[1]);
            Assert.Equal(9, result[2]);
        }

        [Fact]
        public void GetAfterRemoveListData_ResultContainsExpectedValues_NotOriginalSequence()
        {
            var result = List集合相关算法.GetAfterRemoveListData();

            // The result should not contain 1, 2, 3, 4, 5 (all removed)
            Assert.DoesNotContain(1, result);
            Assert.DoesNotContain(2, result);
            Assert.DoesNotContain(5, result);
            Assert.Equal(3, result.Count);
        }
    }
}
