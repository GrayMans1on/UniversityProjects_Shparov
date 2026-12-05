using System;
using System.Collections.Generic;
using System.IO;

namespace DirectoryTree;

public class Program
{
    private static void Main()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "tree.txt");
        string[] lines = File.ReadAllLines(path);
        TreeElement[] tree = CollectTree(lines);

        foreach (string line in PrintTree(tree))
        {
            Console.WriteLine(line);
        }
    }

    public static TreeElement[] CollectTree(string[] lines)
    {
        List<TreeElement> tree = new List<TreeElement>();
        int lineIndex = 0;

        while (lineIndex < lines.Length && string.IsNullOrWhiteSpace(lines[lineIndex]))
        {
            lineIndex++;
        }

        if (lineIndex >= lines.Length)
        {
            return tree.ToArray();
        }

        string rootName = lines[lineIndex].Trim();
        tree.Add(new TreeElement(rootName, -1));
        lineIndex++;

        CollectBranch(lines, ref lineIndex, 0, tree);

        return tree.ToArray();
    }

    private static void CollectBranch(string[] lines, ref int lineIndex, int depth, List<TreeElement> tree)
    {
        while (lineIndex < lines.Length)
        {
            string line = lines[lineIndex].Trim();
            lineIndex++;

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line == "END")
            {
                return;
            }

            if (line.StartsWith("BEGIN ", StringComparison.Ordinal))
            {
                string name = line.Substring(6).Trim();

                if (name.Length == 0)
                {
                    continue;
                }

                tree.Add(new TreeElement(name, depth));
                CollectBranch(lines, ref lineIndex, depth + 1, tree);
                continue;
            }

            tree.Add(new TreeElement(line, depth));
        }
    }

    public static string[] PrintTree(TreeElement[] tree)
    {
        string[] result = new string[tree.Length];

        for (int i = 0; i < tree.Length; i++)
        {
            if (tree[i].Offset < 0)
            {
                result[i] = tree[i].Var;
                continue;
            }

            string prefix = "";

            for (int depth = 0; depth < tree[i].Offset; depth++)
            {
                int ancestorIndex = i - 1;

                while (ancestorIndex >= 0 && tree[ancestorIndex].Offset != depth)
                {
                    ancestorIndex--;
                }

                bool ancestorHasNextSibling = false;

                for (int j = ancestorIndex + 1; ancestorIndex >= 0 && j < tree.Length; j++)
                {
                    if (tree[j].Offset == depth)
                    {
                        ancestorHasNextSibling = true;
                        break;
                    }

                    if (tree[j].Offset < depth)
                    {
                        break;
                    }
                }

                prefix += ancestorHasNextSibling ? "│ " : "  ";
            }

            bool hasNextSibling = false;

            for (int j = i + 1; j < tree.Length; j++)
            {
                if (tree[j].Offset == tree[i].Offset)
                {
                    hasNextSibling = true;
                    break;
                }

                if (tree[j].Offset < tree[i].Offset)
                {
                    break;
                }
            }

            string marker = hasNextSibling ? "├─" : "└─";
            result[i] = prefix + marker + tree[i].Var;
        }

        return result;
    }
}

public struct TreeElement
{
    public string Var;
    public int Offset;

    public TreeElement(string var, int offset)
    {
        Var = var;
        Offset = offset;
    }
}
