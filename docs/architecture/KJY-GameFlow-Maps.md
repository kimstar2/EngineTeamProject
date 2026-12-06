# KJY_Game_Scene의 맵과 퍼즐 진행

## 맵별 연결

| 맵 엔트리 | 월드 프리팹 | 본편에서 열리는 경로와 역할 |
| --- | --- | --- |
| `Map Entry` (Map1) | `FirstMap` | `Adventure Entry.FirstMap`으로 열린다. 플레이어, 첫 메모, 장롱, 시계가 있다. 시계를 조사하면 `ProgramOwner.Make`가 `ClockImage` 이미지 창을 연다. 같은 맵을 후반에 다시 사용한다. |
| `Map Entry2` (Map2) | `MapWorld2` | 첫 메모를 읽고 던전의 잠긴 상자(`S3_Chest`, 0929)를 열면 얻는다. 케이트의 안경 의뢰를 받고 돌아오는 방이다. 퀘스트 시작, 안경 발견, 보상 수령에 맞춰 같은 인물의 다음 대화가 바뀐다. |
| `Map Entry3` (Map3) | `MapWorld3` | 의뢰를 받으면 `Inventory → Map2`에서 연다. 방의 물건을 조사하면 `Inventory → Map3`에 메모, 자물쇠 이미지, 두 번째 상자가 들어간다. 동물 단서로 상자(`S4_Chest`, 824)를 열어 안경을 찾는다. |
| `Map Entry4` (Map4) | `MapWorld4` | 케이트의 보상을 받은 뒤 Map1의 장롱을 열고 안을 조사하면 `Inventory → Map1`에서 연다. 오른쪽 가운데 책상에서 렌즈와 수리 쪽지를 얻는다. 같은 방의 금고 안에 Rain Map이 있다. |
| `Map Entry5Test` | `MapWorld5` | 테스트용 엔트리다. 표시 이름도 Map4이지만, 장롱의 획득 이벤트가 가리키는 에셋은 `Map Entry4`다. |
| `WellMap Entry` | `WellMap` | `Inventory → Map4` 폴더의 기본 항목이다. 렌즈와 쪽지를 찾은 시점부터 빈 우물을 먼저 볼 수 있다. |
| `RainMap Entry` | `RainMap` | Map4 금고를 열면 `Inventory → Map4`에서 연다. Well Map의 길과 연결하면 우물 쪽 카메라에도 비가 보이고 수위가 오른다. |

## 프로그램을 열 때

1. `ApplicationManager`는 `_Program List`의 프로그램 종류와 `ProgramInfoSO`를 대응시킨다. `ProgramInfoSO`에는 창 모양, 기본 창 기능과 Func 프리팹이 들어간다. 같은 Map Window 프로그램을 열더라도 선택한 `MapEntry`에 따라 월드가 달라진다.
2. `ProgramManager.MakeChain`은 인스턴스 제한을 확인하고 엔트리의 `RenderOrder`에 맞는 부모에 창을 만든다. 작업 표시줄 버튼을 함께 만들고 열기·활성화·최소화·닫기 이벤트를 연결한다. `ProgramController`와 `ProgramCaster`가 Func에 실제 엔트리를 전달한다.
3. `FuncMapWindow.MakeWorldMap`은 `MapManager`에서 엔트리로 월드를 조회한다. 첫 실행 때 월드 프리팹을 생성하고 이후에는 같은 월드를 다시 표시한다. 맵 카메라가 RenderTexture에 그린 장면이 프로그램 창 안에 보인다. 그래서 같은 게임 씬에서 창을 닫고 다시 열어도 이미 조사한 책상과 열린 금고의 상태가 이어진다.
4. `MapWindowSnapJJW`는 창 드래그가 끝날 때 보이는 길의 양 끝을 비교한다. `MapRoadArea`의 통로가 서로 반대 방향으로 열려 있고 겹치는 폭이 충분하면 창을 맞붙이고 양쪽에 연결 사실을 알린다. Rain Map과 Well Map은 각각 자기 엔트리로 창 하나를 제한하므로 두 창을 동시에 열 수 있다.

## 메시지와 GameFlow

방에서 조사 키를 누르면 `KeyTrigger.onKeyPressed`가 `MessageRaiser.Raise`를 호출한다. `IMessageRaiser`를 통해 보낸 `OnMessage`를 `ProgramManager`가 받아 메시지 창을 만든다. `FuncMessage`는 문장별로 지정된 이벤트를 처리한다. `UseEndEvent`가 켜진 문장은 플레이어가 그 문장을 넘기는 시점에 등록된 수신기를 호출한다. 대화 도중 특정 행동을 기다리는 튜토리얼은 별도의 `AdvanceEvent`를 사용한다.

`==== [ GameFlow ] ====`의 `MessageEvt`는 메시지 이벤트 에셋을 키로 콜백을 등록한다. 보상 단계에서 `FileEntryEventSender.RaiseWithItem`은 **어느 폴더에 무엇을 넣을지** 알리고, `FileEntryState`가 세션 중인 폴더 내용을 갱신한다. 같은 엔트리를 두 번 받아도 목록에는 하나만 남는다. `ProgramAddedRaiser`는 획득 알림을 보여 준다. 실제 파일 지급과 알림은 각각 연결되어 있다.

