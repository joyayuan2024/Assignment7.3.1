//  You are given the root of a binary search tree (BST) and an integer val.
//Find the node in the BST that the node's value equals val and
//return the subtree rooted with that node. If such a node does not exist, return null.

using System;

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;

    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}

public class Solution
{
    public TreeNode SearchBST(TreeNode root, int val)
    {
        // Base case: empty tree or node found
        if (root == null || root.val == val)
            return root;

        // Since it's a BST, we can skip half the tree
        if (val < root.val)
            return SearchBST(root.left, val);
        else
            return SearchBST(root.right, val);
    }
}

class Program
{
    static void Main()
    {
        /*
               4
             /   \
            2     7
           / \
          1   3
        */

        TreeNode root = new TreeNode(4,
                            new TreeNode(2,
                                new TreeNode(1),
                                new TreeNode(3)),
                            new TreeNode(7));

        Solution sol = new Solution();

        int searchVal = 2;
        TreeNode result = sol.SearchBST(root, searchVal);

        if (result != null)
            Console.WriteLine($"Found node with value {result.val}");
        else
            Console.WriteLine("Value not found in BST.");
    }
}
