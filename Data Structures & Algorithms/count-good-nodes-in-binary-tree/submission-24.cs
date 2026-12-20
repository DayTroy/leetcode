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
    public int goodNodes = 0;
    public int GoodNodes(TreeNode root) {
        DFS(root, int.MinValue);
        return goodNodes;
    }

    public void DFS(TreeNode node, int maxValue) {
        if (node == null) return;

        if (node.val >= maxValue) {
            goodNodes++;
            maxValue = node.val;
        }

        DFS(node.left, maxValue);
        DFS(node.right, maxValue);
    }
}
