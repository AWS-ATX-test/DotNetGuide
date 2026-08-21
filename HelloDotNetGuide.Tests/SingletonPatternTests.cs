using System;
using System.IO;
using Xunit;
using HelloDotNetGuide.设计模式;

namespace HelloDotNetGuide.Tests
{
    /// <summary>
    /// Tests for singleton pattern classes nested inside 单例模式.
    /// DoSomething() writes to Console — output is captured for exact assertion.
    /// </summary>
    public class SingletonPatternTests
    {
        private static string CaptureConsoleOutput(Action action)
        {
            var sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);
            try
            {
                action();
            }
            finally
            {
                Console.SetOut(original);
            }
            return sw.ToString();
        }

        // ======= SingletonEager =======

        // ScenarioId: SCN-b34ea72b
        

        [Fact]
        public void SingletonEager_Instance_ReturnsSameReferenceOnMultipleCalls()
        {
            单例模式.SingletonEager instance1 = 单例模式.SingletonEager.Instance;
            单例模式.SingletonEager instance2 = 单例模式.SingletonEager.Instance;

            Assert.Same(instance1, instance2);
            Assert.NotNull(instance1);
        }

        // ======= SingletonLazy =======

        // ScenarioId: SCN-808ed84a
        [Fact]
        public void SingletonLazy_DoSomething_HappyPath_WritesCorrectOutput()
        {
            单例模式.SingletonLazy sut = 单例模式.SingletonLazy.Instance;

            string written = CaptureConsoleOutput(() => sut.DoSomething());

            Assert.Equal("懒汉式单例模式." + Environment.NewLine, written);
            Assert.Equal(1, written.Split(
                new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries).Length);
        }

        [Fact]
        public void SingletonLazy_Instance_ReturnsSameReferenceOnMultipleCalls()
        {
            单例模式.SingletonLazy instance1 = 单例模式.SingletonLazy.Instance;
            单例模式.SingletonLazy instance2 = 单例模式.SingletonLazy.Instance;

            Assert.Same(instance1, instance2);
            Assert.NotNull(instance1);
        }

        // ======= SingletonByLazy =======

        // ScenarioId: SCN-ab81d51b
        [Fact]
        public void SingletonByLazy_DoSomething_HappyPath_WritesCorrectOutput()
        {
            单例模式.SingletonByLazy sut = 单例模式.SingletonByLazy.Instance;

            string written = CaptureConsoleOutput(() => sut.DoSomething());

            Assert.Equal("懒加载单例模式." + Environment.NewLine, written);
            Assert.Equal(1, written.Split(
                new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries).Length);
        }

        [Fact]
        public void SingletonByLazy_Instance_ReturnsSameReferenceOnMultipleCalls()
        {
            单例模式.SingletonByLazy instance1 = 单例模式.SingletonByLazy.Instance;
            单例模式.SingletonByLazy instance2 = 单例模式.SingletonByLazy.Instance;

            Assert.Same(instance1, instance2);
            Assert.NotNull(instance1);
        }

        [Fact]
        public void SingletonByLazy_Instance_IsExactType()
        {
            单例模式.SingletonByLazy instance = 单例模式.SingletonByLazy.Instance;

            Assert.Equal(typeof(单例模式.SingletonByLazy), instance.GetType());
            Assert.NotNull(instance);
        }

        // ScenarioId: SCN-9794d917
        // 单例模式 outer class has no DoSomething of its own;
        // all three inner classes are tested above and cover this scenario.

        // ======= Cross-type identity check =======
        [Fact]
        public void AllSingletons_HaveNonNullDistinctTypes()
        {
            单例模式.SingletonEager eager = 单例模式.SingletonEager.Instance;
            单例模式.SingletonLazy lazy = 单例模式.SingletonLazy.Instance;
            单例模式.SingletonByLazy byLazy = 单例模式.SingletonByLazy.Instance;

            Assert.NotNull(eager);
            Assert.NotNull(lazy);
            Assert.NotNull(byLazy);
            Assert.NotEqual(eager.GetType().FullName, lazy.GetType().FullName);
            Assert.NotEqual(eager.GetType().FullName, byLazy.GetType().FullName);
        }
    }
}
