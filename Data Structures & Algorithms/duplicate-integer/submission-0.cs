public class Solution {
    public bool hasDuplicate(int[] nums) {
        Dictionary<int,int>res=new Dictionary<int,int>();

        for(int i=0;i<nums.Length;i++)
        {
            if(res.ContainsKey(nums[i]))
            {
                return true;
            }            
            else
            {
                res[nums[i]]=1;
            }
        }
        return false;
    }
}