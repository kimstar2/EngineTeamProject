# 게임 저장과 이어하기

타이틀에서 **새 게임**을 누르면 저장 파일과 백업이 모두 없을 때는 바로 시작한다. 둘 중 하나라도 있으면 확인창이 열린다. **예**를 누르면 빈 진행도로 시작하고, **아니오**를 누르면 기존 저장 파일을 보존하고 타이틀 메뉴로 돌아간다.

**이어하기**는 현재 버전으로 읽을 수 있는 저장 파일이나 백업이 있을 때만 활성화된다. 저장 슬롯은 `Application.persistentDataPath/game-save.json`이다. 본편 씬의 `GameBootstrap`에서 **Enable Saving**을 켰으며, 이 씬을 에디터에서 직접 실행해도 저장 파일을 읽는다.

## 언제, 무엇을 기록하는가

비밀번호 잠금이 풀리거나, 금고가 열리거나, 비로 우물을 끝까지 채우거나, 케이트에게 안경을 돌려주면 저장한다. 같은 프레임의 보상 처리를 마치고 저장하며, 진행 중인 지연 연출이 있으면 퍼즐 저장을 연출 끝까지 미룬다. 게임이 정상 종료되거나 전원 메뉴에서 타이틀로 돌아갈 때는 그 시점의 진행도를 저장한다. Unity에서 플레이 모드를 종료하는 것도 정상 종료에 포함된다. 새 게임의 첫 기록은 첫 퍼즐 완료 또는 플레이 종료 시점에 만든다.

Unity에서 플레이 모드를 종료한 뒤 **Tools → 게임 데이터 → 저장 데이터 초기화**를 선택하면 확인 후 현재 게임의 JSON과 백업을 함께 삭제한다. Windows에서 이 프로젝트의 저장 폴더는 `%USERPROFILE%\AppData\LocalLow\DefaultCompany\EngineTeamProject`이다.

| 소유자 | 저장 내용과 복원 방식 |
| --- | --- |
| `FileEntryState` | 풀린 잠금과 폴더에 추가된 항목을 에셋 GUID로 저장한다. 불러올 때 현재 버전의 폴더 기본 구성 위에 획득 항목을 더한다. |
| `WorldMap`, `MapManager` | 캐릭터가 처음 생성된 맵, 현재 맵, 맵 기준 좌표를 저장한다. 조사 대상의 활성화 여부, 일회성 조사 사용 여부, 변경된 NPC 대사, 열린 금고와 우물 수위도 복원한다. 창을 닫은 맵의 상태도 남는다. |
| `DesktopSave` | 열린 창, 화면 위치·크기, 앞뒤 순서, 최소화 상태, 작업 표시줄 순서를 저장한다. 맵 창이 보여주는 영역과 서로 연결된 길도 기록한다. |
| 각 앱 | 메모장 내용·글자 크기, 탐색기 폴더 경로, 메일의 폴더·편지, 대화의 현재 문장, 비밀번호 입력 중인 값, 금고 다이얼 숫자를 기록한다. 대화 복원은 이미 표시된 문장의 시작 이벤트를 다시 호출하지 않는다. |
| `GameSaveFile` | Unity `JsonUtility`로 직렬화하고 `System.IO`로 UTF-8 임시 파일을 작성한다. 쓰기가 끝나면 본 파일을 교체하고 직전 사본을 `game-save.json.bak`에 보관한다. 본 파일의 JSON이 손상되면 백업을 읽는다. |

불러올 때는 **파일 진행도 → 바탕화면 기본 아이콘 → 기능별 상태와 월드·캐릭터 → 창과 입력 상태 → 지도 연결** 순서로 적용한다. 에셋 이름이나 실행할 때마다 달라지는 인스턴스 번호 대신 Unity 에셋의 `.meta` GUID를 사용한다. 빌드 시 `SaveCatalogBuildProcessor`가 씬의 의존 에셋 목록을 포함시키므로 플레이어에서도 같은 식별자를 해석할 수 있다.

