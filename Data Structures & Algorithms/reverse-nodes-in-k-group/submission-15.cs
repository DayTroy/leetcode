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
    public ListNode ReverseKGroup(ListNode head, int k) {
        ListNode dummy = new ListNode(0, head);
        ListNode groupPrev = dummy;

        while (true) {
            ListNode kth = GetKthGroup(groupPrev, k);
            if (kth == null) break;
            
            ListNode curr = groupPrev.next;
            ListNode prev = kth.next;
            ListNode groupNext = kth.next;

            while (curr != groupNext) {
                ListNode next = curr.next;
                curr.next = prev;
                prev = curr;
                curr = next;
            }

            ListNode tmp = groupPrev.next;
            groupPrev.next = kth;
            groupPrev = tmp;
        }

        return dummy.next;
    }

    public ListNode GetKthGroup(ListNode node, int k) {
        ListNode curr = node;
        while (k > 0 && curr != null) {
            k--;
            curr = curr.next;
        }
        return curr;
    }
}