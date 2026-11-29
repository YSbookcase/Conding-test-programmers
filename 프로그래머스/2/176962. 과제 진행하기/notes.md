# 과제 진행하기 (176962)

## 상태
- 공식 폴더로 옮김. 제출본 `과제 진행하기.cs`는 수정하지 않음. LocalTest 미사용.

## 내가 한 질문
- 빈 시간마다 스택에 쌓인 일이 조금씩 처리되거나 다 처리될 수 있나?
- 추가로 조언할 것이 있나?

## 막혔던 지점
- 구간 전체가 스택용은 아님. 방금 시작한 과제가 그 구간 안에서 끝난 뒤에 남은 분(`spare`)만 스택에 씀.
- 그 `spare`로 맨 위 과제를 일부만 깎거나, 끝내고 다음 멈춘 과제까지 이을 수 있음.
- 방금 시작한 과제가 구간을 다 쓰면 스택은 그대로.

## 핵심 패턴
시작 시각 분 변환 후 정렬. 멈춘 과제는 스택(최근 것이 위).

```text
각 과제 i, 다음 시작까지 spare
  remain <= spare 이면 완료, spare -= remain
    spare > 0 인 동안 스택 top
      top 이 spare 안이면 완료, spare -= top
      아니면 top 남은 시간만 줄여 다시 push, 종료
  아니면 (remain - spare) 를 push
마지막 뒤에는 다음 시작이 없으니 스택을 최근 순으로 비움
```

| 예 | result |
|---|---|
| korean 11:40/30, english 12:10/20, math 12:30/40 | korean, english, math |
| music·computer·science·history | science, history, computer, music |
| aaa 12:00/20, bbb 12:10/30, ccc 12:40/10 | bbb, ccc, aaa |

## 복잡도
| | |
|---|---|
| 시간 | `O(n log n)` 정렬. 스택 push/pop 합은 `O(n)` |
| 공간 | `O(n)` 정렬 배열 + 스택 + 완료 목록 |

## 다음에 볼 것
- `remain == spare`면 끝난 것. 예제 1 `korean`(30분, 간격 30분)을 스택에 넣으면 오답.
- 멈출 때 저장값은 `remain - spare`.
- 한 구간에 멈춘 과제가 여러 개 끝날 수 있음. pop 한 번이면 예제 2의 `music`이 빠짐.
- `plans`는 시간순이 아닐 수 있어 정렬 필수. 재개 순서는 스택.

## 변수
- `spare`: 다음 과제 시작까지 남은 분
- `remain`: 지금 과제를 끝내는 데 남은 분
- `paused`: 멈춘 과제 스택 (이름, 남은 분)
- `finished`: 완료 이름 순서
