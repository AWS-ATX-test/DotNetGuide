using System;
using Xunit;
using HelloDotNetGuide.设计模式;
using static HelloDotNetGuide.设计模式.单例模式;

namespace HelloDotNetGuide.Tests
{
    public class SingletonEagerTests
    {
        // ScenarioId: SCN-b34ea72b
        [Fact]
        public void DoSomething_HappyPath_CompletesWithoutException()
        {
            // Arrange
            var instance = SingletonEager.Instance;

            // Act
            var exception = Record.Exception(() => instance.DoSomething());

            // Assert
            Assert.Null(exception);
            Assert.NotNull(instance);
        }

        [Fact]
        public void Instance_AlwaysReturnsSameObject()
        {
            // Eager singleton: same instance every time
            var instance1 = SingletonEager.Instance;
            var instance2 = SingletonEager.Instance;

            Assert.Same(instance1, instance2);
            Assert.NotNull(instance1);
        }

        [Fact]
        public void Instance_IsOfCorrectType()
        {
            var instance = SingletonEager.Instance;

            Assert.IsType<SingletonEager>(instance);
            Assert.NotNull(instance);
        }
    }

    public class SingletonLazyTests
    {
        // ScenarioId: SCN-808ed84a
        [Fact]
        public void DoSomething_HappyPath_CompletesWithoutException()
        {
            // Arrange
            var instance = SingletonLazy.Instance;

            // Act
            var exception = Record.Exception(() => instance.DoSomething());

            // Assert
            Assert.Null(exception);
            Assert.NotNull(instance);
        }

        [Fact]
        public void Instance_AlwaysReturnsSameObject()
        {
            // Double-checked locking singleton: same instance every time
            var instance1 = SingletonLazy.Instance;
            var instance2 = SingletonLazy.Instance;

            Assert.Same(instance1, instance2);
            Assert.NotNull(instance1);
        }

        [Fact]
        public void Instance_IsOfCorrectType()
        {
            var instance = SingletonLazy.Instance;

            Assert.IsType<SingletonLazy>(instance);
            Assert.NotNull(instance);
        }
    }

    public class SingletonByLazyTests
    {
        // ScenarioId: SCN-ab81d51b
        [Fact]
        public void DoSomething_HappyPath_CompletesWithoutException()
        {
            // Arrange
            var instance = SingletonByLazy.Instance;

            // Act
            var exception = Record.Exception(() => instance.DoSomething());

            // Assert
            Assert.Null(exception);
            Assert.NotNull(instance);
        }

        [Fact]
        public void Instance_AlwaysReturnsSameObject()
        {
            // Lazy<T>-based singleton: same instance every time
            var instance1 = SingletonByLazy.Instance;
            var instance2 = SingletonByLazy.Instance;

            Assert.Same(instance1, instance2);
            Assert.NotNull(instance1);
        }

        [Fact]
        public void Instance_IsOfCorrectType()
        {
            var instance = SingletonByLazy.Instance;

            Assert.IsType<SingletonByLazy>(instance);
            Assert.NotNull(instance);
        }
    }
}