| 계기 | 이벤트 | 결과 |
| --- | --- | --- |
| 튜토리얼 진행 | `S2_AddFileEvent` | S2 수신기의 `WaitSequencer`가 던전 폴더를 만들고 획득 알림을 띄운다. 튜토리얼 마지막의 `Tuto_Ex EventEndTuto`는 첫 방의 조사 대상을 활성화한다. |
| Map1 첫 메모 조사 | `S3_FindItem1 → S3_AddM` | S3 수신기가 인벤토리에 Map1 폴더와 상자 단서를 추가한다. 벤쳐가 인벤토리 사용법을 설명한다. |
| 케이트의 의뢰 수락 | `S4_Quest1 → S4_QuestStart` | Map2 폴더와 Map3 엔트리를 지급한다. Map2 내부 수신기가 케이트의 대화를 수색 중 대사로 바꾼다. |
| 그림방 조사와 안경 발견 | `S4_FindItem → S4_AddM`, `S4_Chest.Unlocked → S4_GetKeyMessage → S4_GetKey` | Map3 폴더에 퍼즐 자료를 넣는다. 상자가 열리면 안경 발견 메시지가 나오고 케이트의 다음 대화가 바뀐다. |
| 케이트에게 돌아간 뒤 장롱 조사 | `S4_FindGlasses → S5_Opened → S5_ClosetOpened` | Map1의 장롱 대사와 조사 대상이 바뀐다. 안에서 물건을 집으면 `S6_GetItemInCloset`을 받은 S5의 `NextMap`이 Map1 폴더에 Map4를 넣는다. |
| Map4 오른쪽 책상 조사 | `S6_GetLens → S6_UVLens` | S6의 `DeskDrawerRewards`가 인벤토리에 Map4 폴더를 넣고 그 안에 UV Lens와 수리 쪽지를 넣는다. 책상은 한 번만 조사한다. |
| Map4 금고 정답 확인 | `S6_RainRecovered → S6_RainCollected` | S6의 `SafeRainMapReward`가 같은 Map4 폴더에 Rain Map을 넣는다. 금고를 먼저 풀어도 폴더가 생긴다. |
| 우물의 마지막 수위 도달 | `RainWellJJW.onFilled → FileEntryAction.Unlock` | 본편 전용 `S6_Internet`이 해제된다. S6의 `WellNetworkConnected`가 Internet을 인벤토리 루트에 넣고 획득 알림과 메시지를 띄운다. `NetworkStatusDisplay`는 같은 해제를 받아 작업 표시줄과 상태 창의 아이콘 및 연결 문구를 갱신한다. |

## Map4에서 정답까지

책상은 `Prob` 타일맵의 `desk_0`, `desk_1`이 놓인 (5, 3)과 (6, 3)이다. `DeskDrawer` 조사 범위는 책상 두 칸과 그 위쪽 접근 칸에 걸친다. 수리 쪽지의 ‘보랏빛 유리’는 UV Lens, ‘맨눈으로 본 두 바늘’은 Map1에서 열었던 시계를 뜻한다.

시계 창의 `ClockImage` 엔트리가 `ClockUV` 타깃 프리팹을 제공한다. UV Lens로 읽는 시각은 **9시 30분**이다. 짧은 바늘이 지나온 시와 긴 바늘이 가리키는 분을 붙여 **930**을 입력한다. Map4의 `SafeApplicationSetup`이 이 값을 금고 엔트리에 전달한다. 다른 금고는 각자의 설정이나 다이얼 기본값을 사용한다.

정답을 확인하면 금고가 열린 그림으로 바뀌고, `onOpen`이 획득 메시지를 띄운다. 첫 문장이 표시될 때 `S6_RainCollected`가 발행되어 Rain Map이 인벤토리에 들어간다. 지도 귀퉁이에는 누군가 우물의 물금과 끊어진 선 두 가닥을 그려 놓았다. 두 지도 창의 길을 맞붙이면 연결 시간 1초마다 우물 수위가 한 단계씩 오른다. 도중에 떼면 비가 멎고, 다시 붙이면 모아 둔 물에서 이어진다. 세 번째 단계에서는 두 선이 물에 잠기고 스피커에서 목소리가 들렸다는 메시지가 나온다. 이때부터 기존 검색 기능을 갖춘 Internet 프로그램을 사용할 수 있다.

## 인터넷 복구 후 수사

`KJY_Game_Scene`의 기본 바탕화면에는 메모, Adventure OS, Mail이 있다. Mail은 `_Program List`에 등록된 `Mail Entry`와 `FuncMail`을 사용한다. 오프라인에서는 생활 메일을 읽을 수 있다. `WellNetworkConnected`가 해제하는 `S6_Internet`을 `InvestigationSession`도 구독하므로, 이미 열린 메일함에도 사건 기록이 나타난다. 벤쳐가 보내지 않고 저장한 작업 파일은 임시보관함에 있다.

