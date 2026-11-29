# k진수에서 소수 개수 구하기 (92335)

## 상태
- 제출 완료. 정확성 100, 합계 100. 메모리 48.1 MB, 시간 3.93 ms
- 제출 파일: `프로그래머스/2/92335. k진수에서 소수 개수 구하기/k진수에서 소수 개수 구하기.cs`
- 2022 KAKAO BLIND. k진수 변환 → `0`으로 분할 → 10진 소수 개수

## 내가 한 질문
- 소수 감별 함수
- 풀이 중 주의할 점
- 메모 정리해 달라

## 막혔던 지점
- 조건의 `0P0`, `P0`, `0P`, `P`는 모두 k진수 문자열을 `'0'`으로 나눈 덩어리와 같다. 가운데에 `0`이 있는 수는 토큰이 되지 않아, “자릿수에 0 없음”과 맞는다.
- `P`는 조각을 **10진수**로 읽었을 때 소수여야 한다. k진법 값으로 판별하지 않는다.
- `Split('0')`은 연속 `0`이나 끝 `0` 때문에 빈 문자열이 생긴다. `Parse` 전에 길이가 0이면 건너뛴다. `1`은 소수가 아니다.
- 같은 소수(예: `11`, `11`)도 각각 센다. `HashSet`으로 중복을 제거하면 예제 2가 틀린다.
- 진법 변환은 `n % k`를 **앞에** 붙인다. 뒤에만 이어 붙이면 자릿수 순서가 반대다.

## 문제 한 줄
`n`을 `k`진수로 바꾼 뒤, `0`으로 구분된 덩어리 중 10진 소수의 개수. `n`은 100만 이하, `k`는 3~10.

## 핵심 패턴
```text
n을 k진수 문자열로
'0'으로 Split
빈 문자열 제외
long으로 읽어 소수면 +1
```

```csharp
string converted = ConvertToBase(n, k);
foreach (string part in converted.Split('0'))
{
    if (part.Length == 0)
        continue;
    if (IsPrime(long.Parse(part)))
        primeCount++;
}
```

```csharp
bool IsPrime(long number)
{
    if (number < 2)
        return false;
    for (long divisor = 2; divisor * divisor <= number; divisor++)
    {
        if (number % divisor == 0)
            return false;
    }
    return true;
}
```

| n | k | 변환 예 | 소수 |
|---|---|---|---|
| 437674 | 3 | `211020101011` → 211,2,1,1,11 | 3개 |
| 110011 | 10 | `11`, `11` | 2개 (각각 셈) |

## 다음에 볼 것
- 카카오 구현은 조건 문장을 `Split` 한 줄로 줄이는 경우가 많다. 이 문제가 그 유형이다.
- 제출본의 `converted`는 k진수 문자열, `part`는 `0`으로 나눈 덩어리, `number`는 10진 해석값이다.
