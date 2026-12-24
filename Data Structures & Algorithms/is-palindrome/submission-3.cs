public class Solution {
    public bool IsPalindrome(string s) {
        if (s == null) return false;

        var sb = new StringBuilder();

        foreach(var c in s){
            if (char.IsLetterOrDigit(c)){
                sb.Append(char.ToLower(c));
            }
        }

        var newStr = sb.ToString();

        return newStr == new string(newStr.Reverse().ToArray());
    }
}
