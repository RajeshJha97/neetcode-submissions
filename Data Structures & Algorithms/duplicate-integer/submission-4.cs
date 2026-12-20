public class Solution {
    public bool hasDuplicate(int[] nums) {
        Dictionary<int,int>dicts=new Dictionary<int,int>();
        for(int i=0;i<nums.Length;i++)
        {
           if(!dicts.ContainsKey(nums[i]))
           {
            dicts.Add(nums[i],1);
           } 
           else
           {
            dicts[nums[i]]=dicts[nums[i]]+1;
           }
        }

        foreach(var dict in dicts)
        {
            if(dict.Value>1)
            {
                return true;
            }
        }

        return false;
    }
}