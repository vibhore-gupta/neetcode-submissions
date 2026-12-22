public class Solution {
    public bool IsPalindrome(string s) {
        if (s == null) return false;

        var allowed = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var sb = new StringBuilder();

        foreach(var ch in s){
            if (allowed.Contains(ch)) {
                sb.Append(ch);
            }
        }
        var modifiedInput = sb.ToString();
        var left = 0;
        var right = modifiedInput.Length -1;
        
        while(left <= right){
            if (char.ToLowerInvariant(modifiedInput[left]) != char.ToLowerInvariant(modifiedInput[right])){
                return false;
            }
            left++;
            right--;
        }
        return true;
    }
}
