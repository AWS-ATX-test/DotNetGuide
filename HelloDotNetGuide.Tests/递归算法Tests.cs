using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 递归算法Tests
    {
        // ── SumNumbers ─────────────────────────────────────────────────────

        [Fact]
        public void SumNumbers_base_case_n_equals_1_returns_1()
        {
            int result = 递归算法.SumNumbers(1);
            Assert.Equal(1, result);
            Assert.True(result > 0);
        }

        [Fact]
        public void SumNumbers_recursive_case_n_greater_than_1_accumulates_sum()
        {
            int result = 递归算法.SumNumbers(100);
            Assert.Equal(5050, result);
            Assert.NotEqual(1, result);
        }

        [Fact]
        public void SumNumbers_boundary_n_equals_2_returns_3()
        {
            int result = 递归算法.SumNumbers(2);
            Assert.Equal(3, result);
            Assert.Equal(2 + 1, result);
        }

        // ScenarioId: SCN-b36d68ea
        [Fact]
        public void sumnumbers_happy_path()
        {
            int result = 递归算法.SumNumbers(10);
            Assert.Equal(55, result);
            Assert.True(result > 0);
        }

        // ── Fibonacci ──────────────────────────────────────────────────────

        [Fact]
        public void Fibonacci_non_positive_input_returns_0()
        {
            int resultZero = 递归算法.Fibonacci(0);
            int resultNeg = 递归算法.Fibonacci(-1);
            Assert.Equal(0, resultZero);
            Assert.Equal(0, resultNeg);
        }

        [Fact]
        public void Fibonacci_positive_input_does_not_short_circuit_to_zero()
        {
            int result = 递归算法.Fibonacci(5);
            Assert.Equal(5, result);
            Assert.NotEqual(0, result);
        }

        [Fact]
        public void Fibonacci_n_equals_1_returns_1()
        {
            int result = 递归算法.Fibonacci(1);
            Assert.Equal(1, result);
            Assert.NotEqual(0, result);
        }

        [Fact]
        public void Fibonacci_n_equals_2_returns_1()
        {
            int result = 递归算法.Fibonacci(2);
            Assert.Equal(1, result);
            Assert.NotEqual(0, result);
        }

        [Fact]
        public void Fibonacci_n_equals_3_falls_through_to_recursion()
        {
            int result = 递归算法.Fibonacci(3);
            Assert.Equal(2, result);
            Assert.NotEqual(1, result);
        }

        [Fact]
        public void Fibonacci_large_n_produces_correct_sequence_value()
        {
            int result = 递归算法.Fibonacci(30);
            Assert.Equal(832040, result);
            Assert.True(result > 0);
        }

        // ScenarioId: SCN-2d71a062
        [Fact]
        public void fibonacci_happy_path()
        {
            int result = 递归算法.Fibonacci(10);
            // F(10) = 55
            Assert.Equal(55, result);
            Assert.True(result > 0);
        }

        // ── ArraySum ───────────────────────────────────────────────────────

        [Fact]
        public void ArraySum_index_at_array_length_returns_0()
        {
            int[] arr = { 1, 2, 3 };
            int result = 递归算法.ArraySum(arr, arr.Length);
            Assert.Equal(0, result);
            Assert.True(result == 0);
        }

        [Fact]
        public void ArraySum_index_exceeds_array_length_still_returns_0()
        {
            int[] arr = { 5 };
            int result = 递归算法.ArraySum(arr, 5);
            Assert.Equal(0, result);
            Assert.True(result == 0);
        }

        [Fact]
        public void ArraySum_index_within_bounds_recurses_and_sums_correctly()
        {
            int[] arr = { 1, 88, 66, 4, 100 };
            int result = 递归算法.ArraySum(arr, 0);
            Assert.Equal(259, result);
            Assert.NotEqual(0, result);
        }

        [Fact]
        public void ArraySum_empty_array_returns_0()
        {
            int[] arr = new int[0];
            int result = 递归算法.ArraySum(arr, 0);
            Assert.Equal(0, result);
            Assert.True(result == 0);
        }

        // ScenarioId: SCN-588c05bd
        [Fact]
        public void arraysum_happy_path()
        {
            int[] arr = { 10, 20, 30 };
            int result = 递归算法.ArraySum(arr, 0);
            Assert.Equal(60, result);
            Assert.True(result > 0);
        }

        // ── Factorial ─────────────────────────────────────────────────────

        [Fact]
        public void Factorial_n_equals_0_returns_1()
        {
            int result = 递归算法.Factorial(0);
            Assert.Equal(1, result);
            Assert.True(result == 1);
        }

        [Fact]
        public void Factorial_n_equals_1_returns_1()
        {
            int result = 递归算法.Factorial(1);
            Assert.Equal(1, result);
            Assert.True(result == 1);
        }

        [Fact]
        public void Factorial_n_equals_2_falls_through_to_recursion()
        {
            int result = 递归算法.Factorial(2);
            Assert.Equal(2, result);
            Assert.NotEqual(1, result);
        }

        [Fact]
        public void Factorial_n_equals_5_returns_120()
        {
            int result = 递归算法.Factorial(5);
            Assert.Equal(120, result);
            Assert.True(result > 1);
        }

        // ScenarioId: SCN-c6ab7338
        [Fact]
        public void factorial_happy_path()
        {
            int result = 递归算法.Factorial(6);
            Assert.Equal(720, result);
            Assert.True(result > 0);
        }

        // ── Run methods ───────────────────────────────────────────────────

        // ScenarioId: SCN-af935d81
        [Fact]
        public void recursivealgorithmsum_happy_path()
        {
            var exception = Record.Exception(() => 递归算法.RecursiveAlgorithmSum());
            Assert.Null(exception);
            // Verify the underlying calculation independently
            int result = 递归算法.SumNumbers(100);
            Assert.Equal(5050, result);
        }

        // ScenarioId: SCN-8679a769
        [Fact]
        public void fibonaccisum_happy_path()
        {
            var exception = Record.Exception(() => 递归算法.FibonacciSum());
            Assert.Null(exception);
            // Verify the underlying calculation independently
            int result = 递归算法.Fibonacci(30);
            Assert.Equal(832040, result);
        }

        // ScenarioId: SCN-5a6f2145
        [Fact]
        public void recursivearraysum_happy_path()
        {
            var exception = Record.Exception(() => 递归算法.RecursiveArraySum());
            Assert.Null(exception);
            // Verify the underlying calculation independently
            int[] numbers = { 1, 88, 66, 4, 100 };
            int sum = 递归算法.ArraySum(numbers, 0);
            Assert.Equal(259, sum);
        }

        // ScenarioId: SCN-37ebcc17
        [Fact]
        public void recursivefactorial_happy_path()
        {
            var exception = Record.Exception(() => 递归算法.RecursiveFactorial());
            Assert.Null(exception);
            // Verify the underlying calculation independently
            int result = 递归算法.Factorial(5);
            Assert.Equal(120, result);
        }
    }
}
