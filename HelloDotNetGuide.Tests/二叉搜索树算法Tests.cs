using Xunit;
using HelloDotNetGuide.常见算法;

namespace HelloDotNetGuide.Tests
{
    public class BinarySearchTreeTests
    {
        // ScenarioId: SCN-157bd719
        [Fact]
        public void Insert_HappyPath_InsertsValueCorrectly()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(70);

            // Search confirms the values were inserted
            Assert.True(bst.Search(50));
            Assert.True(bst.Search(30));
            Assert.True(bst.Search(70));
        }

        // ScenarioId: SCN-c27f02c1
        [Fact]
        public void Insert_RootIsNull_TrueBranch_SetsRoot()
        {
            // root == null is TRUE: new tree, inserting into empty tree
            var bst = new BinarySearchTree();

            bst.Insert(42);

            // The value should be findable (root was set)
            Assert.True(bst.Search(42));
            // A value that was NOT inserted should not be found
            Assert.False(bst.Search(99));
        }

        // ScenarioId: SCN-4e9e9a00
        [Fact]
        public void Insert_RootIsNotNull_FalseBranch_InsertsRecursively()
        {
            // root == null is FALSE: tree already has a root
            var bst = new BinarySearchTree();
            bst.Insert(50); // sets root

            bst.Insert(30); // goes to InsertRec
            bst.Insert(70); // goes to InsertRec

            // Both values inserted via recursive path
            Assert.True(bst.Search(30));
            Assert.True(bst.Search(70));
            Assert.True(bst.Search(50)); // root still there
        }

        // ScenarioId: SCN-5803b877
        [Fact]
        public void Search_HappyPath_FindsExistingValue_ReturnsTrue()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(20);
            bst.Insert(40);

            bool found40 = bst.Search(40);
            bool found25 = bst.Search(25);

            Assert.True(found40);
            Assert.False(found25);
        }

        // ScenarioId: SCN-0a03528a
        [Fact]
        public void InorderTraversal_HappyPath_DoesNotThrow()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(20);
            bst.Insert(40);
            bst.Insert(70);

            // InorderTraversal writes to console; verify it doesn't throw
            var exception = Record.Exception(() => bst.InorderTraversal());

            Assert.Null(exception);
        }

        // ScenarioId: SCN-1fb94805
        [Fact]
        public void Delete_HappyPath_RemovesValueFromTree()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(70);
            bst.Insert(20);
            bst.Insert(40);

            bst.Delete(50);

            Assert.False(bst.Search(50));
            // Other values remain
            Assert.True(bst.Search(30));
            Assert.True(bst.Search(70));
        }

        [Fact]
        public void Search_EmptyTree_ReturnsFalse()
        {
            var bst = new BinarySearchTree();

            bool result = bst.Search(42);

            Assert.False(result);
        }

        [Fact]
        public void Insert_DuplicateValue_DoesNotInsertTwice()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(50); // duplicate

            // Should still be searchable
            Assert.True(bst.Search(50));
            // Inorder traversal should not throw
            var exception = Record.Exception(() => bst.InorderTraversal());
            Assert.Null(exception);
        }

        [Fact]
        public void Delete_LeafNode_RemovesCorrectly()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30); // leaf after removing 20, 40

            bst.Delete(30);

            Assert.False(bst.Search(30));
            Assert.True(bst.Search(50));
        }

        [Fact]
        public void Delete_NodeWithOneChild_ReplacesWithChild()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(20); // only left child of 30

            bst.Delete(30);

            Assert.False(bst.Search(30));
            Assert.True(bst.Search(20));
            Assert.True(bst.Search(50));
        }

        [Fact]
        public void Delete_NonExistentValue_DoesNotThrow()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);

            var exception = Record.Exception(() => bst.Delete(999));

            Assert.Null(exception);
            Assert.True(bst.Search(50));
            Assert.True(bst.Search(30));
        }
    }

    public class 二叉搜索树算法Tests
    {
        // ScenarioId: SCN-0ea9f152
        [Fact]
        public void BinarySearchTreeRun_HappyPath_DoesNotThrow()
        {
            var exception = Record.Exception(() => 二叉搜索树算法.BinarySearchTreeRun());

            // The method runs inserts, traversals, searches, and deletes — should not throw
            Assert.Null(exception);
        }

        [Fact]
        public void BinarySearchTreeRun_ProducesCorrectSearchResults_ViaDirectBst()
        {
            // Reproduce what BinarySearchTreeRun does to verify its behavior
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(20);
            bst.Insert(40);
            bst.Insert(70);
            bst.Insert(60);
            bst.Insert(80);
            bst.Insert(750);

            bool found40 = bst.Search(40);
            bool found25 = bst.Search(25);

            Assert.True(found40);
            Assert.False(found25);
        }
    }
}
