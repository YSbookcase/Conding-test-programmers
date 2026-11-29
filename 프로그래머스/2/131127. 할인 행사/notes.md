# 할인 행사 (131127)

## 상태
- 제출 완료. 정확성 100, 합계 100. 메모리 56.4 MB, 시간 18.30 ms
- 제출 파일: `프로그래머스/2/131127. 할인 행사/할인 행사.cs`
- 연습문제. 길이 10 슬라이딩 윈도우 + 빈도 맵 비교

## 내가 한 질문
- 딕셔너리 int 초기값이 있는 건가. `TryGetValue`로 `out int count` 후 바로 쓰네
- 처음 10개 넣고 `IsMatch`, 슬라이딩하며 또 `IsMatch`인 구성이다. `IsMatch`는 want 각각 값 매칭이 틀리면 false인가. 전체 코드에 `IsMatch`가 필요하겠다
- 전체 코드는
- 추가로 검토할 부분과 학습 요소는
- 추가 학습 요소의 개념과 관련 코드도 메모에 넣어 달라

## 막혔던 지점
- `number` 합과 회원 기간이 둘 다 10이라, 연속 10일 구간의 상품 개수가 `want`/`number`와 같으면 등록 가능일이다.
- `Dictionary`에 “없으면 0”이 저장된 것은 아니다. `TryGetValue`가 키 없을 때 `out`에 `default(int)`인 0을 넣는다. 그래서 `count + 1`이 첫 등장에 1이 된다. `countByItem[item]++`만 쓰면 키 없을 때 예외다.
- `IsMatch`는 `needByItem`의 각 키에 대해 구간 개수가 같은지 본다. 합이 10으로 같아서, 필요 상품만 전부 맞으면 구간에 다른 상품이 끼일 수 없다.
- 구간에서 뺀 개수가 0이면 `Remove`하는 편이 맵이 깨끗하다. 시작 가능 일수는 `discount.Length - 10 + 1`이다.

## 문제 한 줄
`want`/`number`가 연속 10일 `discount`와 개수까지 일치하는 시작일의 개수. 없으면 0. `discount` 길이 최대 10만.

## 핵심 패턴
```text
need 맵 구성
첫 10일 count 맵
IsMatch면 +1
이후 한 칸씩: 앞 상품 -1, 새 상품 +1, IsMatch면 +1
```

```csharp
countByItem.TryGetValue(item, out int count);
countByItem[item] = count + 1;
```

```csharp
bool IsMatch(Dictionary<string, int> needByItem, Dictionary<string, int> countByItem)
{
    foreach (KeyValuePair<string, int> pair in needByItem)
    {
        if (!countByItem.TryGetValue(pair.Key, out int count))
            return false;
        if (count != pair.Value)
            return false;
    }
    return true;
}
```

| 예 | result |
|---|---|
| 예제 1 | 3 |
| 예제 2 사과 10 필요, 바나나만 10일 | 0 |

## 추가 학습

### 1. 슬라이딩 윈도우 (고정 길이)

개념: 길이 `L`인 구간을 한 칸씩 밀 때, 안을 다시 세지 않고 **빠지는 원소·들어오는 원소만** 갱신한다. 이 문제의 `L = 10`이다.

제출본과 같은 뼈대:

```csharp
// 첫 윈도우
for (int index = 0; index < 10; index++)
    Add(countByItem, discount[index]);

for (int index = 10; index < discount.Length; index++)
{
    Remove(countByItem, discount[index - 10]);
    Add(countByItem, discount[index]);
    // 여기서 조건 검사
}
```

구간마다 10개를 새로 세는 코드와 비교하면, 일수 `N`일 때 `O(10N)` vs 슬라이딩 `O(N)`에 가깝다(맵 연산·`IsMatch`의 want 길이 포함).

### 2. 빈도 맵 비교

개념: “구성이 같은지”를 정렬 대신 **개수 딕셔너리**로 본다. 아나그램, 의상 조합 카운트와 같은 계열이다.

두 문자열이 아나그램인지:

```csharp
bool IsAnagram(string left, string right)
{
    if (left.Length != right.Length)
        return false;

    Dictionary<char, int> countByChar = new Dictionary<char, int>();
    foreach (char letter in left)
    {
        countByChar.TryGetValue(letter, out int count);
        countByChar[letter] = count + 1;
    }

    foreach (char letter in right)
    {
        if (!countByChar.TryGetValue(letter, out int count) || count == 0)
            return false;
        countByChar[letter] = count - 1;
    }

    return true;
}
```

이 문제의 `IsMatch`는 “필요 맵 ⊆ 구간 맵이고 수량이 같다”는 같은 아이디어다.

### 3. TryGetValue

개념: 키 존재와 값을 한 번에 꺼낸다. 없으면 `false`이고 `out`은 해당 타입의 기본값(`int` → 0).

```csharp
// 증가
countByItem.TryGetValue(item, out int count);
countByItem[item] = count + 1;

// ContainsKey로 쓴 동일 로직
if (!countByItem.ContainsKey(item))
    countByItem[item] = 1;
else
    countByItem[item]++;
```

주차 요금의 `totalTimeByCar.TryGetValue(car, out int total)`도 같은 패턴이다.

### 4. 투 포인터 (가변 길이 윈도우)

개념: 길이가 고정이 아닐 때 `left`·`right`를 옮기며 구간을 유지한다. 예: 합이 `target` 이상이 되는 **가장 짧은** 연속 구간 길이.

```csharp
int MinLengthSumAtLeast(int[] values, int target)
{
    int left = 0;
    long sum = 0;
    int minLength = int.MaxValue;

    for (int right = 0; right < values.Length; right++)
    {
        sum += values[right];

        while (sum >= target && left <= right)
        {
            minLength = Math.Min(minLength, right - left + 1);
            sum -= values[left];
            left++;
        }
    }

    return minLength == int.MaxValue ? 0 : minLength;
}
```

고정 길이 슬라이딩은 `right`만 증가하고 `left = right - L + 1`로 따라가는 특수한 투 포인터로 볼 수 있다. 이 문제는 길이가 10으로 고정이라 슬라이딩이 더 직접적이다.

| 기법 | 이 문제에서 | 확장 |
|---|---|---|
| 슬라이딩(고정) | 연속 10일 | 제출본 |
| 빈도 맵 | `need` vs `count` | 아나그램 |
| TryGetValue | 개수 +1 | 누적 맵 |
| 투 포인터(가변) | 직접 쓰진 않음 | 합·개수 조건 최단/최장 구간 |

## 다음에 볼 것
- 두 큐 합 같게 만들기의 구간합 시각과, 여기서의 고정 윈도우를 같이 보면 “구간을 밀며 상태 유지”로 묶인다.
- 제출본의 `needByItem`은 원하는 수량, `countByItem`은 현재 10일 구간의 수량이다.
