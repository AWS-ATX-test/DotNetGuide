using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class RecursiveAlgorithmTests
    {
        #region SumNumbers Tests

        // ScenarioId: SCN-7cce961a
        [Fact]
        public void SumNumbers_BaseCase_ReturnsOne_WhenNEqualsOne()
        {
            int result = 递归算法.SumNumbers(1);
            Assert.Equal(1, result);
            Assert.NotEqual(2, result); // recursion did not happen further
        }

        // ScenarioId: SCN-bf8f555c
        [Fact]
        public void SumNumbers_RecursiveCase_AccumulatesSum_WhenNGreaterThanOne()
        {
            int result = 递归算法.SumNumbers(100);
            Assert.Equal(5050, result);
            Assert.NotEqual(1, result); // base-case early-return value was NOT the final value
        }

        // ScenarioId: SCN-5c202a70
        [Fact]
        public void SumNumbers_BoundaryValue_WhenNEqualsTwo()
        {
            int result = 递归算法.SumNumbers(2);
            Assert.Equal(3, result); // 2 + 1
            Assert.NotEqual(1, result); // recursion occurred once
        }

        // ScenarioId: SCN-b36d68ea
        [Fact]
        public void SumNumbers_HappyPath_ReturnsCorrectSum()
        {
            int result = 递归算法.SumNumbers(10);
            Assert.Equal(55, result); // 1+2+...+10 = 55
            Assert.True(result > 0);
        }

        #endregion

        #region Fibonacci Tests

        // ScenarioId: SCN-ae0a5b2e
        [Fact]
        public void Fibonacci_ReturnsZero_WhenNIsZero()
        {
            int result = 递归算法.Fibonacci(0);
            Assert.Equal(0, result);
            Assert.NotEqual(1, result); // base-case and recursive branches NOT entered
        }

        // ScenarioId: SCN-3730953f
        [Fact]
        public void Fibonacci_ReturnsZero_WhenNIsNegative()
        {
            int result = 递归算法.Fibonacci(-5);
            Assert.Equal(0, result);
            Assert.NotEqual(1, result); // recursion branch NOT entered
        }

        // ScenarioId: SCN-7219fd79
        [Fact]
        public void Fibonacci_EntersNextBranch_WhenNIsOne()
        {
            int result = 递归算法.Fibonacci(1);
            Assert.NotEqual(0, result); // zero-guard branch NOT taken
            Assert.Equal(1, result);
        }

        // ScenarioId: SCN-21e02a6f
        [Fact]
        public void Fibonacci_ReturnsOne_WhenNIsOne()
        {
            int result = 递归算法.Fibonacci(1);
            Assert.Equal(1, result);
            Assert.NotEqual(2, result); // recursive accumulation was NOT entered
        }

        // ScenarioId: SCN-6e9dd4a7
        [Fact]
        public void Fibonacci_ReturnsOne_WhenNIsTwo()
        {
            int result = 递归算法.Fibonacci(2);
            Assert.Equal(1, result);
            Assert.NotEqual(2, result); // recursive accumulation was NOT entered
        }

        // ScenarioId: SCN-5522355a
        [Fact]
        public void Fibonacci_Recurses_WhenNIsThree()
        {
            int result = 递归算法.Fibonacci(3);
            Assert.Equal(2, result); // Fib(2) + Fib(1) = 1 + 1 = 2
            Assert.NotEqual(1, result); // direct-return-1 NOT taken as final value
        }

        // ScenarioId: SCN-2577e748
        [Fact]
        public void Fibonacci_MCDC_NGreaterThanZeroFlip_WhenNIsZero()
        {
            int result = 递归算法.Fibonacci(0);
            Assert.Equal(0, result); // n <= 0 guard triggered
            Assert.NotEqual(1, result); // compound base-case branch NOT entered
        }

        // ScenarioId: SCN-46ba30fa
        [Fact]
        public void Fibonacci_MCDC_NLessThanOrEqualToTwoFlip_WhenNIsThree()
        {
            int result = 递归算法.Fibonacci(3);
            Assert.Equal(2, result);
            Assert.NotEqual(1, result); // direct-return-1 path NOT taken
        }

        // ScenarioId: SCN-4dc1475f
        [Fact]
        public void Fibonacci_CorrectResult_WhenNIsThirty()
        {
            int result = 递归算法.Fibonacci(30);
            Assert.Equal(832040, result);
            Assert.NotEqual(0, result);
        }

        // ScenarioId: SCN-2d71a062
        [Fact]
        public void Fibonacci_HappyPath_ReturnsCorrectValue()
        {
            int result = 递归算法.Fibonacci(10);
            Assert.Equal(55, result);
            Assert.True(result > 0);
        }

        #endregion

        #region ArraySum Tests

        // ScenarioId: SCN-0e52f075
        [Fact]
        public void ArraySum_BaseCase_ReturnsZero_WhenIndexEqualsArrayLength()
        {
            int[] arr = { 1, 2, 3 };
            int result = 递归算法.ArraySum(arr, 3); // index == arr.Length
            Assert.Equal(0, result);
            Assert.Equal(0, result); // recursive accumulation branch NOT entered
        }

        // ScenarioId: SCN-079064df
        [Fact]
        public void ArraySum_BaseCase_ReturnsZero_WhenIndexExceedsArrayLength()
        {
            int[] arr = { 1, 2, 3 };
            int result = 递归算法.ArraySum(arr, 5); // index > arr.Length
            Assert.Equal(0, result);
            Assert.True(result == 0);
        }

        // ScenarioId: SCN-89eb0c76
        [Fact]
        public void ArraySum_Recurses_WhenIndexIsWithinBounds()
        {
            int[] arr = { 1, 88, 66, 4, 100 };
            int result = 递归算法.ArraySum(arr, 0);
            Assert.Equal(259, result);
            Assert.NotEqual(0, result); // zero-return base-case was NOT final return
        }

        // ScenarioId: SCN-4fa1dcd5
        [Fact]
        public void ArraySum_EmptyArray_ReturnsZero()
        {
            int[] arr = new int[0];
            int result = 递归算法.ArraySum(arr, 0);
            Assert.Equal(0, result);
            Assert.True(result == 0); // no recursive call made
        }

        // ScenarioId: SCN-588c05bd
        [Fact]
        public void ArraySum_HappyPath_ReturnsCorrectSum()
        {
            int[] arr = { 10, 20, 30 };
            int result = 递归算法.ArraySum(arr, 0);
            Assert.Equal(60, result);
            Assert.True(result > 0);
        }

        #endregion

        #region Factorial Tests

        // ScenarioId: SCN-fad4b3c0
        [Fact]
        public void Factorial_BaseCase_ReturnsOne_WhenNIsZero()
        {
            int result = 递归算法.Factorial(0);
            Assert.Equal(1, result);
            Assert.NotEqual(0, result); // recursive branch NOT entered
        }

        // ScenarioId: SCN-560bedae
        [Fact]
        public void Factorial_BaseCase_ReturnsOne_WhenNIsOne()
        {
            int result = 递归算法.Factorial(1);
            Assert.Equal(1, result);
            Assert.NotEqual(2, result); // recursive branch NOT entered
        }

        // ScenarioId: SCN-c0d1be90
        [Fact]
        public void Factorial_Recurses_WhenNIsGreaterThanOne()
        {
            int result = 递归算法.Factorial(5);
            Assert.Equal(120, result);
            Assert.NotEqual(1, result); // direct-return-1 base-case NOT taken as final result
        }

        // ScenarioId: SCN-a872fcc4
        [Fact]
        public void Factorial_MCDC_NEqualsZeroFlip_WhenNIsTwo()
        {
            int result = 递归算法.Factorial(2);
            Assert.Equal(2, result); // 2 * 1
            Assert.NotEqual(1, result); // base-case branch NOT taken
        }

        // ScenarioId: SCN-4e24ec81
        [Fact]
        public void Factorial_BoundaryValue_WhenNIsTwo()
        {
            int result = 递归算法.Factorial(2);
            Assert.Equal(2, result);
            Assert.NotEqual(1, result);
        }

        // ScenarioId: SCN-c6ab7338
        [Fact]
        public void Factorial_HappyPath_ReturnsCorrectFactorial()
        {
            int result = 递归算法.Factorial(6);
            Assert.Equal(720, result);
            Assert.True(result > 1);
        }

        #endregion

        #region Run Method Tests

        // ScenarioId: SCN-af935d81
        [Fact]
        public void RecursiveAlgorithmSum_HappyPath_DoesNotThrow()
        {
            var ex = Record.Exception(() => 递归算法.RecursiveAlgorithmSum());
            Assert.Null(ex);
            // Confirm the calculation result independently
            int result = 递归算法.SumNumbers(100);
            Assert.Equal(5050, result);
        }

        // ScenarioId: SCN-8679a769
        [Fact]
        public void FibonacciSum_HappyPath_DoesNotThrow()
        {
            var ex = Record.Exception(() => 递归算法.FibonacciSum());
            Assert.Null(ex);
            // Confirm Fibonacci(30) independently
            int result = 递归算法.Fibonacci(30);
            Assert.Equal(832040, result);
        }

        // ScenarioId: SCN-5a6f2145
        [Fact]
        public void RecursiveArraySum_HappyPath_DoesNotThrow()
        {
            var ex = Record.Exception(() => 递归算法.RecursiveArraySum());
            Assert.Null(ex);
            // Confirm array sum independently
            int[] numbers = { 1, 88, 66, 4, 100 };
            int result = 递归算法.ArraySum(numbers, 0);
            Assert.Equal(259, result);
        }

        // ScenarioId: SCN-37ebcc17
        [Fact]
        public void RecursiveFactorial_HappyPath_DoesNotThrow()
        {
            var ex = Record.Exception(() => 递归算法.RecursiveFactorial());
            Assert.Null(ex);
            // Confirm 5! independently
            int result = 递归算法.Factorial(5);
            Assert.Equal(120, result);
        }

        #endregion
    }
}
