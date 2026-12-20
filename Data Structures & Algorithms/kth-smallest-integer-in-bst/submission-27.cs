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
        List<int> nodes = new();
        DFS(root, nodes);
        return nodes[k - 1];
    }

    public void DFS(TreeNode node, List<int> nodes) {
        if (node == null) return;

        DFS(node.left, nodes);
        nodes.Add(node.val);
        DFS(node.right, nodes);
    }
}
