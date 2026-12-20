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
    public int KthSmallest(TreeNode root, int k) {
        return DFS(root, ref k);
    }

    public int DFS(TreeNode node, ref int k) {
        if (node == null) return -1;

        int left = DFS(node.left, ref k);
        if (left != -1) return left;

        k--;
        if (k == 0) return node.val;
        
        return DFS(node.right, ref k);
    }
}
