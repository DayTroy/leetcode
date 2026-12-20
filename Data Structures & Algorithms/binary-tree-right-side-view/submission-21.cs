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
    public List<int> RightSideView(TreeNode root) {
        List<int> res = new();
        DFS(root, res, res.Count);
        return res;
    }

    public void DFS(TreeNode node, List<int> res, int height) {
        if (node == null) return;

        if (height == res.Count) {
            res.Add(node.val);
        }

        DFS(node.right, res, height + 1);
        DFS(node.left, res, height + 1);
    }
}
