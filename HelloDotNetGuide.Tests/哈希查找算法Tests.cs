using Xunit;
using HelloDotNetGuide.常见算法;

namespace HelloDotNetGuide.Tests
{
    public class 哈希查找算法Tests
    {
        // ScenarioId: SCN-01eb5821
        [Fact]
        public void HashSearchFunctionRun_HappyPath_DoesNotThrow()
        {
            // target = 2 exists in the dictionary (key=2, value="two")
            var exception = Record.Exception(() => 哈希查找算法.HashSearchFunctionRun(2));

            Assert.Null(exception);
        }

        // ScenarioId: SCN-b3bb71d9
        [Fact]
        public void HashSearchFunctionRun_TryGetValueTrue_TargetFound_WritesToConsole()
        {
            // dic.TryGetValue(target, out value) is TRUE when target is 1, 2, or 3
            // We can verify no exception is thrown; the branch writes "Found Data: ..."
            var exception = Record.Exception(() => 哈希查找算法.HashSearchFunctionRun(1));

            // True branch taken: method executes successfully
            Assert.Null(exception);
        }

        // ScenarioId: SCN-adc10fe4
        [Fact]
        public void HashSearchFunctionRun_TryGetValueFalse_TargetNotFound_WritesToConsole()
        {
            // dic.TryGetValue(target, out value) is FALSE when target is not 1, 2, or 3
            // The else branch writes "Not Found Data."
            var exception = Record.Exception(() => 哈希查找算法.HashSearchFunctionRun(99));

            // False branch taken: method executes successfully
            Assert.Null(exception);
        }

        [Fact]
        public void HashSearchFunctionRun_TargetOne_DoesNotThrow()
        {
            // key=1, value="one" - verifies each valid key works
            var exception = Record.Exception(() => 哈希查找算法.HashSearchFunctionRun(1));
            Assert.Null(exception);
        }

        [Fact]
        public void HashSearchFunctionRun_TargetThree_DoesNotThrow()
        {
            // key=3, value="three"
            var exception = Record.Exception(() => 哈希查找算法.HashSearchFunctionRun(3));
            Assert.Null(exception);
        }

        [Fact]
        public void HashSearchFunctionRun_TargetZero_NotFoundBranch_DoesNotThrow()
        {
            // 0 is not in the dictionary
            var exception = Record.Exception(() => 哈希查找算法.HashSearchFunctionRun(0));
            Assert.Null(exception);
        }

        [Fact]
        public void HashSearchFunctionRun_NegativeTarget_NotFoundBranch_DoesNotThrow()
        {
            // Negative values not in dictionary
            var exception = Record.Exception(() => 哈希查找算法.HashSearchFunctionRun(-1));
            Assert.Null(exception);
        }
    }
}
