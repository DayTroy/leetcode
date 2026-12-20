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
    public List<List<int>> LevelOrder(TreeNode root) {
        List<List<int>> res = new();
        DFS(root, res, 0);
        return res;
    }

    public void DFS(TreeNode node, List<List<int>> res, int height) {
        if (node == null) return;

        if (res.Count == height) {
            res.Add(new List<int>());
        }
        res[height].Add(node.val);
        DFS(node.left, res, height + 1);
        DFS(node.right, res, height + 1);
    }
}
