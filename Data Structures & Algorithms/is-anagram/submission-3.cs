public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length!= t.Length){
            return false;
        }

        var sMap = new Dictionary<char, int>();
        var tMap = new Dictionary<char, int>();

        for (var i=0;i< s.Length;i++){
            if (sMap.ContainsKey(s[i])){
                sMap[s[i]] +=1;
            }
            else{
                sMap[s[i]] =1;
            }
        }

        for (var i=0;i< t.Length;i++){
            if (tMap.ContainsKey(t[i])){
                tMap[t[i]] +=1;
            }
            else{
                tMap[t[i]] =1;
            }
        }

        foreach(var kv in sMap){
            if (!tMap.ContainsKey(kv.Key) || tMap[kv.Key] != kv.Value){
                return false;
            }
        }
        return true;
    }
}
