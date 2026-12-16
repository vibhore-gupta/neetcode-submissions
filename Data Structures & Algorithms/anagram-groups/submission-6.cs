public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
       var map = new Dictionary<string, List<string>>();

       foreach(var s in strs){
        var charArray = s.ToCharArray();
        Array.Sort(charArray);
        var sortedS = new string(charArray);

        if(!map.ContainsKey(sortedS)){
            map[sortedS] = new List<string>();
        }
        map[sortedS].Add(s);
       }

       return map.Values.ToList<List<string>>();
    }
}
