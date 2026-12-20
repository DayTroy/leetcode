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
    public int GoodNodes(TreeNode root) {
        return DFS(root, 0, int.MinValue);;
    }

    public int DFS(TreeNode node, int res, int maxValue) {
        if (node == null) return 0;

        if (node.val >= maxValue) {
            res = 1;
            maxValue = node.val;
        } else {
            res = 0;
        }

        res += DFS(node.left, res, maxValue);
        res += DFS(node.right, res, maxValue);
        return res;
    }
}
