using System.Collections.Generic;
using HelloDotNetGuide.常见算法;
using Xunit;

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

            // Assert - the source comment says simultaneous use outputs: 6,7,9
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            Assert.Equal(new List<int> { 6, 7, 9 }, result);
        }

        // ScenarioId: SCN-8975160a
        [Fact]
        public void GetAfterRemoveListData_ForLoop_BranchTrue_LoopExecutes()
        {
            // The loop runs 5 times (i = 0..4), applying RemoveAt and Remove each iteration.
            // When the loop executes, the list is pruned from 10 elements to 3.
            var result = List集合相关算法.GetAfterRemoveListData();

            // If the loop executed, 7 elements are removed and 3 remain
            Assert.Equal(3, result.Count);
            // The known output when both RemoveAt and Remove are used together
            Assert.Equal(new List<int> { 6, 7, 9 }, result);
        }

        // ScenarioId: SCN-31d1a3c8
        [Fact]
        public void GetAfterRemoveListData_ForLoop_BranchFalse_LoopSkipped()
        {
            // The loop condition `i < 5` eventually becomes false.
            // When the loop exits (i reaches 5), the result has exactly 3 elements.
            // If the loop were never entered at all (boundary condition),
            // the list would have 10 elements. We verify the loop DID run by checking count == 3.
            var result = List集合相关算法.GetAfterRemoveListData();

            // The false branch (loop exited) means we have the final 3-element list
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
        }

        // ScenarioId: SCN-a76978b5
        [Fact]
        public void GetAfterRemoveListData_ForLoop_AtBoundary_iEquals5_LoopStops()
        {
            // When i == 5, the condition i < 5 is FALSE, so the loop stops.
            // This distinguishes < from <=: if it were <=, the loop would run one more time (i=5)
            // and attempt RemoveAt(5) / Remove(5) on the remaining 3-element list,
            // which would cause an exception or different result.
            // With <, at i==5 the loop exits and the result is { 6, 7, 9 }.
            var result = List集合相关算法.GetAfterRemoveListData();

            Assert.Equal(3, result.Count);
            // Specifically verify element values - if loop ran with i=5 on 3-element list,
            // RemoveAt(5) would throw ArgumentOutOfRangeException, so reaching here proves < is correct
            Assert.Equal(6, result[0]);
            Assert.Equal(7, result[1]);
            Assert.Equal(9, result[2]);
        }
    }
}
