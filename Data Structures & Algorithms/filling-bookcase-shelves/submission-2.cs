public class Solution {
    Dictionary<(int, int), int> memo = new();
    public int MinHeightShelves(int[][] books, int shelfWidth) {
        return DP(books, shelfWidth, 0, 0, 0);
    }

    private int DP(int[][] books, int shelfWidth, int i, int currentWidth, int currentMaxHeight) {
        if (i == books.Length) return currentMaxHeight;
        if (memo.ContainsKey((i, currentWidth))) return memo[(i, currentWidth)];

        int bookThickness = books[i][0];
        int bookHeight = books[i][1];

        int newShelf = currentMaxHeight + DP(books, shelfWidth, i + 1, bookThickness, bookHeight);
        int sameShelf = int.MaxValue;
        if (currentWidth + bookThickness <= shelfWidth) {
            int updatedMaxHeight = Math.Max(currentMaxHeight, bookHeight);
            sameShelf = DP(books, shelfWidth, i + 1, currentWidth + bookThickness, updatedMaxHeight);
        }

        memo[(i, currentWidth)] = Math.Min(newShelf, sameShelf);
        return memo[(i, currentWidth)];
    }
}
