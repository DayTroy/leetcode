/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public bool IsBalanced(TreeNode root) {
        if (DFS(root) == -1) return false;
        return true;
    }

    public int DFS(TreeNode node) {
        if (node == null) return 0;

        int left = DFS(node.left);
        if (left == -1) return -1;

        int right = DFS(node.right);
        if (right == -1) return -1;

        if (Math.Abs(right - left) > 1) return -1;

        return 1 + Math.Max(left, right);
    }
}
