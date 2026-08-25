public class Solution {
    public bool IsAnagram(string s, string t) {

        if(s.Length!=t.Length) return false;

        Dictionary<char,int>sourceD=new Dictionary<char,int>();
        Dictionary<char,int>targetD=new Dictionary<char,int>();

        for(int i=0;i<s.Length;i++)
        {
            if(sourceD.ContainsKey(s[i]))
            {
                sourceD[s[i]]+=1;
            }
            else
            {
                sourceD[s[i]]=1;
            }
        }

        for(int i=0;i<t.Length;i++)
        {
            if(targetD.ContainsKey(t[i]))
            {
                targetD[t[i]]+=1;
            }
            else
            {
                targetD[t[i]]=1;
            }
        }

        foreach(var source in sourceD)
        {
            if(!targetD.ContainsKey(source.Key) ||
            (targetD[source.Key] != source.Value )
            )
            {
                return false;
            }
        }
        return true;
    }
}
