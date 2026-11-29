# 리프 노드 수 최대화 (468372)

## 상태
- 공식 폴더로 옮김. 제출본은 수정하지 않음. LocalTest 미사용.
- 트리 조건은 이해했다. 코드를 트리를 그리는 반복으로 읽어서 식과 반복 종료가 안 맞았다.

## 내가 한 질문
- 리프 수는 이해했는데 분배 노드 수는 어떻게 나온 계산인가?
- 등비수열 합 공식이 어떻게 되나?
- 결국 분배도를 구해야 하는 것인데 어떻게 되나?
- `product * 2`, `product * 3` 분기는 무엇을 하나?
- `fullNodes > distLimit`의 `continue`는 마지막인가. 다음에 `power3`에 3을 곱하면 반복을 나가나?
- 답 후보가 여러 개인데 어디서 거르나. `Math.Max(answer, product)`에서 걸러지나?
- 답은 6인데 구성되는 모형은 여럿일 수 있나?
- 문제는 이해했는데 풀이 코드가 어렵다. 경험이 적어서인가, 수학적이어서인가?
- 바깥이 2, 안쪽이 `2 * 3`인데, 3을 바깥으로 해도 되나?
- 추가로 조언할 것이 있나?

## 막혔던 지점
- 분배 노드 수는 층을 하나씩 센 등비수열 합이다. 2분기 `a`층은 `1 + 2 + … + 2^(a-1) = 2^a - 1`. 그 아래 3분기는 줄이 `2^a`개라 `2^a × (3^b - 1) / 2`. 첫 항 1, 공비 `r`, 항 `n`개의 합은 `(r^n - 1) / (r - 1)`.
- 구하는 값은 리프 수다. 분배도는 부모부터 루트까지 자식 수를 곱한 값이고 `splitLimit` 이하인지만 본다. 층을 가득 채우면 리프 수와 분배도가 같다. 일부만 나누면 갈라진다. `(3, 100)`은 리프 7, 새 리프의 분배도 9.
- `continue`는 이번 `power2`, `power3`만 건너뛴다. 안쪽 반복은 `power2 * power3`가 `splitLimit`를 넘을 때 끝난다. 안쪽이 끝나도 `power2`는 2배가 되어 `power3 = 1`부터 다시 본다.
- `Math.Max`는 탈락이 아니다. 이미 통과한 리프 수 중 큰 값을 남긴다. 탈락은 반복 조건, `fullNodes > distLimit`, 마지막 층의 `product * 2` 또는 `product * 3`이 `splitLimit`를 넘는 경우다.
- `(3, 6)`에서 6이 두 번 나온 것은 같은 트리다. 리프 2개를 모두 3분기로 나누면 다음 층이 가득 찬 것과 같다. 한 줄로 깊게 잇으면 분배도가 18이라 탈락한다. 3을 위에 두면 노드가 4개라 `distLimit` 3을 넘거나 리프가 5에 그친다.
- 코드가 어려운 이유는 트리를 만들지 않고 `2^a × 3^b`만 돌려 보기 때문이다. 반복 한 바퀴가 트리 하나다.
- 반복의 안팎만 바꾸면 같은 쌍을 다른 순서로 보므로 답은 같다. `fullNodes` 식은 2가 위인 트리다. 3을 위로 올리면 리프 6에 노드가 4개라 `(3, 6)`의 답 6을 놓친다.

## 핵심 패턴
2분기 층을 위에 가득 쌓고, 3분기 층을 그 아래 가득 쌓은 뒤, 마지막 층만 2 또는 3으로 일부 나눈다. 같은 깊이의 분배 노드는 자식 수가 같다. `distLimit`이 10억이라 노드를 하나씩 붙이지 않는다.

```csharp
long answer = 1;

for (long power2 = 1; power2 <= splitLimit; power2 *= 2)
{
    for (long power3 = 1; power2 * power3 <= splitLimit; power3 *= 3)
    {
        long product = power2 * power3;
        long fullNodes = (power2 - 1) + power2 * (power3 - 1) / 2;
        if (fullNodes > distLimit)
            continue;

        answer = Math.Max(answer, product);
        long remain = distLimit - fullNodes;

        if (product * 2 <= splitLimit)
        {
            long expanded = Math.Min(product, remain);
            answer = Math.Max(answer, product + expanded);
        }

        if (product * 3 <= splitLimit)
        {
            long expanded = Math.Min(product, remain);
            answer = Math.Max(answer, product + 2 * expanded);
        }
    }
}
```

2분기 하나 아래 3분기가 두 개면 리프 `2 × 3 = 6`, 노드 `(2 - 1) + 2 × (3 - 1) / 2 = 3`. 이 그림과 식이 같으면 맞다.

마지막 2분기는 리프 하나당 +1, 3분기는 +2. `(3, 100)`에서 `product = 3`, `remain = 2`이면 2분기는 5, 3분기는 `3 + 4 = 7`.

## 복잡도
| | |
|---|---|
| 시간 | `O(log splitLimit × log splitLimit)`. 2의 지수 약 30, 3의 지수 약 19 |
| 공간 | `O(1)` |

## 다음에 볼 것
- 계산은 `long`, 반환만 `int`. 곱이 10억을 넘는다.
- `answer` 시작값은 1. 분배 노드 0개면 루트의 자식 하나가 리프.
- 마지막 층의 2와 3은 따로 계산한다. 같은 깊이에 섞지 않는다.
- 가득 채운 층은 리프 수와 분배도가 같다. 일부만 나누면 새 리프의 분배도만 검사하고, 답에는 늘어난 리프 수를 넣는다.
- 검산: `(3, 6)`은 6, `(0, 10)`은 1, `(3, 100)`은 7, `(5, 16)`은 9. `(5, 16)`은 3분기 아래 리프 3개를 모두 다시 3분기로 나눈 것. 노드 4, 리프 9.

## 변수
- `power2`, `power3`: 가득 채운 2분기·3분기 층의 곱. 그때의 리프 수이자 분배도
- `product`: `power2 * power3`
- `fullNodes`: 그 층을 만드는 분배 노드 수
- `remain`: 마지막 층을 일부만 나눌 때 남은 분배 노드
- `expanded`: 실제로 나누는 리프 수. `product`와 `remain` 중 작은 값
- `answer`: 지금까지 본 트리 중 가장 큰 리프 수
