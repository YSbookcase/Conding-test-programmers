# 비밀 코드 해독 (388352)

## 상태
- 공식 폴더로 옮김. 제출본은 수정하지 않음. LocalTest 미사용.

## 내가 한 질문
- 입력한 정수와 시스템 응답으로 가능한 조합을 만들어 내는 건가?
- BFS로 모든 경우의 수를 보는 방식인가?
- 깊이 5까지는 BFS와 비슷하고, 첫 숫자가 1부터 `n - 5`까지 오름차순으로 가지 않나?
- 매칭할 때 이미 오름차순인 것을 이용하나?
- `chosen`은 숫자 칸이 참인지만 세는 것. 떠올리기 어렵다. `MatchesAll` 예시를 보자.
- 다른 사람 풀이 세 개를 비교해 보자.
- 추가로 조언할 것이 있나?

## 막혔던 지점
- 입력을 이어 붙여 코드를 만드는 것이 아니다. 1부터 `n`까지 5개 조합을 모두 만들고, 모든 시도의 겹친 개수가 `ans`와 같은 것만 남긴다.
- 깊이가 5인 것은 맞다. 같은 깊이끼리 한 번에 가지 않는다. 한 조합을 5개까지 채운 뒤 돌아온다. `n = 6`이면 `[1,2,3,4,5]`부터 `[1,3,4,5,6]`까지 끝난 다음에 첫 숫자가 2가 된다.
- 첫 숫자의 마지막은 `n - 4`다. 뒤에 4개가 더 있어야 한다. `n = 10`이면 첫 숫자는 6까지, 마지막 조합은 `[6,7,8,9,10]`.
- 오름차순은 조합을 한 번만 만들 때 쓴다. 매칭은 순서와 관계없다.
- `chosen[숫자]`가 포함 여부다. 시도에 적힌 숫자가 인덱스다. 후보 5개를 직접 비교해도 같은 개수다.

## 핵심 패턴
`n ≤ 30`이라 `C(30,5) = 142506`개를 모두 본다. 시도는 10번 이하.

```text
오름차순으로 5개 조합
  각 시도의 5개 중 후보에 있는 개수 == ans 이면 통과
  모든 시도를 통과한 조합 수
```

후보 `[3,4,7,9,10]`, `chosen`은 3,4,7,9,10만 참.

| 시도 | 참인 칸 | 개수 | ans |
|---|---|---|---|
| 1,2,3,4,5 | 3,4 | 2 | 2 |
| 6,7,8,9,10 | 7,9,10 | 3 | 3 |
| 3,7,8,9,10 | 3,7,9,10 | 4 | 4 |
| 2,5,7,9,10 | 7,9,10 | 3 | 3 |
| 3,4,5,6,7 | 3,4,7 | 3 | 3 |

`[1,2,3,4,5]`는 첫 시도에서 5라 `ans` 2와 달라 바로 탈락. 예제 1 결과는 3, 예제 2는 5.

## 대안별 구현 비교
세 방식 모두 오름차순 조합을 만들고 모든 시도를 통과한 개수를 센다. 한 번 호출하면 결과는 같다. 차이는 재귀인지 다섯 겹 반복인지, 검사 전에 조합을 전부 저장하는지다.

### 방법 A: 재귀, 완성 즉시 검사, `chosen`

```csharp
public class Solution
{
    int codeLength = 5;
    int[] code = new int[5];
    int answer;
    int range;
    int[,] queries;
    int[] response;

    public int solution(int n, int[,] q, int[] ans)
    {
        range = n;
        queries = q;
        response = ans;
        Pick(1, 0);
        return answer;
    }

    void Pick(int start, int picked)
    {
        if (picked == codeLength)
        {
            if (MatchesAll())
                answer++;
            return;
        }

        for (int number = start; number <= range; number++)
        {
            code[picked] = number;
            Pick(number + 1, picked + 1);
        }
    }

    bool MatchesAll()
    {
        bool[] chosen = new bool[range + 1];
        for (int i = 0; i < codeLength; i++)
            chosen[code[i]] = true;

        for (int i = 0; i < response.Length; i++)
        {
            int matchCount = 0;
            for (int j = 0; j < codeLength; j++)
            {
                if (chosen[queries[i, j]])
                    matchCount++;
            }
            if (matchCount != response[i])
                return false;
        }
        return true;
    }
}
```

### 방법 B: 다섯 겹 반복, 완성 즉시 검사

`a <= n - 4`처럼 남은 자리 수만큼 상한을 둔다. 상한 없이 `n`까지 돌려도, 5개를 못 채우는 가지는 세지 않는다.

