public class Solution {

    public string Encode(IList<string> strs) {
        if (strs == null || strs.Count == 0) return string.Empty;
        
        var sb = new StringBuilder();

        foreach(var s in strs){
            sb.Append(s.Length).Append(",");
        }
        sb.Append("#");

        foreach(var s in strs){
            sb.Append(s);
        }
        return sb.ToString();
    }

    public List<string> Decode(string s) {
        if (s.Length == 0) return new List<string>();

        var i =0;
        var sizes = new List<int>();
        var res = new List<string>();
        while(s[i] != '#'){
            int j = i;
            while (s[j] != ','){
                j++;
            }
            sizes.Add(int.Parse(s.Substring(i, j-i)));
            i = j+1;
        }
        i++;
        
        foreach(var sz in sizes){
            res.Add(s.Substring(i, sz));
            i += sz;
        }

        return res;
   }
}
