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
    public TreeNode BuildTree(int[] preorder, int[] inorder) {
        for (int i = 0; i < inorder.Length; i++) {
            InOrder[inorder[i]] = i;
        }
        return DFS(preorder, inorder);
    }

    public TreeNode DFS(int[] preorder, int[] inorder) {
        if (preorder.Length == 0 || inorder.Length == 0) return null;

        int rootVal = preorder[0];
        int pre_idx = InOrder[preorder[0]];
        pre_idx++;
        TreeNode node = new(rootVal);

        node.left = BuildTree(preorder[1..pre_idx], inorder[0..pre_idx]);
        node.right = BuildTree(preorder[pre_idx..], inorder[pre_idx..]);

        return node;
    }
}
