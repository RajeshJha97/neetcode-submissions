public class Solution {
    public bool IsAnagram(string s, string t) {

        if(s.Length!=t.Length)
        {
            return false;
        }

        Dictionary<char,int>sds=new Dictionary<char,int>();
        Dictionary<char,int>tds=new Dictionary<char,int>();

        for(int i=0;i<s.Length;i++)
        {
            if(!sds.ContainsKey(s[i]))
            {
                sds.Add(s[i],1);
            }
            else
            {
                sds[s[i]]=sds[s[i]]+1;
            }
            if(!tds.ContainsKey(t[i]))
            {
                tds.Add(t[i],1);
            }
            else
            {
                tds[t[i]]=tds[t[i]]+1;
            }
        }

        foreach(var sd in sds)
        {
            if(!tds.ContainsKey(sd.Key) || sd.Value !=tds[sd.Key])
            {
                return false;
            }
        }

        return true;

    }
}
