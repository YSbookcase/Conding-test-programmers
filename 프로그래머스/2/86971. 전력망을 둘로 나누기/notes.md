# 전력망을 둘로 나누기 (86971)

## 상태
- 제출 완료. 정확성 100, 합계 100. 메모리 46.4 MB, 시간 1.69 ms
- 제출 파일: `프로그래머스/2/86971. 전력망을 둘로 나누기/전력망을 둘로 나누기.cs`
- 완전탐색. 전선마다 BFS로 한쪽 크기를 세는 방식으로 제출
- 서브트리 DFS `O(n)` 풀이는 아래에 대안으로 둠

## 내가 한 질문
- 다중 연결이 있어서 2덩어리로 나뉘지 못하는 경우는 없나
- 모든 연결을 끊어 가며 count해야 하나. 0이 나오면 멈춰도 될 것 같다
- 전체 코드는
- 그래프에 노드를 맵핑하는 것인가. 양방향인가
- 개선할 부분이 있을까
- 더 개선된 방법으로 전체 코드를 작성한다면
- 재귀가 들어간다. 예시가 있나. 이해가 안 된다
- 최솟값이 되었다가 다시 상승할 때 그만두는가. 아니면 올라오며 모두 보고 그중 최소를 담나
- 처음 노드(루트)를 어디로 잡아도 결과가 같은가
- 두 방법은 DFS나 BFS, 깊이·너비 우선 탐색을 쓰는가
- 너비 우선·깊이 우선의 풀네임은
- 메모 정리해 달라

## 막혔던 지점
- 입력이 트리라 전선은 `n-1`개이고 사이클이 없다. 전선 하나를 끊으면 항상 정확히 두 덩어리다. 다중 경로가 있으면 트리가 아니고, 그런 입력은 없다.
- 한쪽 크기 `count`만 알면 다른 쪽은 `n - count`, 차이는 `|n - 2 * count|`다.
- 전선마다 차이를 보는 것이 기본이다. 차이가 **0**이면 더 작을 수 없어 즉시 반환해도 된다. 1 같은 중간 값에서 멈추면 안 된다.
- `graph[a].Add(b); graph[b].Add(a);`는 무방향 전선을 양쪽에 넣는 것이다. 한쪽만 넣으면 BFS가 반대편으로 못 간다.
- 제출본의 `node == blocked && next == start`는 `start` 쪽 BFS에서는 사실상 안 나온다. `node == start && next == blocked`만 있어도 된다.
- DFS 서브트리 방식은 차이가 커졌다고 중단하지 않는다. 트리 전체를 한 번 순회하며 부모–자식 전선마다 차이를 갱신하고, 그중 최솟값이 `minDiff`에 남는다. 루트는 1이든 다른 노드든 답은 같다.

## 문제 한 줄
트리인 전력망에서 전선 하나를 끊어 두 쪽 송전탑 수 차이의 절댓값을 최소로 한다. `n`은 2 이상 100 이하.

## 핵심 패턴 (제출: 전선마다 BFS)
```text
양방향 그래프를 만든다
각 전선 [a, b]에 대해
  a에서 b로 가는 간선만 막고 한쪽 개수 count
  차이 |n - 2*count|의 최솟값
0이면 바로 반환
```

```csharp
int count = CountNodes(graph, n, cutA, cutB);
int diff = Math.Abs(n - 2 * count);
```

| n | 끊는 예 | 결과 |
|---|---|---|
| 9 | 4-7 → 6과 3 | 3 |
| 4 | 2-3 → 2와 2 | 0 |
| 7 | 3-7 → 4와 3 | 1 |

## 대안별 구현 비교

답은 같다. 제출본은 전선마다 BFS라 `O(n²)`이고, 서브트리 DFS는 한 번 순회라 `O(n)`이다. `n ≤ 100`이라 제출본으로도 충분하다.

| 방법 | 탐색 | 복잡도 | 메모 |
|---|---|---|---|
| A. 전선마다 끊기 | BFS(큐)로 한쪽 세기. DFS로 세도 됨 | `O(n²)` | 제출본 |
| B. 서브트리 크기 | DFS(재귀) | `O(n)` | 자식에서 돌아올 때 차이 갱신 |

BFS = Breadth-First Search(너비 우선 탐색). DFS = Depth-First Search(깊이 우선 탐색).

### B. 서브트리 DFS

`CountSubtree(node, parent)`는 부모를 제외한 아래 크기. 자식 `childCount`가 곧 `parent-node` 전선을 끊은 한쪽 개수다.

예제 2 (`1-2-3-4`, 루트 1):

```text
CountSubtree(4) → 1   간선 3-4 끊으면 차이 |4-2×1|=2
CountSubtree(3) → 2   간선 2-3 끊으면 차이 0
CountSubtree(2) → 3   간선 1-2 끊으면 차이 2
```

```csharp
public class Solution
{
    List<int>[] graph;
    int minDiff;

    public int solution(int n, int[,] wires)
    {
        graph = new List<int>[n + 1];
        for (int node = 1; node <= n; node++)
            graph[node] = new List<int>();

        int wireCount = wires.GetLength(0);
        for (int index = 0; index < wireCount; index++)
        {
            int a = wires[index, 0];
            int b = wires[index, 1];
            graph[a].Add(b);
            graph[b].Add(a);
        }

        minDiff = n;
        CountSubtree(1, 0, n);
        return minDiff;
    }

    int CountSubtree(int node, int parent, int n)
    {
        int count = 1;

        foreach (int next in graph[node])
        {
            if (next == parent)
                continue;

            int childCount = CountSubtree(next, node, n);
            int diff = Math.Abs(n - 2 * childCount);
            minDiff = Math.Min(minDiff, diff);
            count += childCount;
        }

        return count;
    }
}
```

## 다음에 볼 것
- 트리를 둘로 나누는 문제는 “끊은 간선의 한쪽 = 서브트리 크기”로 보면 BFS를 반복하지 않아도 된다.
- 제출본의 `cutA`/`cutB`는 끊을 전선 양끝, `blocked`는 BFS에서 넘어가지 않을 이웃이다.