| 플레이어의 행동 | 실행 경로 | 남는 단서 또는 상태 |
| --- | --- | --- |
| 임시보관함에서 사진과 원화를 연다 | `FuncMail → InvestigationAttachments.Open → ProgramManager.MakeChain → FuncImage` | 같은 이미지 프로그램에 별도 엔트리를 전달한다. 각 창은 따로 움직이고 크기를 조절할 수 있다. 벽 사진의 점검 스티커가 첫 기록이다. |
| 그림 속 창틀 두 모서리를 맞추고 표식에 UV를 비춘다 | `InvestigationPhoto → UVLens.TryGetBounds → RecordNote → OnFileEntryChange` | 앞을 가린 앱이 없는지 확인한 뒤 인벤토리에 ‘여울 소리방 / 점검 17’ 쪽지를 한 번 넣는다. |
| 쪽지의 이름과 번호를 각각 검색한다 | `InternetEntry.SearchList → SearchSystem → WebSite` | 여울 마을의 전시 사진·명단·목격 글·일정표, 시설 자료실의 개칭 공고·점검 대장을 읽을 수 있다. 두 사이트를 어느 쪽부터 찾아도 된다. |
| 받은편지함에서 수색 요청서를 연다 | `InvestigationBrowserLink.OpenReport → InvestigationReport → InvestigationSession.Submit` | 이미 열람한 자료로 후보를 선택한다. 누락된 근거나 맞지 않는 항목이 있으면 해당 항목을 안내하고 선택값은 유지한다. |
| 접수 뒤 회신을 연다 | 접수 → 수색팀 구조 회신 → 벤쳐의 메시지 → `InvestigationPower.ReturnToTitle` | 구조 장소와 게임 판매 대금 기록이 확인된다. 벤쳐의 마지막 질문을 읽고 메인화면으로 돌아간다. |

**보고서 정답과 근거**

| 항목 | 정답 | 대조할 자료 |
| --- | --- | --- |
| 실종 아동 | 벤쳐 (Venture) | 우물이 나오는 전시 사진의 `V-08` 카드와 참가자 명단 |
| 마지막 목격일 | 2023년 6월 12일 | 6월 13일에 올라온 목격 글의 ‘어제’와 시연회 일정표 |
| 수색 요청 건물 | 해솔별관 | UV 쪽지의 옛 이름 ‘여울 소리방’과 시설 개칭 공고 |
| 수색 요청 호실 | 2층 203호 | 벽 사진 속 점검 17번과 점검 대장. 18번은 204호다. |

창을 닫거나 로그아웃해도 현재 세션의 쪽지, 열람 기록, 보고서 초안은 유지된다. 메인화면의 ‘이어하기’는 자동 저장한 파일 진행도와 튜토리얼 완료 여부, 열린 창과 캐릭터 위치를 복원한다. ‘새 게임’은 튜토리얼부터 다시 시작한다. 저장 대상과 확장 방법은 [게임 저장과 이어하기](GameSave.md)에 정리했다. 개발용 바탕화면 바로가기는 에디터에서 `ApplicationManager.onTestMode`가 켜졌을 때 표시된다.

## 맵 음악

| 구간 | 재생 곡 | 전환 조건 |
| --- | --- | --- |
| Map1, Map2 | `AdventureOSBGM` | Adventure OS 탐색 시작 |
| Map3 그림방, Map4 금고 | `PaperWindowBGM` | 플레이어가 해당 월드에 들어올 때 |
| Rain Map, Well Map, 인터넷 복구 후 수사 | `WellInvestigationBGM` | 해당 월드에 들어오거나 인터넷이 복구될 때 |

`MapManager`가 플레이어의 실제 위치와 인터넷 해제 상태로 곡을 고른다. 같은 곡이면 재생 위치를 유지한다. 다른 곡일 때 `AudioService`가 기존 믹서 페이드를 사용하며 빠르게 맵을 오가면 마지막 요청을 반영한다.

## 검증 범위

Unity 6000.5.4f1의 Windows 64비트 플레이어용 참조로 게임 스크립트 263개와 지원 어셈블리 7개를 컴파일했다. 메인 씬의 Mail 바로가기, Map4 금고와 우물 보상, 사건 메일 첨부, 웹 증거 6종, 네 이미지의 크기와 임포터, BGM 두 곡의 루프와 전원 버튼 참조를 검사했다. 보고서 로직은 누락·오답·중복 제출과 구조 회신 전이를, 음악 로직은 연속 전환 요청을 별도 테스트로 확인했다.

Windows 64비트 배포본에서 ‘새 게임’을 누르면 게임 바탕화면과 첫 ‘할일’ 메모가 열린다. 에디터 플레이 모드에서는 인터넷 복구를 직접 발동한 뒤 사진과 원화 정렬, UV 렌즈 위치 판정, 쪽지 1회 지급, 브라우저 방문 기록, 요청서 오답·정답 처리와 벤쳐의 마지막 메시지에서 타이틀까지의 전환을 확인했다. 처음부터 퍼즐을 푸는 플레이어의 창 조작감, 음악 페이드 청취, 첫 수사의 10~15분 목표는 플레이테스트에서 확인할 항목이다.
