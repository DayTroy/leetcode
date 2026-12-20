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
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        if (root == null || p == null || q == null) return null;

        Queue<TreeNode> queue = new();
        TreeNode curr = root;
        queue.Enqueue(root);

        while (queue.Count > 0) {
            TreeNode node = queue.Dequeue();

            if (node.val < p.val && node.val < q.val) {
                curr = node.right;
                queue.Enqueue(node.right);
            } else if (node.val > p.val && node.val > q.val) {
                curr = node.left;
                queue.Enqueue(node.left);
            } else {
                return node;
            }
        }

        return curr;
    }
}
