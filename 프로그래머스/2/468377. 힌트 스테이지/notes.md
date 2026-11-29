# 힌트 스테이지 (468377)

## 상태
- 공식 폴더에 둠. 제출본 `힌트 스테이지.cs`는 수정하지 않음. LocalTest 미사용.
- 경우의 수가 커 보여 구매 조합만 남긴다는 점이 오래 안 잡힘. 비트와 재귀 표기도 따로 읽어야 했다.

## 내가 한 질문
- 경우의 수가 너무 많지 않나. 여러 장 쓰는 쪽이 쌀 때도, 가격이 비싸 안 사는 쪽이 나을 때도 있지 않나?
- `int[][]`의 `Length`는 전체 개수인가?
- 프로그래머스는 `int[,]`라 바꿔야 하지 않나?
- `1 << stage`는 어떻게 동작하나?
- `ticket`은 스테이지 비용인가. 비트가 꼭 필요한가. 1번 스테이지는 무조건 사나?
- 가격을 내면 번호를 한 장씩 다 받나, 번호 하나당 그 가격으로 한 번만 사나. 20원에 힌트가 두 개인데 예제는 왜 1장씩만 쓰나?
- 이 코드가 최소 비용을 낸다는 게 믿기지 않는다.
- `ticket == 0`인 경우가 생기나?
- `mask & (1 << stage)`는 그 스테이지를 안 사면 넘기는 동작인가. 번들 수는 스테이지 수와 같나?
- 비트 없이 쓰면 더 복잡해지나?
- 재귀 전체 코드를 볼 수 있나?
- 맞닥뜨리면 손을 못 댈 것 같다. 경험으로 가능한 수준인가?
- 다른 사람 풀이 세 개를 확인해 달라.
- 추가로 조언할 것이 있나?

## 막혔던 지점
- 선택으로 보이는 것은 둘이다. 어느 번들을 살지, 힌트를 몇 장 쓸지. 두 번째는 선택이 아니다. 힌트는 자기 스테이지에서만 쓰이고, 장을 늘리면 해결 비용이 항상 작다. 가진 만큼 `n - 1`장까지 쓴다.
- 스테이지 순서는 고정이다. 순열 `15!`가 아니라 구매 여부 `2^(n-1)`이다. `n`이 16이면 32768개.
- 가격은 힌트 한 장의 값이 아니다. 한 번 내면 목록에 적힌 번호를 적힌 횟수만큼 모두 받는다. `#5, #5`는 5번 힌트 두 장이다. 예제 1이 1장씩인 이유는 산 목록에 각 번호가 한 번만 있기 때문이다.
- `ticketCount`는 장수다. 스테이지 해결 비용은 `cost[stage - 1, usedCount]`다. `hint[stage, 0]`은 번들 가격이고, 그 스테이지를 사기로 한 조합에서만 더한다. 1번 번들을 무조건 사는 줄이 아니다.
- 예제 1은 스테이지 5개, 번들 4개, 비트도 4개다. 마지막 스테이지는 번들이 없다. `continue`는 그 번들의 가격과 힌트 지급만 건너뛴다. 스테이지 해결 비용은 뒤 반복에서 낸다.
- `mask` 5(`0101`)는 1번·3번 번들만 사서 810이다. 전부 사는 `mask` 15는 840, 하나도 안 사는 `mask` 0은 880이다. 최솟값만 남기면 810이다.
- `int[][]`의 `Length`는 바깥 배열의 칸 수다. `int[,]`는 `GetLength(0)`이 행, `GetLength(1)`이 열이고 칸은 `cost[행, 열]`이다.
- `ticket == 0`은 문제 조건에서는 생기지 않는다. 힌트 번호는 2 이상이고, 예제는 한 테스트 안에서 행 길이가 같다. 0으로 채운 직사각형을 대비해 넣은 줄이라 빼도 예제 답은 같다.
- 비트는 16개 조합에 번호를 붙인 표기다. 재귀의 “산다 / 안 산다”와 같은 갈래다. 조합 수와 답은 같다.
- 다른 사람 풀이 세 개도 예제 1~4가 810, 1080, 1180, 267789로 같았다. 차이는 장수 칸을 `번호 - 1`로 두는지, 배열을 복사하는지 되돌리는지다.

## 핵심 패턴
마지막 스테이지를 뺀 각 스테이지는 번들을 사거나 안 사거나다. 사면 가격을 한 번 더하고 목록의 번호를 장수에 더한다. 스테이지 비용은 `min(장수, n - 1)`장 칸을 읽는다.

