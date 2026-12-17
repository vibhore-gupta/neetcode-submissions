public class Solution {

    public string Encode(IList<string> strs) {
        if (strs == null || strs.Count == 0) return string.Empty;
        
        var sb = new StringBuilder();

        foreach (var s in strs){
            sb.Append(s.Length).Append("#").Append(s);
        }

        return sb.ToString();
    }

    public List<string> Decode(string s) {
        if (s.Length == 0) return new List<string>();

        var i =0;

        var res = new List<string>();

        while (i < s.Length) {
            int j = i;
            while (s[j] != '#'){                
                j++;
            }
            var size = int.Parse(s.Substring(i, j -i));           

            i = j + 1;
            j = i + size;
            res.Add(s.Substring(i, size));
            i = j;
        }

        return res;
   }
}
