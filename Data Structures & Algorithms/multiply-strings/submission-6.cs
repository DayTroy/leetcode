public class Solution {
    public string Multiply(string num1, string num2) {
        List<int> result = new(new int[num1.Length + num2.Length]);

        for (int i = num1.Length - 1; i >= 0; i--) {
            for (int j = num2.Length - 1; j >= 0; j--) {
                int n1 = num1[i] - '0';
                int n2 = num2[j] - '0';

                int sum = n1 * n2 + result[i + j + 1];

                result[i + j + 1] = sum % 10;
                result[i + j] += sum / 10;
            }
        }
        while (result[0] == 0 && result.Count > 1) {
            result.RemoveAt(0);
        }

        return string.Join("", result);
    }
}
