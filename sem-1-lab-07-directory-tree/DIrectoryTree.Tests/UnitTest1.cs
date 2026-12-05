using System;
using System.Linq;
using NUnit.Framework;
using DirectoryTree;

namespace DirectoryTree.Tests;

[TestFixture]
[NonParallelizable]
public class DirectoryTreeTests
{
    [Test]
    public void CollectTree_Example_PreservesNamesAndDepths()
    {
        TreeElement[] tree = Program.CollectTree(new[]
        {
            "Root", "", "BEGIN Documents", "BEGIN Projects", "END", "",
            "BEGIN Images", "END", "END", "", "BEGIN Downloads", "END"
        });

        Assert.Multiple(() =>
        {
            Assert.That(tree.Select(element => element.Var).ToArray(), Is.EqualTo(new[]
            {
                "Root", "Documents", "Projects", "Images", "Downloads"
            }));
            Assert.That(tree.Select(element => element.Offset).ToArray(), Is.EqualTo(new[] { -1, 0, 1, 1, 0 }));
        });
    }

    [Test]
    public void CollectTree_EmptyInput_ReturnsEmptyTree()
    {
        TreeElement[] tree = Program.CollectTree(Array.Empty<string>());

        Assert.That(tree, Is.Empty);
    }

    [Test]
    public void CollectTree_OnlyRoot_ReturnsRootAtCorrectDepth()
    {
        TreeElement[] tree = Program.CollectTree(new[] { "A" });

        Assert.Multiple(() =>
        {
            Assert.That(tree, Has.Length.EqualTo(1));
            Assert.That(tree[0].Var, Is.EqualTo("A"));
            Assert.That(tree[0].Offset, Is.EqualTo(-1));
        });
    }

    [Test]
    public void CollectTree_BlankLines_DoNotSkipDirectories()
    {
        TreeElement[] tree = Program.CollectTree(new[]
        {
            "Root", "", "BEGIN Documents", "", "BEGIN Projects", "END", "END"
        });

        Assert.That(tree.Select(element => element.Var).ToArray(), Is.EqualTo(new[]
        {
            "Root", "Documents", "Projects"
        }));
    }

    [Test]
    public void CollectTree_NestedDirectories_IncreaseDepth()
    {
        TreeElement[] tree = Program.CollectTree(new[]
        {
            "A", "BEGIN B", "BEGIN C", "BEGIN D", "END", "END", "END"
        });

        Assert.That(tree.Select(element => element.Offset).ToArray(), Is.EqualTo(new[] { -1, 0, 1, 2 }));
    }

    [Test]
    public void CollectTree_SiblingDirectories_HaveSameDepth()
    {
        TreeElement[] tree = Program.CollectTree(new[] { "A", "BEGIN B", "END", "BEGIN C", "END" });

        Assert.That(tree.Select(element => element.Offset).ToArray(), Is.EqualTo(new[] { -1, 0, 0 }));
    }

    [Test]
    public void PrintTree_Example_ProducesExpectedBranches()
    {
        string[] lines = Program.PrintTree(Program.CollectTree(new[]
        {
            "Root", "", "BEGIN Documents", "BEGIN Projects", "END", "",
            "BEGIN Images", "END", "END", "", "BEGIN Downloads", "END"
        }));

        Assert.That(lines, Is.EqualTo(new[]
        {
            "Root",
            "├─Documents",
            "│ ├─Projects",
            "│ └─Images",
            "└─Downloads"
        }));
    }

    [Test]
    public void PrintTree_OnlyRoot_PrintsItsName()
    {
        string[] lines = Program.PrintTree(Program.CollectTree(new[] { "A" }));

        Assert.That(lines, Is.EqualTo(new[] { "A" }));
    }

    [Test]
    public void PrintTree_SiblingDirectories_EndsLastBranch()
    {
        string[] lines = Program.PrintTree(Program.CollectTree(new[] { "A", "BEGIN B", "END", "BEGIN C", "END" }));

        Assert.That(lines, Is.EqualTo(new[] { "A", "├─B", "└─C" }));
    }

    [Test]
    public void PrintTree_LastSiblingWithChildren_EndsItsBranch()
    {
        string[] lines = Program.PrintTree(Program.CollectTree(new[]
        {
            "Root", "BEGIN A", "BEGIN C", "END", "END", "BEGIN B", "BEGIN D", "END", "END"
        }));

        Assert.That(lines, Is.EqualTo(new[]
        {
            "Root",
            "├─A",
            "│ └─C",
            "└─B",
            "  └─D"
        }));
    }

    [Test]
    public void PrintTree_EmptyTree_PrintsNothing()
    {
        string[] lines = Program.PrintTree(Array.Empty<TreeElement>());

        Assert.That(lines, Is.Empty);
    }
}
