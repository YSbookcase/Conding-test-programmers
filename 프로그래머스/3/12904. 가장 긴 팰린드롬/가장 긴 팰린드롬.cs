using System;

public class Solution {
    public int solution(string s) {
        
        int maxLength = 1;
        for(int center = 0; center < s.Length; center++)
        {
            maxLength = Math.Max(maxLength, GetPalidromeLength(s, center, center));
            maxLength = Math.Max(maxLength, GetPalidromeLength(s, center, center + 1));
        }
        return maxLength;
    }
    
    int GetPalidromeLength(string s, int left, int right)
    {
        while(left >= 0 && right < s.Length && s[left] == s[right])
        {
            left--;
            right++;
        }
        return right - left - 1;
    }
}