using System;

public class Solution {
    public int solution(int[,] cost, int[,] hint) {
        
        int stageCount = cost.GetLength(0);
        int bundleCount = hint.GetLength(0);
        int hintColumnCount = hint.GetLength(1);
        int answer = int.MaxValue;
        for (int mask = 0; mask < (1 << bundleCount); mask++)
        {
            int[] ticketCount = new int[stageCount + 1];
            int totalCost = 0;
            for (int stage = 0; stage < bundleCount; stage++)
            {
                if ((mask & (1 << stage)) == 0)
                    continue;
                totalCost += hint[stage, 0];
                for (int index = 1; index < hintColumnCount; index++)
                {
                    int ticket = hint[stage, index];
                    if (ticket == 0)
                        continue;
                    ticketCount[ticket]++;
                }
            }
            for (int stage = 1; stage <= stageCount; stage++)
            {
                int usedCount = Math.Min(ticketCount[stage], stageCount - 1);
                totalCost += cost[stage - 1, usedCount];
            }
            answer = Math.Min(answer, totalCost);
        }
        return answer;
    }
}