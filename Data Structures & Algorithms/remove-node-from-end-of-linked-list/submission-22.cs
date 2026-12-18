/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        List<ListNode> nodes = new();

        ListNode curr = head;
        while (curr != null) {
            nodes.Add(curr);
            curr = curr.next;
        }
        
        int removeIndex = nodes.Count - n;
        if (removeIndex == 0) return head.next;

        nodes[removeIndex - 1].next = nodes[removeIndex].next;
        nodes[removeIndex].next = null;
        return nodes[0];
    }
}