```csharp
public class SolutionNested
{
    public int solution(int n, int[,] q, int[] ans)
    {
        int answer = 0;

        for (int a = 1; a <= n - 4; a++)
        {
            for (int b = a + 1; b <= n - 3; b++)
            {
                for (int c = b + 1; c <= n - 2; c++)
                {
                    for (int d = c + 1; d <= n - 1; d++)
                    {
                        for (int e = d + 1; e <= n; e++)
                        {
                            int[] candidate = new int[] { a, b, c, d, e };
                            if (Matches(candidate, q, ans))
                                answer++;
                        }
                    }
                }
            }
        }

        return answer;
    }

    bool Matches(int[] candidate, int[,] q, int[] ans)
    {
        for (int i = 0; i < q.GetLength(0); i++)
        {
            int matchCount = 0;
            for (int j = 0; j < 5; j++)
            {
                for (int k = 0; k < 5; k++)
                {
                    if (candidate[k] == q[i, j])
                    {
                        matchCount++;
                        break;
                    }
                }
            }
            if (matchCount != ans[i])
                return false;
        }
        return true;
    }
}
```

### 방법 C: 조합을 전부 저장한 뒤 검사

재귀는 A와 같다. `current`에 넣고 `i + 1`로 들어가며, 돌아올 때 마지막 숫자를 뺀다. 5개가 되면 목록에 복사한다. 그다음 각 코드가 모든 `ans`와 같은지 센다. 후보 5개를 `Contains`로 직접 비교한다.

필드에 목록을 두고 비우지 않으면, 같은 객체로 `solution`을 다시 부를 때 이전 조합 뒤에 이어 붙는다. 채점처럼 한 번만 호출하면 결과는 같다. `q`를 다른 배열로 복사하지 않아도 된다.

```csharp
using System.Collections.Generic;

public class SolutionStore
{
    List<int[]> codes = new List<int[]>();

    public int solution(int n, int[,] q, int[] ans)
    {
        List<int> current = new List<int>();
        Pick(current, 1, n);
        int answer = 0;
        foreach (int[] code in codes)
        {
            if (Matches(code, q, ans))
                answer++;
        }
        return answer;
    }

    void Pick(List<int> current, int start, int n)
    {
        if (current.Count == 5)
        {
            codes.Add(current.ToArray());
            return;
        }

        for (int number = start; number <= n; number++)
        {
            current.Add(number);
            Pick(current, number + 1, n);
            current.RemoveAt(current.Count - 1);
        }
    }

    bool Matches(int[] code, int[,] q, int[] ans)
    {
        for (int i = 0; i < ans.Length; i++)
        {
            int matchCount = 0;
            for (int j = 0; j < 5; j++)
            {
                for (int k = 0; k < 5; k++)
                {
                    if (code[k] == q[i, j])
                    {
                        matchCount++;
                        break;
                    }
                }
            }
            if (matchCount != ans[i])
                return false;
        }
        return true;
    }
}
```

| | A 즉시 검사 | B 다섯 겹 | C 저장 후 검사 |
|---|---|---|---|
| 조합 | 재귀, 다음 수는 `number + 1` | `a < b < c < d < e`, 상한 `n-4` … | 재귀 후 목록에 복사 |
| 포함 확인 | `chosen[숫자]` | 후보 5개와 직접 비교 | 후보 5개와 직접 비교 |
| 공간 | 조합 저장 없음 | 조합 저장 없음 | `C(n,5)`개 저장 |
| 한 번 호출 결과 | 같음 | 같음 | 같음 |

## 복잡도
| | |
|---|---|
| 시간 | `O(C(n,5) * m * 5)` `n≤30`, `m≤10` |
| 공간 | A·B는 `O(1)` 수준. C는 조합 목록 `O(C(n,5))` |

## 다음에 볼 것
- 순열로 만들면 같은 코드가 여러 번 센다. 다음 숫자는 `number + 1`.
- `chosen` 길이는 `n + 1`. 시도의 숫자에서 1을 빼지 않는다.
- 응답 0인 시도도 통과해야 한다. 그 다섯 숫자는 후보에 없어야 한다.
- 시도 결과로 숫자를 추론하지 않아도 된다.

## 변수
- `code`: 지금 만든 5개 조합
- `chosen`: 인덱스 = 숫자, 값 = 후보에 있는지
- `matchCount`: 이번 시도에서 겹친 개수
- `response`: 시스템 응답 `ans`