## 새 기능을 추가할 때

새 퍼즐이 대화로 끝나면 완료 시 발행하는 `MessageEventSO`의 **Completes Puzzle**을 켠다. 코드로 끝나는 퍼즐은 보상을 반영한 뒤 `GameSaveSession.RequestPuzzleSave()`를 호출한다.

**새 파일·지도·메모**를 기존 `ProgramEntry` 에셋으로 추가하고 기존 파일 지급·잠금 해제 경로를 사용하면 저장에 포함된다. 본편 씬 또는 그 씬이 사용하는 에셋에서 새 에셋을 참조한다. 에셋을 이동하거나 이름을 바꿀 때는 `.meta`도 함께 이동한다.

**새 퀘스트처럼 창을 닫아도 남는 상태**는 상태를 소유한 컴포넌트에 `IGameSaveFeature`를 구현하고 본편 씬의 `GameBootstrap → Save Features`에 연결한다. 아래 예제에서 `stage`는 퀘스트 로직이 진행할 때 갱신하는 값이다.

```csharp
using System;
using Members.KJY.Scripts.Core.Saving;
using UnityEngine;

public sealed class ObservatoryQuest : MonoBehaviour, IGameSaveFeature
{
    [Serializable] private sealed class Progress { public int stage; }
    private const string SaveKey = "quests.observatory";
    private int stage;

    public void Capture(GameSaveData save) =>
        save.WriteSection(SaveKey, new Progress { stage = stage });

    public void Restore(GameSaveData save)
    {
        var saved = save.ReadSection<Progress>(SaveKey);
        if (saved != null) stage = saved.stage;
    }
}
```

**새 앱의 창마다 달라지는 상태**는 해당 `ProgramFunc`에 `IWindowSaveFeature`를 구현한다. `CaptureWindow`와 `RestoreWindow`에서 그 창의 `SavedWindow.WriteSection`과 `ReadSection`을 사용한다. 여러 창을 열어도 각각 자기 상태를 복원한다. `FuncMail`의 `mail.view`가 실제 사례다. 런타임에만 만들어지고 콜백을 가진 특수 창은 `RuntimeWindowSave`에 원본 대상과 복원 경로를 정의한다.

**새 맵의 조사 대상**은 `WorldMap → Saved Objects`에 해당 오브젝트와 맵 안에서 고유한 고정 ID를 추가한다. 이 목록에 등록한 대상은 비활성 상태에서도 저장된다. 새로운 종류의 퍼즐이 별도 상태를 갖는다면 `MapSaveBinding`에 그 값을 수집·적용하는 코드를 추가한다.

새 기능의 키가 이전 저장 파일에 없으면 `ReadSection`은 `null`을 반환한다. 이때 기능 자체의 초기값을 사용한다. 한 번 배포한 섹션 키와 맵 오브젝트 ID는 유지한다. 기존 값의 의미나 타입을 변경할 때는 해당 기능의 이전 데이터 변환을 추가한다. 파일의 `version`이 현재 구현보다 높으면 이어하기에서 그 파일을 열지 않는다.

## 확인 방법

1. 새 게임에서 파일을 얻고 지도 창을 두 개 연다. 캐릭터를 다른 맵으로 옮긴 후 지도 창 하나를 이동하고 메모장을 최소화한다.
2. 전원 메뉴로 타이틀에 돌아가 **이어하기**를 선택한다. 파일 목록, 캐릭터의 맵과 위치, 지도 창 배치, 최소화된 메모장을 확인한다.
3. 새 기능을 붙일 때는 기능 추가 전의 세이브로 시작해 기본 상태를 확인한다. 값을 변경하고 다시 이어서 변경한 값이 복원되는지도 확인한다.

Unity Test Runner의 EditMode에서 `GameSaveFileTests`를 실행하면 별도 임시 폴더에서 JSON 왕복, 백업 복구, 미래 버전 보호를 검사한다.
