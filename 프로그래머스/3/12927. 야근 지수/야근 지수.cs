using System;
using System.Collections.Generic;

public class Solution {
    public long solution(int n, int[] works) {
        
        PriorityQueue<int, int> remaingingWorks = new PriorityQueue<int, int>();
        foreach (int work in works)
        {
            remaingingWorks.Enqueue(work, -work);
        }

        while (n > 0 && remaingingWorks.Count > 0)
        {
            int work = remaingingWorks.Dequeue();
            if (work == 0)
            {
                break;
            }

            remaingingWorks.Enqueue(work - 1, -(work - 1));
            n--;
        }

        long fatigue = 0;
        while (remaingingWorks.Count > 0)
        {
            long work = remaingingWorks.Dequeue();
            fatigue += work * work;
        }

        return fatigue;
    
    }
}