```csharp
public int solution(int[,] cost, int[,] hint)
{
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
```

`1 << 4`는 16이라 `mask`는 0부터 15까지다. 오른쪽 끝 비트가 1번 스테이지다. `mask & (1 << stage)`가 0이면 그 번들은 안 산다.

예제 1, `mask` 5. 가격 40으로 2번·3번 각 1장, 가격 20으로 5번·4번 각 1장. 해결 비용 160, 270, 130, 120, 70. 합 810.

## 대안별 구현 비교
비트와 재귀는 같은 16개 끝이다. 재귀는 구매가 문장으로 보이고, 갈래마다 장수 배열을 복사해서 코드가 길어진다. 계산량과 답은 같다.

```csharp
public class Solution
{
    int[,] cost;
    int[,] hint;
    int stageCount;
    int bundleCount;
    int answer;

    public int solution(int[,] cost, int[,] hint)
    {
        this.cost = cost;
        this.hint = hint;
        stageCount = cost.GetLength(0);
        bundleCount = hint.GetLength(0);
        answer = int.MaxValue;

        Choose(0, new int[stageCount + 1], 0);
        return answer;
    }

    void Choose(int stage, int[] ticketCount, int totalCost)
    {
        if (stage == bundleCount)
        {
            for (int index = 1; index <= stageCount; index++)
            {
                int usedCount = Math.Min(ticketCount[index], stageCount - 1);
                totalCost += cost[index - 1, usedCount];
            }

            answer = Math.Min(answer, totalCost);
            return;
        }

        Choose(stage + 1, ticketCount, totalCost);

        int[] boughtCount = (int[])ticketCount.Clone();
        for (int index = 1; index < hint.GetLength(1); index++)
        {
            int ticket = hint[stage, index];
            if (ticket == 0)
                continue;

            boughtCount[ticket]++;
        }

        Choose(stage + 1, boughtCount, totalCost + hint[stage, 0]);
    }
}
```

다른 사람 세 풀이도 이 둘 중 하나다.

- 비트 풀이는 `tickets[hint[i, j] - 1]++`라 0번 칸이 1번 스테이지다. 열 수에서 1을 뺀 값을 모든 행의 힌트 장수로 쓴다.
- 재귀 한 풀이는 배열 하나를 쓰고 돌아온 뒤 장수를 되돌린다. 힌트를 더한 다음 현재 스테이지 비용을 읽는다. 번들에 현재 스테이지 번호가 없어서 현재 장수는 그대로다.
- 다른 재귀는 사기 전에 현재 비용을 정한다. 사용 상한을 `hint.GetLength(0)`으로 두는데, 그 값은 번들 개수 `n - 1`이라 최대 장수와 같다. 안 사는 쪽도 배열을 복사만 한다.

행 뒤에 0이 있으면 세 풀이 모두 `번호 - 1`이 `-1`이 된다. 예제처럼 칸이 실제 번호이면 생기지 않는다.

## 복잡도
| | |
|---|---|
| 시간 | 구매 조합 `2^(n-1)`, `n ≤ 16`이면 32768. 조합마다 번들 목록과 스테이지 `n`을 한 번씩 본다 |
| 공간 | 비트는 장수 배열 `O(n)`. 재귀는 깊이 `n - 1`과 그 경로의 복사 배열 |

## 다음에 볼 것
- 순서를 바꾸는 문제가 아니다. 단계마다 둘 중 하나이고 단계가 15개 안팎이면 전부 시도한다.
- 가격은 한 번, 목록의 번호는 적힌 횟수만큼 장수에 더한다.
- 장수 칸을 1번 기준으로 둘지 `번호 - 1`로 둘지 한 방식으로 통일한다. 상한은 `n - 1`.
- 사는 갈래의 장수가 안 사는 갈래에 남으면 안 된다. 복사하거나 되돌린다.
- 검산: 1번·3번만 810, 전부 사면 840, 안 사면 880. 예제 3은 1180, 가격 0인 예제 4는 267789.

## 변수
- `stageCount`: 스테이지 수 `n`. `cost.GetLength(0)`
- `bundleCount`: 번들 수 `n - 1`. `hint.GetLength(0)`
- `mask`: 구매 조합 번호. 비트 하나가 스테이지 하나의 구매 여부
- `ticketCount[번호]`: 그 스테이지 힌트 장수. 1번 칸부터 사용
- `usedCount`: `min(장수, n - 1)`. `cost`에서 읽을 열
- `hint[stage, 0]`: 번들 가격. 그 뒤 칸이 힌트 번호
- `answer`: 조합들의 총액 중 최솟값
