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
    public Dictionary<int, int> InOrder = new();
    public int pre_idx;
    public TreeNode BuildTree(int[] preorder, int[] inorder) {
        for (int i = 0; i < inorder.Length; i++) {
            InOrder[inorder[i]] = i;
        }
        return DFS(preorder, 0, inorder.Length - 1);
    }

    public TreeNode DFS(int[] preorder, int left, int right) {
        if (left > right) return null;

        int rootVal = preorder[pre_idx++];
        TreeNode node = new(rootVal);
        int m = InOrder[rootVal];

        node.left = DFS(preorder, left, m - 1);
        node.right = DFS(preorder, m + 1, right);

        return node;
    }
}
