using System.Collections.Generic;
using System.IO;
using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 二叉搜索树算法Tests
    {
        // ScenarioId: SCN-0ea9f152
        [Fact]
        public void BinarySearchTreeRun_HappyPath_DoesNotThrow()
        {
            // BinarySearchTreeRun writes to Console; verify it completes without exception
            var exception = Record.Exception(() => 二叉搜索树算法.BinarySearchTreeRun());

            Assert.Null(exception);
        }

        [Fact]
        public void BinarySearchTreeRun_HappyPath_SearchesCorrectly()
        {
            // Verify the BST operations work correctly by using BinarySearchTree directly
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(20);
            bst.Insert(40);
            bst.Insert(70);
            bst.Insert(60);
            bst.Insert(80);

            // Match the assertions made in BinarySearchTreeRun
            Assert.True(bst.Search(40));
            Assert.False(bst.Search(25));
        }
    }

    public class BinarySearchTreeTests
    {
        // ScenarioId: SCN-157bd719
        [Fact]
        public void Insert_HappyPath_AddsValueAndCanBeFound()
        {
            var bst = new BinarySearchTree();
            bst.Insert(10);
            bst.Insert(5);
            bst.Insert(15);

            Assert.True(bst.Search(10));
            Assert.True(bst.Search(5));
            Assert.True(bst.Search(15));
        }

        // ScenarioId: SCN-c27f02c1
        [Fact]
        public void Insert_RootIsNull_True_SetsRoot()
        {
            // root == null is TRUE when tree is empty; first insert sets the root
            var bst = new BinarySearchTree();
            bst.Insert(42);

            // Root was set, so Search finds the value
            Assert.True(bst.Search(42));
            // Before insert, nothing was there
            Assert.False(bst.Search(0));
        }

        // ScenarioId: SCN-4e9e9a00
        [Fact]
        public void Insert_RootIsNull_False_InsertsViaRecursion()
        {
            // root != null (false branch) means InsertRec is called
            var bst = new BinarySearchTree();
            bst.Insert(50); // sets root
            bst.Insert(30); // root != null, uses InsertRec

            Assert.True(bst.Search(50));
            Assert.True(bst.Search(30));
        }

        // ScenarioId: SCN-5803b877
        [Fact]
        public void Search_HappyPath_FindsExistingValue()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(70);
            bst.Insert(20);
            bst.Insert(40);

            bool found = bst.Search(40);
            bool notFound = bst.Search(99);

            Assert.True(found);
            Assert.False(notFound);
        }

        // ScenarioId: SCN-0a03528a
        [Fact]
        public void InorderTraversal_HappyPath_OutputsInAscendingOrder()
        {
            var bst = new BinarySearchTree();
            int[] values = { 5, 3, 7, 1, 4, 6, 8 };
            foreach (var v in values) bst.Insert(v);

            // Capture console output to verify in-order traversal
            var sw = new StringWriter();
            var originalOut = System.Console.Out;
            System.Console.SetOut(sw);
            try
            {
                bst.InorderTraversal();
            }
            finally
            {
                System.Console.SetOut(originalOut);
            }

            var output = sw.ToString().Trim();
            var lines = output.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

            // In-order traversal of {5,3,7,1,4,6,8} should give 1,3,4,5,6,7,8
            Assert.Equal(7, lines.Length);
            Assert.Equal("1", lines[0]);
            Assert.Equal("3", lines[1]);
            Assert.Equal("8", lines[6]);
        }

        // ScenarioId: SCN-1fb94805
        [Fact]
        public void Delete_HappyPath_RemovesValueSuccessfully()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(70);
            bst.Insert(20);
            bst.Insert(40);

            bst.Delete(30);

            // 30 was deleted
            Assert.False(bst.Search(30));
            // Other values remain
            Assert.True(bst.Search(50));
            Assert.True(bst.Search(70));
            Assert.True(bst.Search(20));
            Assert.True(bst.Search(40));
        }

        [Fact]
        public void Delete_NodeWithTwoChildren_ReplacesWithInorderSuccessor()
        {
            // Deleting a node with two children: uses the right subtree minimum
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(70);
            bst.Insert(60);
            bst.Insert(80);

            bst.Delete(70); // has two children: 60 and 80

            Assert.False(bst.Search(70));
            Assert.True(bst.Search(60));
            Assert.True(bst.Search(80));
            Assert.True(bst.Search(50));
        }

        [Fact]
        public void Delete_LeafNode_RemovesCleanly()
        {
            var bst = new BinarySearchTree();
            bst.Insert(50);
            bst.Insert(30);

            bst.Delete(30); // leaf node

            Assert.False(bst.Search(30));
            Assert.True(bst.Search(50));
        }

        [Fact]
        public void Search_ValueNotPresent_ReturnsFalse()
        {
            var bst = new BinarySearchTree();
            bst.Insert(10);

            bool result = bst.Search(999);

            Assert.False(result);
            Assert.True(bst.Search(10)); // existing value still searchable
        }
    }
}
